using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace vc.Governance;

internal sealed class IntegrityImplementation
{
    public required string Id { get; init; }
    public required string Artifact { get; init; }
    public required string Author { get; init; }
    public required List<string> Satisfies { get; init; }
}
