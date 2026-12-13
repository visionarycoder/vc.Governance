using System.Text.RegularExpressions;
using YamlDotNet.RepresentationModel;

namespace vc.Governance;

internal static class Program
{
    public static int Main(string[] args)
    {
        if (args is ["--help"] or ["-h"])
        {
            Console.WriteLine("""
                vc-governance-validator [root]
                vc-governance-validator --integrity <manifest.json>
                vc-governance-validator --delivery <ready|design|planned|integrated|closed> <scope.json> <delivery.json> [suite-root] [--waiver <waiver.json>]
                vc-governance-validator --capability <work-item.json> --map <role-skill-map.json>

                The default root is the current directory. Exit 0 means validation passed,
                1 means a check failed, and 2 means integrity, delivery, or capability arguments
                are missing or extra.
                A role-combination waiver relaxes only the enumerated separation-of-duties checks for the
                suite and gate it names, and still fails on every other delivery check. The default path
                without a waiver is unchanged.
                The capability check resolves the work item's role to a role kind and fails when a cited
                skill is outside that role's baseline-plus-grants allow-list in the capability map.
                """);
            return 0;
        }

        if (args.Length > 0 && args[0] == "--capability")
        {
            var positional = new List<string>();
            string? mapPath = null;
            for (var i = 1; i < args.Length; i++)
            {
                if (args[i] == "--map")
                {
                    if (mapPath != null || i + 1 >= args.Length)
                    {
                        Console.Error.WriteLine("Usage: GovernanceValidator --capability <work-item.json> --map <role-skill-map.json>");
                        return 2;
                    }
                    mapPath = args[++i];
                }
                else
                {
                    positional.Add(args[i]);
                }
            }
            if (positional.Count != 1 || mapPath == null)
            {
                Console.Error.WriteLine("Usage: GovernanceValidator --capability <work-item.json> --map <role-skill-map.json>");
                return 2;
            }
            try
            {
                CapabilityCheck.Validate(positional[0], mapPath);
                Console.WriteLine("Role-skill capability check passed.");
                return 0;
            }
            catch (Exception error) when (error is IOException or InvalidDataException or System.Text.Json.JsonException
                or KeyNotFoundException or InvalidOperationException or FormatException or UnauthorizedAccessException
                or System.Text.DecoderFallbackException or YamlDotNet.Core.YamlException)
            {
                Console.Error.WriteLine($"Capability check failed: {error.Message}");
                return 1;
            }
        }

        if (args.Length > 0 && args[0] == "--delivery")
        {
            var positional = new List<string>();
            string? waiverPath = null;
            for (var i = 1; i < args.Length; i++)
            {
                if (args[i] == "--waiver")
                {
                    if (waiverPath != null || i + 1 >= args.Length)
                    {
                        Console.Error.WriteLine("Usage: GovernanceValidator --delivery <ready|design|planned|integrated|closed> <scope.json> <delivery.json> [suite-root] [--waiver <waiver.json>]");
                        return 2;
                    }
                    waiverPath = args[++i];
                }
                else
                {
                    positional.Add(args[i]);
                }
            }
            if (positional.Count is not (3 or 4))
            {
                Console.Error.WriteLine("Usage: GovernanceValidator --delivery <ready|design|planned|integrated|closed> <scope.json> <delivery.json> [suite-root] [--waiver <waiver.json>]");
                return 2;
            }
            try
            {
                ProjectDeliveryValidator.Validate(positional[0], positional[1], positional[2],
                    positional.Count == 4 ? positional[3] : null, waiverPath);
                Console.WriteLine(waiverPath == null
                    ? $"Project delivery structural check passed for {positional[0]}."
                    : $"Project delivery structural check passed for {positional[0]} under a role-combination waiver.");
                return 0;
            }
            catch (Exception error) when (error is IOException or InvalidDataException or System.Text.Json.JsonException
                or KeyNotFoundException or InvalidOperationException or FormatException or UnauthorizedAccessException
                or System.Text.DecoderFallbackException or YamlDotNet.Core.YamlException)
            {
                Console.Error.WriteLine($"Delivery check failed: {error.Message}");
                return 1;
            }
        }

        if (args.Length == 2 && args[0] == "--integrity")
        {
            var integrityErrors = IntegrityManifestValidator.Validate(args[1]);
            if (integrityErrors.Count > 0)
            {
                Console.Error.WriteLine(string.Join('\n', integrityErrors));
                return 1;
            }
            Console.WriteLine("LSI manifest validated successfully.");
            return 0;
        }
        if (args.Length > 0 && args[0] == "--integrity")
        {
            Console.Error.WriteLine("Usage: GovernanceValidator --integrity <manifest.json>");
            return 2;
        }

        string[] requiredKeys = ["title", "address", "owner", "version", "last_updated"];
        var frontMatterRegex = new Regex(@"^---\s*(.*?)\s*---", RegexOptions.Singleline);

        var root = args.Length > 0 ? args[0] : ".";
        var files = Directory.GetFiles(root, "*.md", SearchOption.AllDirectories);
        var errors = new List<string>();
        foreach (var file in files)
        {
            var text = File.ReadAllText(file);
            var frontMatterMatch = frontMatterRegex.Match(text);
            if (! frontMatterMatch.Success)
            {
                errors.Add($"{file}: missing front‑matter delimiter");
                continue;
            }

            var yaml = new YamlStream();
            yaml.Load(new StringReader(frontMatterMatch.Groups[1].Value));
            var mapping = (YamlMappingNode) yaml.Documents[0].RootNode;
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

        var jsonFiles = Directory.GetFiles(root, "*.json*", SearchOption.AllDirectories)
            .Where(f => (f.EndsWith(".json") || f.EndsWith(".jsonl"))
                && f.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar).Contains("templates")
                && !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}"));
        foreach (var file in jsonFiles)
        {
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
        var csprojFiles = Directory.GetFiles(root, "*.csproj", SearchOption.AllDirectories);
        foreach (var proj in csprojFiles)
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

        var volatilityJson = Directory.GetFiles(root, "volatility-analysis-*.json", SearchOption.AllDirectories);
        foreach (var file in volatilityJson)
        {
            try {
                var doc = System.Text.Json.JsonDocument.Parse(File.ReadAllText(file));
                var rootElem = doc.RootElement;
                if (rootElem.TryGetProperty("BoundaryViolations", out var violations) && violations.GetArrayLength() > 0)
                {
                    errors.Add($"{file}: found {violations.GetArrayLength()} boundary violation(s)");
                }
            } catch (System.Text.Json.JsonException ex) {
                errors.Add($"{file}: invalid JSON ({ex.Message})");
            }
        }

        if (errors.Count > 0)
        {
            Console.Error.WriteLine(string.Join('\n', errors));
            return 1;
        }
        Console.WriteLine("All markdown front‑matter validated successfully.");
        Console.WriteLine("All template JSON validated successfully.");
        return 0;
    }
}
