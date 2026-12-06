using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace vc.Governance;

internal sealed class IntegrityInput
{
    public required string Address { get; init; }
    public required int Revision { get; init; }
    public required string Sha256 { get; init; }
}
