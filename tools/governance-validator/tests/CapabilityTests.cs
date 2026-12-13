using System.Text.Json;

namespace vc.Governance.Tools.GovernanceValidator.Tests;

internal static class CapabilityTests
{
    public static int Run()
    {
        var directory = Directory.CreateTempSubdirectory("role-skill-capability-");
        string mapPath = Path.Combine(directory.FullName, "map.json");
        string itemPath = Path.Combine(directory.FullName, "work-item.json");
        int failures = 0, total = 0;
        try
        {
            string map = Read("role-skill-map.json");
            // The shipped example work item cites skills the developer role is granted.
            Check(Read("work-item.example.json"), map, null);
            // Baseline and in-role citations pass against the shipped map.
            Check(Item("agent/dev/orders", "skill-selection"), map, null);
            Check(Item("agent/dev/orders", "vbd-coding"), map, null);
            Check(Item("agent/test-dev/orders", "integration-testing"), map, null);
            Check(Item("agent/ceo", "verification-before-completion"), map, null);
            // Citations outside the role's baseline-plus-grants allow-list fail.
            Check(Item("agent/dev/orders", "threat-model"), map, "not permitted for role 'dev'");
            Check(Item("agent/dev/orders", "code-testing-agent"), map, "not permitted for role 'dev'");
            Check(Item("agent/test-dev/orders", "vbd-coding"), map, "not permitted for role 'test-dev'");
            Check(Item("agent/pm/orders", "technology-selection"), map, "not permitted for role 'pm'");
            // Unknown roles and malformed work items fail.
            Check(Item("agent/intern/orders", "skill-selection"), map, "Unknown role");
            Check("{\"role\":\"agent/dev/orders\"}", map, "must cite its skills");
            Check("{\"role\":\"agent/dev/orders\",\"skills\":[],\"gate\":\"ready\"}", map, "Unexpected work item field");
            Check(Item("agent/dev/orders", "vbd-coding", "vbd-coding"), map, "Duplicate cited skill");
            // Malformed maps fail.
            Check(Item("agent/dev/orders", "a"),
                "{\"schemaVersion\":2,\"baseline\":[\"skill-selection\"],\"roles\":{\"dev\":[\"a\"]}}",
                "Unsupported capability map schema");
            Check(Item("agent/dev/orders", "a"),
                "{\"schemaVersion\":1,\"baseline\":[],\"roles\":{\"dev\":[\"a\"]}}",
                "baseline must not be empty");
            Check(Item("agent/dev/orders", "skill-selection"),
                "{\"schemaVersion\":1,\"baseline\":[\"skill-selection\"],\"roles\":{\"dev\":[\"skill-selection\"]}}",
                "must not repeat baseline");
            Check(Item("agent/dev/orders", "a"),
                "{\"schemaVersion\":1,\"baseline\":[\"skill-selection\"],\"roles\":{\"dev\":[\"a\"],\"dev\":[\"b\"]}}",
                "Duplicate role");
            Check(Item("agent/dev/orders", "a"),
                "{\"schemaVersion\":1,\"baseline\":[\"skill-selection\"],\"roles\":{}}",
                "Unknown role");
            Check(Item("agent/dev/orders", "a"),
                "{\"schemaVersion\":1,\"baseline\":[\"skill-selection\"],\"roles\":{\"dev\":[\"a\"]},\"extra\":1}",
                "Unexpected capability map field");
        }
        finally { directory.Delete(true); }
        Console.WriteLine($"{total - failures}/{total} role-skill capability tests passed.");
        return failures;

        void Check(string item, string mapJson, string? expected)
        {
            total++;
            File.WriteAllText(itemPath, item);
            File.WriteAllText(mapPath, mapJson);
            string? actual = null;
            try { CapabilityCheck.Validate(itemPath, mapPath); }
            catch (InvalidDataException e) { actual = e.Message; }
            if (expected == null ? actual == null : actual?.Contains(expected, StringComparison.Ordinal) == true) return;
            failures++;
            Console.Error.WriteLine($"FAIL expected {expected ?? "pass"}, received {actual ?? "pass"}");
        }
    }

    private static string Item(string role, params string[] skills)
        => JsonSerializer.Serialize(new { role, skills });

    private static string Read(string name)
        => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, name));
}
