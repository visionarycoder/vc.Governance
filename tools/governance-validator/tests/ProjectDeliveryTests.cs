using System.Security.Cryptography;
using System.Text.Json.Nodes;

namespace vc.Governance.Tools.GovernanceValidator.Tests;

internal static class ProjectDeliveryTests
{
    public static int Run()
    {
        var directory = Directory.CreateTempSubdirectory("project-delivery-");
        string scopePath = Path.Combine(directory.FullName, "scope.json");
        string recordPath = Path.Combine(directory.FullName, "delivery.json");
        const string ontologyPath = "docs/business/ontology.md";
        const string returnsPath = "docs/business/ontologies/returns.md";
        string ontologyFile = Path.Combine(directory.FullName, ontologyPath);
        string returnsFile = Path.Combine(directory.FullName, returnsPath);
        Directory.CreateDirectory(Path.GetDirectoryName(returnsFile)!);
        string ontologyText = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, ontologyPath));
        int failures = 0, total = 0;
        try
        {
            Check("ready", null, r => { r.Remove("plans"); r.Remove("reviews"); r.Remove("ontologies"); },
                s => s["outcomes"]!["UC1"]!.AsObject().Remove("ontologyDomains"));
            Check("design", null, r => { r.Remove("plans"); r.Remove("reviews"); });
            Check("planned", null, r => { r.Remove("runs"); r.Remove("candidate"); });
            Check("integrated", null, r => r.Remove("closure"));
            Check("closed", null, _ => { });
            Check("unknown", "Unknown delivery gate", _ => { });
            Check("ready", "Stale", r => r["scopeSha256"] = "old");
            Check("ready", "scribe", r => r["startup"]!.AsObject().Remove("scribe"));
            Check("ready", "Separate qualification", r => r["startup"]!["taApproval"] = "startup/auditApproval@1");
            Check("ready", "holds", r => r["holds"] = new JsonArray("audit/hold"));
            Check("design", "Missing ontology domains", _ => { }, s => s["outcomes"]!["UC1"]!.AsObject().Remove("ontologyDomains"));
            Check("design", "Missing approved ontology publications", r => r.Remove("ontologies"));
            Check("planned", "Missing approved ontology publications", r => r.Remove("ontologies"));
            Check("design", "Invalid ontology artifact path", r => r["ontologies"]![0]!["path"] = "docs/design/system.md");
            Check("design", "Missing ontology artifact", _ => File.Delete(ontologyFile));
            Check("design", "Stale ontology artifact", _ => File.AppendAllText(ontologyFile, "Unpublished addition"));
            Check("design", "Expected an approved Product Owner ontology", r =>
                ReplaceOntology(r["ontologies"]![0]!, ontologyFile, ontologyText.Replace("status: approved", "status: draft")));
            Check("design", "requires approved nouns and verbs", r =>
                ReplaceOntology(r["ontologies"]![0]!, ontologyFile, ontologyText[..ontologyText.IndexOf("## ontology/", StringComparison.Ordinal)]));
            Check("design", "requires approved nouns and verbs", r =>
                ReplaceOntology(r["ontologies"]![0]!, ontologyFile,
                    ontologyText.Replace("## ontology/orders/order", "```text\n## ontology/orders/order") + "```\n"));
            Check("design", "ontology source", r =>
                ReplaceOntology(r["ontologies"]![0]!, ontologyFile, ontologyText.Replace("Source: requirement/behavior@1", "Source: requirement/behavior")));
            Check("design", "publication", r => r["ontologies"]![0]!.AsObject().Remove("publication"));
            Check("design", "exact approved business domains", _ => { }, AddReturnsDomain);
            Check("design", null, PublishReturns, AddReturnsDomain);
            Check("planned", "approved ontology nouns and verbs for returns", PublishReturns, AddReturnsDomain);
            Check("planned", "Cannot exclude terminology", r => r["reviews"]!["terminology"] = new JsonObject
            {
                ["status"] = "notApplicable",
                ["decision"] = "review/terminology@1",
                ["reason"] = "The design contains the terms."
            });
            Check("planned", "Missing planned ontology entry references", r => r["plans"]!["UC1"]!.AsObject().Remove("ontologyEntries"));
            Check("planned", "Stale ontology entry", r => r["plans"]!["UC1"]!["ontologyEntries"]!["ontology/orders/order"]!["revision"] = 2);
            Check("planned", "approved ontology nouns and verbs", r => r["plans"]!["UC1"]!["ontologyEntries"]!.AsObject().Remove("ontology/orders/order"));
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
            File.Copy(Path.Combine(AppContext.BaseDirectory, ontologyPath), ontologyFile, true);
            File.Delete(returnsFile);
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

        static void AddReturnsDomain(JsonObject scope) =>
            scope["outcomes"]!["UC1"]!["ontologyDomains"]!.AsArray().Add("returns");

        void PublishReturns(JsonObject record)
        {
            var publications = record["ontologies"]!.AsArray();
            var publication = publications[0]!.DeepClone();
            publication["path"] = returnsPath;
            publication["publication"] = "publication/ontology/returns@1";
            publication["ontologyDomains"] = new JsonArray("returns");
            ReplaceOntology(publication, returnsFile, ontologyText.Replace("ontology/orders/", "ontology/returns/"));
            publications.Add(publication);
        }

        static void ReplaceOntology(JsonNode publication, string file, string content)
        {
            File.WriteAllText(file, content);
            publication["sha256"] = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file))).ToLowerInvariant();
        }
    }
}
