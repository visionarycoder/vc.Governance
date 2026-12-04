using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace vc.Governance;

internal sealed class IntegrityEvidence
{
    public required string Input { get; init; }
    public required int Revision { get; init; }
    public required string Sha256 { get; init; }
}
