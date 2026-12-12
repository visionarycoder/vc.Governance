using System.Security.Cryptography;
using System.Text.Json;

namespace vc.Governance;

public static class ProjectDeliveryValidator
{
    public static void Validate(string stage, string scopePath, string deliveryPath, string? suiteRoot = null, string? waiverPath = null)
    {
        byte[] scope = File.ReadAllBytes(scopePath);
        using var baseline = JsonDocument.Parse(scope);
        using var record = JsonDocument.Parse(File.ReadAllBytes(deliveryPath));
        Waiver? waiver = waiverPath == null ? null : Waiver.Load(waiverPath);
        Validate(stage, baseline.RootElement, record.RootElement, Digest(scope),
            Path.GetFullPath(suiteRoot ?? Path.GetDirectoryName(Path.GetFullPath(scopePath))!), waiver);
    }

    private static void Validate(string stage, JsonElement scope, JsonElement record, string digest, string suiteRoot, Waiver? waiver = null)
    {
        Require(stage is "ready" or "design" or "planned" or "integrated" or "closed", "Unknown delivery gate.");
        Unique(scope);
        Unique(record);
        Require(scope.GetProperty("schemaVersion").GetInt32() == 1 && record.GetProperty("schemaVersion").GetInt32() == 1,
            "Unsupported delivery schema.");
        Require(Text(scope, "suite") == Text(record, "suite") && Text(record, "scopeSha256") == digest, "Stale or mismatched scope.");
        Receipt(scope, "launch");
        var startup = record.GetProperty("startup");
        Require(Text(startup, "launch") == Text(scope, "launch"), "Startup belongs to another launch.");
        Receipts(startup, "workspace technology scribe auditor supervisor registry grantsAudit ontology discovery handoff qualification taApproval auditApproval reconciliation ready");
        if (waiver != null)
        {
            Require(waiver.Suite == Text(scope, "suite"), $"Role-combination waiver is scoped to another suite ({waiver.Suite}).");
            Require(waiver.Gate == "all" || waiver.Gate == stage, $"Role-combination waiver does not apply to the {stage} gate.");
        }
        else
        {
            Require(Text(startup, "ontology") != Text(startup, "discovery"), "Discovery and ontology require separate work items.");
            Require(Text(startup, "taApproval") != Text(startup, "auditApproval"), "Separate qualification decisions required.");
        }
        Require(record.GetProperty("holds").GetArrayLength() == 0, "Open blocking holds.");
        if (stage == "ready") return;

        string kind = Text(scope, "kind");
        Require(kind is "increment" or "project", "Unknown baseline kind.");
        if (stage == "closed") Require(kind == "project", "Closure requires the full project baseline.");
        Receipts(scope, "originalInventory changeHistory scopeApproval");
        var required = new Dictionary<string, HashSet<string>>();
        var applications = new HashSet<string>();
        var features = new HashSet<string>();
        foreach (var item in scope.GetProperty("outcomes").EnumerateObject())
        {
            string app = Text(item.Value, "application");
            string feature = Text(item.Value, "feature");
            Require(!app.Contains('/') && !feature.Contains('/'), "Application and feature IDs cannot contain a slash.");
            Text(item.Value, "useCase");
            Receipt(item.Value, "source");
            string disposition = Text(item.Value, "disposition");
            if (disposition == "required")
            {
                Receipt(item.Value, "requirement");
                required.Add(item.Name, OntologyBaseline.Domains(item.Value));
                applications.Add(app);
                features.Add(app + "/" + feature);
            }
            else
            {
                Require(disposition is "removed" or "deferred", $"Unknown disposition for {item.Name}.");
                Receipt(item.Value, "decision");
                Text(item.Value, "reason");
                if (disposition == "deferred") { Text(item.Value, "owner"); Text(item.Value, "revisit"); }
            }
        }
        Require(required.Count > 0, "No required outcomes.");
        var ontology = new OntologyBaseline(suiteRoot, record, required.Values.SelectMany(domains => domains).ToHashSet());
        if (stage == "design") return;

        var reviews = record.GetProperty("reviews");
        Exact(reviews, "behavior terminology performance resilience security data regulatory accessibility operations verification technology".Split(' '), "review");
        foreach (var review in reviews.EnumerateObject())
        {
            var row = review.Value;
            string status = Text(row, "status");
            Require(status is "applicable" or "notApplicable", $"Unresolved review: {review.Name}.");
            Receipt(row, "decision");
            if (status == "applicable")
            {
                Receipts(row, "requirement testDesign");
                Text(row, "criterion");
            }
            else
            {
                Require(review.Name is not ("behavior" or "terminology" or "verification"), $"Cannot exclude {review.Name}.");
                Require(!row.TryGetProperty("requirement", out _) && !row.TryGetProperty("criterion", out _)
                    && !row.TryGetProperty("testDesign", out _), $"Conflicting exclusion for {review.Name}.");
                Text(row, "reason");
            }
        }

        Receipts(record, "systemDesign designApproval verificationDesign schedule");
        Require(required.ContainsKey(Text(record, "firstUseCase")), "First use case must identify a required outcome.");
        var plans = record.GetProperty("plans");
        Exact(plans, required.Keys, "plan");
        foreach (var plan in plans.EnumerateObject())
        {
            Require(Text(plan.Value, "requirement") == Text(scope.GetProperty("outcomes").GetProperty(plan.Name), "requirement"),
                $"Stale requirement: {plan.Name}.");
            Receipts(plan.Value, "requirement interactions dependencies environment data cleanup substitutePolicy");
            ontology.ValidateReferences(plan.Value, required[plan.Name]);
            foreach (string scenario in new[] { "success", "failure", "recovery" }) Text(plan.Value, scenario);
        }
        if (stage == "planned") return;

        var runs = record.GetProperty("runs");
        Exact(runs, required.Keys, "integration");
        foreach (var run in runs.EnumerateObject())
        {
            var row = run.Value;
            Require(Text(row, "requirement") == Text(plans.GetProperty(run.Name), "requirement"), $"Stale run: {run.Name}.");
            Require(Text(row, "interactions") == Text(plans.GetProperty(run.Name), "interactions"), $"Changed interactions: {run.Name}.");
            Require(Text(row, "mode") == "real", "Substitutes cannot establish integration.");
            Receipts(row, "consumer provider publication verifiedChangeSet taAcceptance");
            var observations = new HashSet<string>();
            foreach (string scenario in new[] { "success", "failure", "recovery" })
            {
                var result = row.GetProperty(scenario);
                Require(Text(result, "outcome") == "passed", $"Missing passing {scenario} for {run.Name}.");
                Require(Text(result, "candidate") == Text(record, "candidate"), $"Stale {scenario} for {run.Name}.");
                Receipt(result, "evidence");
                Require(observations.Add(Text(result, "evidence")), $"Reused scenario receipt for {run.Name}.");
            }
        }
        Receipt(record, "candidate");
        if (stage == "integrated") return;

        var featureDecisions = record.GetProperty("features");
        Exact(featureDecisions, features, "feature");
        foreach (var feature in featureDecisions.EnumerateObject())
            Accept(feature.Value, record, "po sa ta");
        var appDecisions = record.GetProperty("applications");
        Exact(appDecisions, applications, "application");
        foreach (var app in appDecisions.EnumerateObject())
            Accept(app.Value, record, "po sa ta quality release health recovery documentation support");
        Accept(record.GetProperty("closure"), record, "reconciliation obligations risks audit pm scribe");
    }

