using System.Globalization;
using System.Text.Json;

namespace vc.Governance;

/// <summary>
/// A CEO-granted role-combination waiver (GOV-03). A waiver is a recorded, auditable governance
/// artifact, never prose. When a structurally valid, unexpired, unrevoked waiver whose scope matches
/// the suite and gate under validation is supplied, the delivery validator relaxes exactly the
/// enumerated separation-of-duties checks and still fails on everything else. The default
/// (no-waiver) path is unchanged.
/// </summary>
internal sealed record Waiver
{
    internal required string Suite { get; init; }
    internal required string Gate { get; init; }
    internal required string GrantedBy { get; init; }
    internal required string Decision { get; init; }
    internal required IReadOnlyList<string> CombinedRoles { get; init; }
    internal required string Reason { get; init; }
    internal string? Expires { get; init; }
    internal bool Revoked { get; init; }

    /// <summary>
    /// Loads and validates a waiver record from <c>waiver.json</c>. Throws
    /// <see cref="InvalidDataException"/> when the record is malformed, names an unexpected field,
    /// was not granted by the CEO, references a malformed decision, combines no roles, is expired,
    /// or is revoked. Scope matching against the suite and gate under validation happens separately.
    /// </summary>
    internal static Waiver Load(string path)
    {
        using var document = JsonDocument.Parse(File.ReadAllBytes(path));
        JsonElement root = document.RootElement;
        ProjectDeliveryValidator.Require(root.ValueKind == JsonValueKind.Object, "Waiver record must be a JSON object.");
        var allowed = new HashSet<string>(StringComparer.Ordinal)
        {
            "schemaVersion", "suite", "gate", "grantedBy", "decision", "combinedRoles", "reason", "expires", "revoked"
        };
        foreach (JsonProperty field in root.EnumerateObject())
            ProjectDeliveryValidator.Require(allowed.Contains(field.Name), $"Unexpected waiver field: {field.Name}.");
        ProjectDeliveryValidator.Require(
            root.TryGetProperty("schemaVersion", out JsonElement schema)
                && schema.ValueKind == JsonValueKind.Number && schema.GetInt32() == 1,
            "Unsupported waiver schema.");
        string suite = ProjectDeliveryValidator.Text(root, "suite");
        string gate = ProjectDeliveryValidator.Text(root, "gate");
        string grantedBy = ProjectDeliveryValidator.Text(root, "grantedBy");
        string decision = ProjectDeliveryValidator.Text(root, "decision");
        string reason = ProjectDeliveryValidator.Text(root, "reason");
        ProjectDeliveryValidator.Require(gate is "all" or "ready" or "design" or "planned" or "integrated" or "closed",
            "Unknown waiver gate.");
        ProjectDeliveryValidator.Require(grantedBy == "ceo", "Only the CEO may grant a role-combination waiver.");
        ProjectDeliveryValidator.ReceiptValue(decision, "decision");
        ProjectDeliveryValidator.Require(
            root.TryGetProperty("combinedRoles", out JsonElement roles)
                && roles.ValueKind == JsonValueKind.Array && roles.GetArrayLength() > 0,
            "Waiver must combine at least one role.");
        var combinedRoles = new List<string>();
        foreach (JsonElement role in roles.EnumerateArray())
        {
            ProjectDeliveryValidator.Require(role.ValueKind == JsonValueKind.String
                && !string.IsNullOrWhiteSpace(role.GetString()), "Combined roles must be non-empty strings.");
            combinedRoles.Add(role.GetString()!);
        }

        string? expires = null;
        if (root.TryGetProperty("expires", out JsonElement expiresField) && expiresField.ValueKind != JsonValueKind.Null)
        {
            ProjectDeliveryValidator.Require(expiresField.ValueKind == JsonValueKind.String
                && !string.IsNullOrWhiteSpace(expiresField.GetString()), "Waiver expiry must be a non-empty string.");
            expires = expiresField.GetString();
            ProjectDeliveryValidator.Require(
                DateOnly.TryParse(expires, CultureInfo.InvariantCulture, out DateOnly expiryDate),
                $"Waiver expiry is not a valid date: {expires}.");
            ProjectDeliveryValidator.Require(expiryDate >= DateOnly.FromDateTime(DateTime.UtcNow),
                $"Waiver expired on {expires}.");
        }

        bool revoked = false;
        if (root.TryGetProperty("revoked", out JsonElement revokedField) && revokedField.ValueKind != JsonValueKind.Null)
        {
            ProjectDeliveryValidator.Require(revokedField.ValueKind is JsonValueKind.True or JsonValueKind.False,
                "Waiver revoked flag must be a boolean.");
            revoked = revokedField.GetBoolean();
        }
        ProjectDeliveryValidator.Require(!revoked, "Waiver is revoked.");

        return new Waiver
        {
            Suite = suite,
            Gate = gate,
            GrantedBy = grantedBy,
            Decision = decision,
            CombinedRoles = combinedRoles,
            Reason = reason,
            Expires = expires,
            Revoked = revoked,
        };
    }
}