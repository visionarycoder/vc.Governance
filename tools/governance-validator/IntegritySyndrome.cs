using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace vc.Governance;

internal sealed class IntegritySyndrome
{
    public required string Id { get; init; }
    public required string Code { get; init; }
    public required string Severity { get; init; }
    public required string Owner { get; init; }
    public required string State { get; init; }
    public required List<string> References { get; init; }
}
