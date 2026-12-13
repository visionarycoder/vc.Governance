using System.Text.RegularExpressions;
using YamlDotNet.RepresentationModel;

namespace vc.Governance;

/// <summary>
/// Default-mode repository scan: Markdown front-matter convention, JSON and JSONL
/// artifact well-formedness, C# project reference targets, and volatility-analysis
/// boundary violations. A root carrying framework-lock.json is a suite root and
/// additionally requires the full seven-key front-matter convention (status, tags).
/// </summary>
public static class RepositoryValidator
{
    private static readonly string[] BaseKeys = ["title", "address", "owner", "version", "last_updated"];
    private static readonly string[] SuiteKeys = ["status", "tags"];
    private static readonly Regex FrontMatterRegex = new(@"^---\s*(.*?)\s*---", RegexOptions.Singleline);
    private static readonly string[] ExcludedSegments = [".git", "bin", "obj", "node_modules", "TestResults", "artifacts"];

    public static List<string> ValidateRoot(string root)
    {
        var errors = new List<string>();
        var isSuiteRoot = File.Exists(Path.Combine(root, "framework-lock.json"));
        var requiredKeys = isSuiteRoot ? BaseKeys.Concat(SuiteKeys).ToArray() : BaseKeys;

        foreach (var file in Directory.GetFiles(root, "*.md", SearchOption.AllDirectories))
        {
            var text = File.ReadAllText(file);
            var frontMatterMatch = FrontMatterRegex.Match(text);
            if (!frontMatterMatch.Success)
            {
                errors.Add($"{file}: missing front‑matter delimiter");
                continue;
            }

            var yaml = new YamlStream();
            yaml.Load(new StringReader(frontMatterMatch.Groups[1].Value));
            var mapping = (YamlMappingNode)yaml.Documents[0].RootNode;
            var keys = new HashSet<string>();
            foreach (var entry in mapping.Children)
            {
                keys.Add(entry.Key.ToString());
            }
            foreach (var req in requiredKeys)
            {
                if (!keys.Contains(req))
                    errors.Add($"{file}: missing required key '{req}'");
            }
        }

        foreach (var file in Directory.GetFiles(root, "*.json*", SearchOption.AllDirectories))
        {
            if (!file.EndsWith(".json") && !file.EndsWith(".jsonl")) continue;
            if (file.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar).Any(ExcludedSegments.Contains)) continue;
            if (file.EndsWith(".jsonl"))
            {
                var lines = File.ReadAllLines(file);
                for (var i = 0; i < lines.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(lines[i])) continue;
                    try { System.Text.Json.JsonDocument.Parse(lines[i]).Dispose(); }
                    catch (System.Text.Json.JsonException ex) { errors.Add($"{file}:{i + 1}: invalid JSON ({ex.Message})"); }
                }
            }
            else
            {
                try { System.Text.Json.JsonDocument.Parse(File.ReadAllText(file)).Dispose(); }
                catch (System.Text.Json.JsonException ex) { errors.Add($"{file}: invalid JSON ({ex.Message})"); }
            }
        }

        // Dependency reference verification (generic)
        // Scan all .csproj files for <Reference> entries with HintPath and ensure the target file exists.
        foreach (var proj in Directory.GetFiles(root, "*.csproj", SearchOption.AllDirectories))
        {
            try
            {
                var xml = new System.Xml.XmlDocument();
                xml.Load(proj);
                var nsMgr = new System.Xml.XmlNamespaceManager(xml.NameTable);
                nsMgr.AddNamespace("msb", "http://schemas.microsoft.com/developer/msbuild/2003");
                var nodes = xml.SelectNodes("//msb:Reference/msb:HintPath", nsMgr);
                if (nodes != null)
                {
                    foreach (System.Xml.XmlNode node in nodes)
                    {
                        var hintPath = node.InnerText;
                        var projDir = Path.GetDirectoryName(proj) ?? "";
                        var fullPath = Path.IsPathRooted(hintPath) ? hintPath : Path.Combine(projDir, hintPath);
                        if (!File.Exists(fullPath))
                        {
                            errors.Add($"{proj}: missing referenced assembly at '{fullPath}'");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errors.Add($"{proj}: unable to parse for references ({ex.Message})");
            }
        }

        foreach (var file in Directory.GetFiles(root, "volatility-analysis-*.json", SearchOption.AllDirectories))
        {
            try
            {
                var doc = System.Text.Json.JsonDocument.Parse(File.ReadAllText(file));
                var rootElem = doc.RootElement;
                if (rootElem.TryGetProperty("BoundaryViolations", out var violations) && violations.GetArrayLength() > 0)
                {
                    errors.Add($"{file}: found {violations.GetArrayLength()} boundary violation(s)");
                }
            }
            catch (System.Text.Json.JsonException ex)
            {
                errors.Add($"{file}: invalid JSON ({ex.Message})");
            }
        }

        return errors;
    }
}