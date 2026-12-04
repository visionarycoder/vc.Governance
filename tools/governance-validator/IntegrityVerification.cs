using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace vc.Governance;

internal sealed class IntegrityVerification
{
    public required string Id { get; init; }
    public required string Artifact { get; init; }
    public required string Verifier { get; init; }
    public required string Outcome { get; init; }
    public required List<string> Verifies { get; init; }
    public required List<IntegrityEvidence> Evidence { get; init; }
}
