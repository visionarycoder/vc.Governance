using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace vc.Governance;

internal sealed class IntegrityCorrection
{
    public required int Attempts { get; init; }
    public required int MaxAttempts { get; init; }
    public required List<string> Scope { get; init; }
    public required string State { get; init; }
}
