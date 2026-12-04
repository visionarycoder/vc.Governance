using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace vc.Governance;

internal sealed class IntegrityRequirement
{
    public required string Id { get; init; }
    public required string Input { get; init; }
    public required List<string> ImplementedBy { get; init; }
    public required List<string> VerifiedBy { get; init; }
}
