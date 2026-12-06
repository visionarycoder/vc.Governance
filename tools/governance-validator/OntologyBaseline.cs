using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using YamlDotNet.RepresentationModel;
using static vc.Governance.ProjectDeliveryValidator;

namespace vc.Governance;

internal sealed class OntologyBaseline
{
    private const string SharedPath = "docs/business/ontology.md";
    private const string Identifier = "[a-z0-9]+(?:-[a-z0-9]+)*";
    private static readonly Regex AddressPattern = new($@"\Aontology/(?<domain>{Identifier})/{Identifier}\z");
    private static readonly Regex HeadingPattern = new(@"^## (?<address>[^\n]+)\n", RegexOptions.Multiline);
    private static readonly Regex HiddenMarkdown = new(
        @"<!--[\s\S]*?(?:-->|\z)|^[ ]{0,3}(?<fence>`{3,}|~{3,})[^\n]*\n[\s\S]*?(?:^[ ]{0,3}\k<fence>[`~]*[ \t]*(?:\n|\z)|\z)",
        RegexOptions.Multiline);
    private static readonly UTF8Encoding Utf8 = new(false, true);
    private readonly Dictionary<string, (string Domain, string Kind, int Revision, string Sha256)> entries = [];

    internal OntologyBaseline(string suiteRoot, JsonElement record, HashSet<string> requiredDomains)
    {
        Require(record.TryGetProperty("ontologies", out var documents) && documents.ValueKind == JsonValueKind.Array,
            "Missing approved ontology publications.");
        var covered = new HashSet<string>();
        var paths = new HashSet<string>();
        foreach (var document in documents.EnumerateArray())
        {
            var domains = Domains(document);
            string path = Text(document, "path");
            Require(path == SharedPath || (domains.Count == 1 && path == $"docs/business/ontologies/{domains.Single()}.md"),
                $"Invalid ontology artifact path: {path}.");
            Require(paths.Add(path) && !covered.Overlaps(domains), "Duplicate ontology path or domain.");
            Receipt(document, "publication");
            string fullPath = Path.Combine(suiteRoot, path);
            var file = new FileInfo(fullPath);
            Require(file.Exists, $"Missing ontology artifact: {path}.");
            Require(file.LinkTarget is null && file.Directory!.LinkTarget is null
                && file.Directory.Parent!.LinkTarget is null && new DirectoryInfo(Path.Combine(suiteRoot, "docs")).LinkTarget is null,
                $"Linked ontology artifact: {path}.");
            byte[] bytes = File.ReadAllBytes(fullPath);
            Require(Digest(bytes) == Text(document, "sha256"), $"Stale ontology artifact: {path}.");
            ReadDocument(Utf8.GetString(bytes), path, Text(document, "version"), domains);
            foreach (string domain in domains)
            {
                var kinds = entries.Values.Where(entry => entry.Domain == domain).Select(entry => entry.Kind).ToHashSet();
                Require(kinds.Contains("noun") && kinds.Contains("verb"), $"Ontology {domain} requires approved nouns and verbs.");
            }
            covered.UnionWith(domains);
        }
        Require(covered.SetEquals(requiredDomains), "Ontology publications must cover the exact approved business domains.");
    }

    internal static HashSet<string> Domains(JsonElement row)
    {
        Require(row.TryGetProperty("ontologyDomains", out var values) && values.ValueKind == JsonValueKind.Array
            && values.GetArrayLength() > 0, "Missing ontology domains.");
        var domains = new HashSet<string>();
        foreach (var value in values.EnumerateArray())
        {
            Require(value.ValueKind == JsonValueKind.String
                && Regex.IsMatch(value.GetString()!, $@"\A{Identifier}\z") && domains.Add(value.GetString()!),
                "Invalid or duplicate ontology domain.");
        }
        return domains;
    }

