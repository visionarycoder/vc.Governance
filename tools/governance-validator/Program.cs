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

        var root = args.Length > 0 ? args[0] : ".";
        var errors = RepositoryValidator.ValidateRoot(root);
        if (errors.Count > 0)
        {
            Console.Error.WriteLine(string.Join('\n', errors));
            return 1;
        }
        Console.WriteLine("All markdown front‑matter validated successfully.");
        Console.WriteLine("All JSON artifacts validated successfully.");
        return 0;
    }
}
