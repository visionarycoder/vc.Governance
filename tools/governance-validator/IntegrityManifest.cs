using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace vc.Governance;

internal sealed class IntegrityManifest
{
    public required int SchemaVersion { get; init; }
    public required string ChangeSet { get; init; }
    public required string Gate { get; init; }
    public required List<IntegrityInput> Inputs { get; init; }
    public required List<IntegrityRequirement> Requirements { get; init; }
    public required List<IntegrityImplementation> Implementations { get; init; }
    public required List<IntegrityVerification> Verifications { get; init; }
    public required List<IntegritySyndrome> Syndromes { get; init; }
    public required IntegrityCorrection Correction { get; init; }
    public required IntegrityCheckpoint Checkpoint { get; init; }
}