    internal void ValidateReferences(JsonElement plan, HashSet<string> domains)
    {
        Require(plan.TryGetProperty("ontologyEntries", out var references) && references.ValueKind == JsonValueKind.Object,
            "Missing planned ontology entry references.");
        var referenced = new HashSet<(string Domain, string Kind)>();
        foreach (var reference in references.EnumerateObject())
        {
            Require(entries.TryGetValue(reference.Name, out var entry) && domains.Contains(entry.Domain),
                $"Unknown or out-of-scope ontology entry: {reference.Name}.");
            Require(reference.Value.TryGetProperty("revision", out var revision) && revision.ValueKind == JsonValueKind.Number
                && revision.TryGetInt32(out int number) && number == entry.Revision
                && Text(reference.Value, "sha256") == entry.Sha256, $"Stale ontology entry: {reference.Name}.");
            referenced.Add((entry.Domain, entry.Kind));
        }
        foreach (string domain in domains)
            Require(referenced.Contains((domain, "noun")) && referenced.Contains((domain, "verb")),
                $"Plan must reference approved ontology nouns and verbs for {domain}.");
    }

    private void ReadDocument(string content, string path, string version, HashSet<string> domains)
    {
        int metadataEnd = content.IndexOf("\n---\n", StringComparison.Ordinal);
        Require(content.StartsWith("---\n", StringComparison.Ordinal) && metadataEnd > 4 && !content.Contains('\r'),
            $"Expected UTF-8 LF ontology with YAML front matter: {path}.");
        var yaml = new YamlStream();
        yaml.Load(new StringReader(content[4..metadataEnd]));
        var header = yaml.Documents.Single().RootNode as YamlMappingNode;
        Require(Header("owner") == "agent/po" && Header("status") == "approved" && Header("version") == version,
            $"Expected an approved Product Owner ontology at the recorded version: {path}.");

        string body = content[(metadataEnd + 5)..];
        string visible = HiddenMarkdown.Replace(body, match => Regex.Replace(match.Value, @"[^\n]", " "));
        var headings = HeadingPattern.Matches(visible);
        for (int index = 0; index < headings.Count; index++)
        {
            Match heading = headings[index];
            string id = heading.Groups["address"].Value;
            Match address = AddressPattern.Match(id);
            Require(address.Success, $"Invalid ontology entry address: {id}.");
            string domain = address.Groups["domain"].Value;
            int end = index + 1 < headings.Count ? headings[index + 1].Index : body.Length;
            string entry = body[heading.Index..end];
            string visibleEntry = visible[heading.Index..end];
            Require(entry.EndsWith('\n') && !entry.EndsWith("\n\n", StringComparison.Ordinal),
                $"Expected exactly one trailing LF: {id}.");

            string kind = Field("Kind");
            bool validRevision = int.TryParse(Field("Revision"), NumberStyles.None, CultureInfo.InvariantCulture, out int revision);
            Require(kind is "noun" or "verb" or "rule", $"Invalid ontology entry kind: {id}.");
            Require(validRevision && revision > 0, $"Invalid ontology entry revision: {id}.");
            Field("Definition");
            ReceiptValue(Field("Source"), $"ontology source for {id}");
            Require(path == SharedPath || domains.Contains(domain), $"Wrong ontology domain for entry: {id}.");
            if (domains.Contains(domain))
                Require(entries.TryAdd(id, (domain, kind, revision, Digest(Utf8.GetBytes(entry)))), $"Duplicate ontology entry: {id}.");

            string Field(string label)
            {
                var values = Regex.Matches(visibleEntry, $"^{label}: (?<value>[^\\n]+)$", RegexOptions.Multiline);
                Require(values.Count == 1 && !string.IsNullOrWhiteSpace(values[0].Groups["value"].Value),
                    $"Missing or duplicate ontology {label.ToLowerInvariant()}: {id}.");
                return values[0].Groups["value"].Value.Trim();
            }
        }

        string? Header(string name) =>
            header?.Children.TryGetValue(new YamlScalarNode(name), out var value) == true
                ? (value as YamlScalarNode)?.Value
                : null;
    }
}
