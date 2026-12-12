using System.Text.Json.Nodes;

namespace vc.Governance.Tools.GovernanceValidator.Tests;

internal static class WaiverTests
{
    public static int Run()
    {
        var directory = Directory.CreateTempSubdirectory("role-combination-waiver-");
        string scopePath = Path.Combine(directory.FullName, "scope.json");
        string recordPath = Path.Combine(directory.FullName, "delivery.json");
        string waiverPath = Path.Combine(directory.FullName, "waiver.json");
        int failures = 0, total = 0;
        try
        {
            // The default (no-waiver) path is unchanged: colliding separation still fails.
            Check("ready", "Discovery and ontology require separate work items.", Collide, null);
            // A valid in-scope waiver relaxes exactly the enumerated separation checks.
            Check("ready", null, Collide, BuildWaiver());
            Check("ready", null, Collide, BuildWaiver(gate: "ready"));
            // Out-of-scope waivers still fail.
            Check("ready", "scoped to another suite", Collide, BuildWaiver(suite: "other"));
            Check("ready", "does not apply to the ready gate", Collide, BuildWaiver(gate: "design"));
            // Waivers not granted by the CEO, expired, revoked, or malformed still fail.
            Check("ready", "Only the CEO may grant", Collide, BuildWaiver(grantedBy: "pm"));
            Check("ready", "Waiver expired", Collide, BuildWaiver(expires: "2020-01-01"));
            Check("ready", "Waiver is revoked", Collide, BuildWaiver(revoked: true));
            Check("ready", "address@revision for decision", Collide, BuildWaiver(decision: "not-a-decision"));
            Check("ready", "Unknown waiver gate", Collide, BuildWaiver(gate: "bogus"));
            Check("ready", "at least one role", Collide, BuildWaiver(roles: Array.Empty<string>()));
            Check("ready", "Unexpected waiver field", Collide, BuildWaiver(extra: "x"));
            // A waiver relaxes only the enumerated checks; every other delivery check still fails.
            Check("ready", "Open blocking holds", r => { Collide(r); r["holds"] = new JsonArray("audit/hold"); }, BuildWaiver());
            Check("ready", "scribe", r => r["startup"]!.AsObject().Remove("scribe"), BuildWaiver());
            // A valid waiver is harmless when the delivery already separates duties.
            Check("ready", null, _ => { }, BuildWaiver());
        }
        finally { directory.Delete(true); }
        Console.WriteLine($"{total - failures}/{total} role-combination waiver tests passed.");
        return failures;

        void Check(string gate, string? expected, Action<JsonObject> edit, string? waiver)
        {
            total++;
            File.Copy(Path.Combine(AppContext.BaseDirectory, "scope.json"), scopePath, true);
            var record = JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "delivery.json")))!.AsObject();
            edit(record);
            File.WriteAllText(recordPath, record.ToJsonString());
            if (waiver == null)
            {
                if (File.Exists(waiverPath)) File.Delete(waiverPath);
            }
            else
            {
                File.WriteAllText(waiverPath, waiver);
            }
            string? actual = null;
            try { ProjectDeliveryValidator.Validate(gate, scopePath, recordPath, null, waiver == null ? null : waiverPath); }
            catch (InvalidDataException e) { actual = e.Message; }
            if (expected == null ? actual == null : actual?.Contains(expected, StringComparison.Ordinal) == true) return;
            failures++;
            Console.Error.WriteLine($"FAIL {gate}, expected {expected ?? "pass"}, received {actual ?? "pass"}");
        }
    }

    private static void Collide(JsonObject record)
    {
        var startup = record["startup"]!.AsObject();
        startup["ontology"] = "startup/discovery@1";
        startup["taApproval"] = "startup/auditApproval@1";
    }

    private static string BuildWaiver(string suite = "orders", string gate = "all", string grantedBy = "ceo",
        string decision = "decision/ceo/role-combination@1", string[]? roles = null,
        string reason = "Test waiver for role-combination.", string? expires = null, bool? revoked = null,
        string? extra = null)
    {
        var waiver = new JsonObject
        {
            ["schemaVersion"] = 1,
            ["suite"] = suite,
            ["gate"] = gate,
            ["grantedBy"] = grantedBy,
            ["decision"] = decision,
            ["reason"] = reason
        };
        var combinedRoles = new JsonArray();
        foreach (string role in roles ?? new[] { "scribe", "auditor", "supervisor", "qualification" })
            combinedRoles.Add(role);
        waiver["combinedRoles"] = combinedRoles;
        if (expires != null) waiver["expires"] = expires;
        if (revoked != null) waiver["revoked"] = revoked.Value;
        if (extra != null) waiver["unexpected"] = extra;
        return waiver.ToJsonString();
    }
}