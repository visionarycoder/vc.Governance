using System.Text.Json;

namespace vc.Governance;

public static class WorkLifecycle
{
    public static string DeliveryGate(string kind, string target) => DeliveryGate(kind, target, false);

    public static string DeliveryGate(string kind, string target, bool ontologyDesign) => (kind, target) switch
    {
        (_, "Blocked") => "",
        (_, "Requested" or "Defined") => "ready",
        ("planning", _) => ontologyDesign ? "design" : "ready",
        ("integration", "Accepted" or "Completed") => "integrated",
        _ => "planned"
    };

    public static bool RequiresIntegrity(string kind, string target) =>
        kind != "planning" && target is "Accepted" or "Completed";

    private sealed record Rule(string From, string To, string Actor, string[] Checks, string Notify);
    private static readonly Rule[] Rules = JsonSerializer.Deserialize<Rule[]>(
        typeof(WorkLifecycle).Assembly.GetManifestResourceStream("work-transitions.json")!,
        new JsonSerializerOptions(JsonSerializerDefaults.Web))!;

    /// <summary>Check the independently resolved facts and return the required notification recipient.</summary>
    public static string Check(string from, string to, string role, string kind,
        IReadOnlyDictionary<string, string> receipts, bool held) => Check(from, to, role, kind, receipts, held, false);

    public static string Check(string from, string to, string role, string kind,
        IReadOnlyDictionary<string, string> receipts, bool held, bool ontologyDesign)
    {
        var rule = Rules.SingleOrDefault(r => r.From == from && r.To == to)
            ?? throw new InvalidDataException($"Transition {from} to {to} is unavailable.");
        if (rule.Actor != role) throw new InvalidDataException($"Expected actor {rule.Actor}.");
        if (held && to != "Blocked") throw new InvalidDataException("Blocking hold.");
        if (kind is not ("planning" or "contract" or "service" or "implementation" or "verification" or "operations" or "integration"))
            throw new InvalidDataException("Unknown work kind.");
        foreach (var check in rule.Checks) Need(check);
        Need("observation");
        Need("generation");
        if (DeliveryGate(kind, to, ontologyDesign) == "design") Need("design");
        if (kind != "planning" && to is "Assigned" or "In Progress" or "Ready for Review" or "Accepted" or "Completed")
        {
            Need("planned");
            if (kind == "service") Need("publication");
            if (RequiresIntegrity(kind, to))
            {
                Need("lsi");
                if (kind == "integration") Need("integrated");
            }
        }
        return rule.Notify;

        void Need(string name)
        {
            if (!receipts.TryGetValue(name, out var value) || string.IsNullOrWhiteSpace(value)
                || value.Any(char.IsWhiteSpace) || value.IndexOf('@') <= 0 || value.LastIndexOf('@') != value.IndexOf('@')
                || !int.TryParse(value.AsSpan(value.IndexOf('@') + 1), System.Globalization.NumberStyles.None,
                    System.Globalization.CultureInfo.InvariantCulture, out var revision) || revision <= 0)
                throw new InvalidDataException($"Missing or invalid receipt for {name}.");
        }
    }
}
