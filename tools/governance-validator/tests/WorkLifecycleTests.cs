
namespace vc.Governance.Tools.GovernanceValidator.Tests;

internal static class WorkLifecycleTests
{
    public static int Run()
    {
        int failed = 0, total = 0;
        if (WorkLifecycle.DeliveryGate("planning", "Assigned") != "ready"
            || WorkLifecycle.DeliveryGate("service", "Assigned") != "planned"
            || WorkLifecycle.DeliveryGate("integration", "Completed") != "integrated"
            || WorkLifecycle.DeliveryGate("service", "Blocked") != ""
            || !WorkLifecycle.RequiresIntegrity("contract", "Accepted")
            || WorkLifecycle.RequiresIntegrity("planning", "Accepted"))
            throw new InvalidDataException("Incorrect delivery or integrity gate selection.");
        var keys = "observation generation request scope criteria owners assignment reviewerList dependencies plan confirmation authority candidate diff lineage approvals independentVerification reconciliation resolution revocation reason invalidation design planned publication lsi integrated".Split(' ');
        var path = new[] { "Absent", "Requested", "Defined", "Assigned", "In Progress", "Ready for Review", "Accepted", "Completed" };
        for (int i = 0; i < path.Length - 1; i++)
        {
            string role = i is 3 or 4 ? "Worker" : "PM";
            Check(path[i], path[i + 1], role, true);
            Check(path[i], path[i + 1], role, true, "planned", kind: "planning");
            Check(path[i], path[i + 1], role, true, kind: "planning", ontologyDesign: true);
            Check(path[i], path[i + 1], role, i < 2, "design", kind: "planning", ontologyDesign: true);
            if (WorkLifecycle.DeliveryGate("planning", path[i + 1], true) != (i < 2 ? "ready" : "design"))
                throw new InvalidDataException("Design requires a published ontology from assignment onward.");
            if (WorkLifecycle.DeliveryGate("planning", path[i + 1]) != "ready")
                throw new InvalidDataException("Planning requires readiness throughout its lifecycle.");
            Check(path[i], path[i + 1], role == "PM" ? "Worker" : "PM", false);
            Check(path[i], path[i + 1], role, false, held: true);
            if (i > 0) Check(path[i], "Blocked", "PM", true, held: true);
        }
        foreach (string kind in new[] { "contract", "service", "implementation", "verification", "operations", "integration" })
            Check("Defined", "Assigned", "PM", false, "planned", kind: kind);
        Check("Defined", "Assigned", "PM", false, kind: "discovery");
        Check("Assigned", "In Progress", "Worker", false, "authority", kind: "planning");
        Check("Assigned", "In Progress", "Worker", false, "confirmation", kind: "planning");
        Check("Assigned", "In Progress", "Worker", false, "confirmation", kind: "implementation");
        Check("Ready for Review", "Accepted", "PM", false, "independentVerification", kind: "planning");
        Check("Blocked", "In Progress", "Worker", false);
        Check("Blocked", "Defined", "PM", true);
        Check("Completed", "Blocked", "PM", false, "invalidation");
        Check("Assigned", "In Progress", "Worker", false, "publication");
        Check("Assigned", "In Progress", "Worker", true, "publication", kind: "contract");
        Check("Defined", "Assigned", "PM", false, "dependencies");
        Check("Accepted", "Completed", "PM", false, "lsi");
        Check("Ready for Review", "Accepted", "PM", false, "integrated", kind: "integration");
        Check("Requested", "Completed", "PM", false);
        Console.WriteLine($"{total - failed}/{total} work lifecycle tests passed.");
        return failed;

        void Check(string from, string to, string actor, bool expected, string? omit = null, bool held = false,
            string kind = "service", bool ontologyDesign = false)
        {
            total++;
            var evidence = keys.Where(x => x != omit).ToDictionary(x => x, x => x + "@1");
            bool passed;
            try { passed = WorkLifecycle.Check(from, to, actor, kind, evidence, held, ontologyDesign).Length > 0; }
            catch (InvalidDataException) { passed = false; }
            if (passed != expected) { failed++; Console.Error.WriteLine($"FAIL {from} -> {to} ({actor}, {omit})"); }
        }
    }
}
