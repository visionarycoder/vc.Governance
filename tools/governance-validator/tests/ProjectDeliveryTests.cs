using System.Security.Cryptography;
using System.Text.Json.Nodes;

namespace vc.Governance.Tests;

internal static class ProjectDeliveryTests
{
    public static int Run()
    {
        var directory = Directory.CreateTempSubdirectory("project-delivery-");
        string scopePath = Path.Combine(directory.FullName, "scope.json");
        string recordPath = Path.Combine(directory.FullName, "delivery.json");
        int failures = 0, total = 0;
        try
        {
            Check("ready", null, r => { r.Remove("plans"); r.Remove("reviews"); });
            Check("planned", null, r => { r.Remove("runs"); r.Remove("candidate"); });
            Check("integrated", null, r => r.Remove("closure"));
            Check("closed", null, _ => { });
            Check("unknown", "Unknown delivery gate", _ => { });
            Check("ready", "Stale", r => r["scopeSha256"] = "old");
            Check("ready", "scribe", r => r["startup"]!.AsObject().Remove("scribe"));
            Check("ready", "Separate qualification", r => r["startup"]!["taApproval"] = "startup/auditApproval@1");
            Check("ready", "holds", r => r["holds"] = new JsonArray("audit/hold"));
            Check("planned", "review IDs", r => r["reviews"]!.AsObject().Remove("data"));
            Check("planned", "Unresolved", r => r["reviews"]!["data"]!["status"] = "unresolved");
            Check("planned", "criterion", r => r["reviews"]!["performance"]!.AsObject().Remove("criterion"));
            Check("planned", "reason", r => r["reviews"]!["regulatory"]!.AsObject().Remove("reason"));
            Check("planned", "plan IDs", r => r["plans"]!.AsObject().Remove("UC1"));
            Check("planned", "First use case", r => r["firstUseCase"] = "UC2");
            Check("integrated", "Substitutes", r => r["runs"]!["UC1"]!["mode"] = "simulator");
            Check("integrated", "Changed interactions", r => r["runs"]!["UC1"]!["interactions"] = "plan/UC1/interactions@2");
            Check("integrated", "provider", r => r["runs"]!["UC1"]!.AsObject().Remove("provider"));
            Check("integrated", "passing recovery", r => r["runs"]!["UC1"]!["recovery"]!["outcome"] = "skipped");
            Check("integrated", "Stale failure", r => r["runs"]!["UC1"]!["failure"]!["candidate"] = "build/orders@6");
            Check("closed", "integration IDs", r => r["runs"]!["UC2"] = new JsonObject());
            Check("closed", "feature IDs", r => r["features"] = new JsonObject());
            Check("closed", "application IDs", r => r["applications"] = new JsonObject());
            Check("closed", "support", r => r["applications"]!["sales"]!.AsObject().Remove("support"));
            Check("closed", "Stale acceptance", r => r["closure"]!["candidate"] = "build/orders@6");
            Check("closed", "Missing acceptance", r => r["closure"]!["decision"] = "pending");
            Check("closed", "full project", _ => { }, s => s["kind"] = "increment");
            Check("closed", "decision", _ => { }, s => s["outcomes"]!["UC2"]!.AsObject().Remove("decision"));
            Check("closed", "plan IDs", _ => { }, s => s["outcomes"]!["UC3"] = s["outcomes"]!["UC1"]!.DeepClone());
            Check("ready", "another launch", r => r["startup"]!["launch"] = "decision/launch@2");
            Check("ready", "address@revision", r => r["startup"]!["registry"] = "registry@0");
            Check("planned", "Stale requirement", r => r["plans"]!["UC1"]!["requirement"] = "requirement/behavior@2");
            Check("planned", "Conflicting exclusion", r => r["reviews"]!["data"]!["status"] = "notApplicable");
            Check("integrated", "Stale run", r => r["runs"]!["UC1"]!["requirement"] = "requirement/behavior@2");
            Check("integrated", "Reused scenario", r => r["runs"]!["UC1"]!["recovery"]!["evidence"] = "evidence/UC1/success@1");
        }
        finally { directory.Delete(true); }
        Console.WriteLine($"{total - failures}/{total} project delivery tests passed.");
        return failures;

        void Check(string gate, string? expected, Action<JsonObject> edit, Action<JsonObject>? editScope = null)
        {
            total++;
            File.Copy(Path.Combine(AppContext.BaseDirectory, "scope.json"), scopePath, true);
            var record = JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "delivery.json")))!.AsObject();
            if (editScope != null)
            {
                var scope = JsonNode.Parse(File.ReadAllText(scopePath))!.AsObject();
                editScope(scope);
                File.WriteAllText(scopePath, scope.ToJsonString());
                record["scopeSha256"] = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(scopePath))).ToLowerInvariant();
            }
            edit(record);
            File.WriteAllText(recordPath, record.ToJsonString());
            string? actual = null;
            try { ProjectDeliveryValidator.Validate(gate, scopePath, recordPath); }
            catch (InvalidDataException e) { actual = e.Message; }
            if (expected == null ? actual == null : actual?.Contains(expected, StringComparison.Ordinal) == true) return;
            failures++;
            Console.Error.WriteLine($"FAIL {gate}, expected {expected ?? "pass"}, received {actual ?? "pass"}");
        }
    }
}
