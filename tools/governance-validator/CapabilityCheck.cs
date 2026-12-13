using System.Text.Json;

namespace vc.Governance;

/// <summary>
/// Role-to-skill capability enforcement (GOV-05). A dispatched work item cites the role it is
/// dispatched to and the Agentic skills the work invokes. The capability map is the authoritative
/// allow-list: a role may use its baseline skills plus its granted skills, and every other skill
/// is denied. The map is a recorded governance artifact, never prose. This check is structural and
/// deterministic; it never consults the network, and skill existence against the Agentic catalog
/// is verified separately by tools/check_role_skills.py.
/// </summary>
public static class CapabilityCheck
{
    /// <summary>
    /// Validates one dispatched work item against the capability map. Throws
    /// <see cref="InvalidDataException"/> when the work item or map is malformed, the role is
    /// unknown, or a cited skill is outside the role's baseline-plus-grants allow-list.
    /// </summary>
    public static void Validate(string workItemPath, string mapPath)
    {
        var (baseline, roles) = LoadMap(mapPath);
        var (role, skills) = LoadWorkItem(workItemPath);
        string kind = ResolveKind(role);
        ProjectDeliveryValidator.Require(roles.ContainsKey(kind), $"Unknown role: {role}.");
        var permitted = new HashSet<string>(baseline, StringComparer.Ordinal);
        foreach (string skill in roles[kind])
            permitted.Add(skill);
        foreach (string skill in skills)
            ProjectDeliveryValidator.Require(permitted.Contains(skill),
                $"Skill '{skill}' is not permitted for role '{kind}'.");
    }

    /// <summary>
    /// Loads the capability map. Throws <see cref="InvalidDataException"/> when the record is
    /// malformed, names an unexpected field, carries an unsupported schema, has an empty
    /// baseline, repeats a skill, or shapes roles incorrectly.
    /// </summary>
    internal static (HashSet<string> Baseline, Dictionary<string, HashSet<string>> Roles) LoadMap(string path)
    {
        using var document = JsonDocument.Parse(File.ReadAllBytes(path));
        JsonElement root = document.RootElement;
        ProjectDeliveryValidator.Require(root.ValueKind == JsonValueKind.Object, "Capability map must be a JSON object.");
        var allowed = new HashSet<string>(StringComparer.Ordinal) { "schemaVersion", "baseline", "roles" };
        foreach (JsonProperty field in root.EnumerateObject())
            ProjectDeliveryValidator.Require(allowed.Contains(field.Name), $"Unexpected capability map field: {field.Name}.");
        ProjectDeliveryValidator.Require(
            root.TryGetProperty("schemaVersion", out JsonElement schema)
                && schema.ValueKind == JsonValueKind.Number && schema.GetInt32() == 1,
            "Unsupported capability map schema.");
        ProjectDeliveryValidator.Require(
            root.TryGetProperty("baseline", out JsonElement baselineElement),
            "Capability map must carry a baseline.");
        var baseline = ReadSkills(baselineElement, "Capability map baseline");
        ProjectDeliveryValidator.Require(baseline.Count > 0, "Capability map baseline must not be empty.");
        ProjectDeliveryValidator.Require(
            root.TryGetProperty("roles", out JsonElement rolesElement)
                && rolesElement.ValueKind == JsonValueKind.Object,
            "Capability map roles must be a JSON object.");
        var roles = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        foreach (JsonProperty role in rolesElement.EnumerateObject())
        {
            ProjectDeliveryValidator.Require(roles.TryAdd(role.Name, ReadSkills(role.Value, $"Role '{role.Name}' skills")),
                $"Duplicate role in capability map: {role.Name}.");
            ProjectDeliveryValidator.Require(
                !roles[role.Name].Overlaps(baseline),
                $"Role '{role.Name}' must not repeat baseline entries.");
        }
        return (baseline, roles);
    }

    /// <summary>
    /// Loads a dispatched work item. Throws <see cref="InvalidDataException"/> when the record is
    /// malformed, names an unexpected field, omits the role or the skills citation, or repeats a
    /// cited skill. The skills citation is required; a work item that invokes no skill cites an
    /// empty array.
    /// </summary>
    internal static (string Role, List<string> Skills) LoadWorkItem(string path)
    {
        using var document = JsonDocument.Parse(File.ReadAllBytes(path));
        JsonElement root = document.RootElement;
        ProjectDeliveryValidator.Require(root.ValueKind == JsonValueKind.Object, "Work item must be a JSON object.");
        var allowed = new HashSet<string>(StringComparer.Ordinal) { "role", "skills" };
        foreach (JsonProperty field in root.EnumerateObject())
            ProjectDeliveryValidator.Require(allowed.Contains(field.Name), $"Unexpected work item field: {field.Name}.");
        string role = ProjectDeliveryValidator.Text(root, "role");
        ProjectDeliveryValidator.Require(root.TryGetProperty("skills", out JsonElement skillsElement),
            "Work item must cite its skills.");
        ProjectDeliveryValidator.Require(skillsElement.ValueKind == JsonValueKind.Array,
            "Work item skills must be a JSON array.");
        var skills = new List<string>();
        foreach (JsonElement item in skillsElement.EnumerateArray())
        {
            ProjectDeliveryValidator.Require(item.ValueKind == JsonValueKind.String
                && !string.IsNullOrWhiteSpace(item.GetString()), "Work item skills must be non-empty strings.");
            ProjectDeliveryValidator.Require(!skills.Contains(item.GetString()!),
                $"Duplicate cited skill: {item.GetString()}.");
            skills.Add(item.GetString()!);
        }
        return (role, skills);
    }

    /// <summary>
    /// Resolves a role address to its role kind: strip the leading "agent/" and take the first
    /// path segment. Parameterized role-document addresses such as agent/dev/component-id and
    /// concrete dispatch addresses such as agent/dev/orders resolve to the same kind, "dev".
    /// </summary>
    internal static string ResolveKind(string role)
    {
        string address = role.StartsWith("agent/", StringComparison.Ordinal) ? role["agent/".Length..] : role;
        string kind = address.Split('/')[0];
        ProjectDeliveryValidator.Require(!string.IsNullOrWhiteSpace(kind), "Work item role must resolve to a role kind.");
        return kind;
    }

    private static HashSet<string> ReadSkills(JsonElement element, string context)
    {
        ProjectDeliveryValidator.Require(element.ValueKind == JsonValueKind.Array, $"{context} must be a JSON array.");
        var skills = new HashSet<string>(StringComparer.Ordinal);
        foreach (JsonElement item in element.EnumerateArray())
        {
            ProjectDeliveryValidator.Require(item.ValueKind == JsonValueKind.String
                && !string.IsNullOrWhiteSpace(item.GetString()), $"{context} entries must be non-empty strings.");
            ProjectDeliveryValidator.Require(skills.Add(item.GetString()!), $"Duplicate skill in {context}: {item.GetString()}.");
        }
        return skills;
    }
}