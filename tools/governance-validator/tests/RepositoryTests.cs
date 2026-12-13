namespace vc.Governance.Tools.GovernanceValidator.Tests;

internal static class RepositoryTests
{
    public static int Run()
    {
        var total = 0;
        var failures = 0;
        void Case(string name, string? expected, Action<string> build)
        {
            total++;
            failures += Check(name, expected, build);
        }

        Case("non-suite root accepts the five-key convention", null, root => Write(root, "docs/demo.md", Doc()));
        Case("malformed template JSON fails", "invalid JSON", root => Write(root, "templates/bad.json", "{ not json"));
        Case("malformed JSON outside templates fails", "invalid JSON", root => Write(root, "docs/business/intake.json", "{ not json"));
        Case("malformed JSONL line fails with its line number", ":2: invalid JSON", root => Write(root, "logs/events.jsonl", "{\"a\":1}\noops\n{\"b\":2}\n"));
        Case("build output JSON is excluded", null, root =>
        {
            Write(root, "obj/project.assets.json", "{ not json");
            Write(root, "bin/tool.runtimeconfig.json", "{ not json");
        });
        Case("suite root accepts the seven-key convention", null, root =>
        {
            Write(root, "framework-lock.json", "{}");
            Write(root, "docs/demo.md", Doc(suite: true));
            Write(root, "docs/business/intake.json", "{}");
        });
        Case("suite root document without status fails", "missing required key 'status'", root =>
        {
            Write(root, "framework-lock.json", "{}");
            Write(root, "docs/demo.md", Doc());
        });
        Case("suite root document without tags fails", "missing required key 'tags'", root =>
        {
            Write(root, "framework-lock.json", "{}");
            Write(root, "docs/demo.md", Doc(suite: true, omit: "tags"));
        });
        Case("suite root still enforces the base keys", "missing required key 'owner'", root =>
        {
            Write(root, "framework-lock.json", "{}");
            Write(root, "docs/demo.md", Doc(suite: true, omit: "owner"));
        });
        Case("document without front-matter delimiter fails", "missing front", root => Write(root, "docs/demo.md", "# Demo\n"));
        Case("volatility boundary violations are reported", "boundary violation", root => Write(root, "volatility-analysis-demo.json", """{"BoundaryViolations":["volatile-references-protected"]}"""));
        Case("missing referenced assembly is reported", "missing referenced assembly", root => Write(root, "lib/demo.csproj", """<Project xmlns="http://schemas.microsoft.com/developer/msbuild/2003"><ItemGroup><Reference Include="Missing"><HintPath>libs/missing.dll</HintPath></Reference></ItemGroup></Project>"""));

        Console.WriteLine($"{total - failures}/{total} repository scan tests passed.");
        return failures;
    }

    private static int Check(string name, string? expected, Action<string> build)
    {
        var directory = Directory.CreateTempSubdirectory("repo-scan-");
        try
        {
            build(directory.FullName);
            var errors = RepositoryValidator.ValidateRoot(directory.FullName);
            var passed = expected is null
                ? errors.Count == 0
                : errors.Any(e => e.Contains(expected, StringComparison.Ordinal));
            Console.WriteLine($"{(passed ? "PASS" : "FAIL")} {name}");
            if (passed) return 0;
            foreach (var error in errors) Console.Error.WriteLine($"  {error}");
            if (expected is null) Console.Error.WriteLine("  expected a clean scan");
            return 1;
        }
        finally
        {
            directory.Delete(true);
        }
    }

    private static void Write(string root, string relative, string content)
    {
        var path = Path.Combine(root, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content);
    }

    private static string Doc(bool suite = false, string? omit = null)
    {
        var lines = new List<string> { "---" };
        void Add(string key, string value)
        {
            if (!string.Equals(key, omit, StringComparison.Ordinal)) lines.Add($"{key}: {value}");
        }

        Add("title", "Demo");
        Add("address", "docs/demo");
        Add("owner", "agent/scribe");
        Add("version", "1.0.0");
        Add("last_updated", "2026-12-13");
        if (suite)
        {
            Add("status", "active");
            Add("tags", "[demo]");
        }

        lines.Add("---");
        lines.Add("");
        lines.Add("# Demo");
        return string.Join(Environment.NewLine, lines) + Environment.NewLine;
    }
}