    private static void Accept(JsonElement row, JsonElement record, string keys)
    {
        Require(Text(row, "candidate") == Text(record, "candidate"), "Stale acceptance.");
        Require(Text(row, "decision") == "accepted", "Missing acceptance.");
        Receipts(row, keys);
    }

    private static void Unique(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Array)
            foreach (var item in element.EnumerateArray()) Unique(item);
        if (element.ValueKind != JsonValueKind.Object) return;
        var names = new HashSet<string>();
        foreach (var field in element.EnumerateObject())
        {
            Require(!string.IsNullOrWhiteSpace(field.Name) && names.Add(field.Name), $"Empty or duplicate key: {field.Name}.");
            Unique(field.Value);
        }
    }

    private static void Exact(JsonElement map, IEnumerable<string> expected, string label)
    {
        var keys = map.EnumerateObject().Select(p => p.Name).ToHashSet();
        Require(keys.SetEquals(expected), $"Missing or unexpected {label} IDs: {string.Join(", ", expected.Except(keys).Concat(keys.Except(expected)))}.");
    }

    private static void Receipts(JsonElement row, string keys)
    {
        foreach (string key in keys.Split(' ')) Receipt(row, key);
    }

    internal static void Receipt(JsonElement row, string key) => ReceiptValue(Text(row, key), key);

    internal static void ReceiptValue(string value, string key)
    {
        int separator = value.LastIndexOf('@');
        Require(separator > 0 && value.IndexOf('@') == separator && !value.Any(char.IsWhiteSpace)
            && int.TryParse(value.AsSpan(separator + 1), System.Globalization.NumberStyles.None,
                System.Globalization.CultureInfo.InvariantCulture, out int revision) && revision > 0, $"Expected address@revision for {key}.");
    }

    internal static string Text(JsonElement row, string key)
    {
        if (!row.TryGetProperty(key, out var field) || field.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(field.GetString()))
            throw new InvalidDataException($"Missing or invalid {key}.");
        return field.GetString()!;
    }

    internal static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidDataException(message);
    }

    internal static string Digest(ReadOnlySpan<byte> bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
}
