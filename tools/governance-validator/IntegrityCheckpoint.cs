using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace vc.Governance;

internal sealed class IntegrityCheckpoint
{
    public required string State { get; init; }
    public required string Fingerprint { get; init; }
}
