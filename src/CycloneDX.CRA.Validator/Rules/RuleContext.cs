using CycloneDX.CRA.Validator.Models;
using CycloneDX.Models;

namespace CycloneDX.CRA.Validator.Rules;

/// <summary>
/// Context provided to SBOM-level and structural rules during validation.
/// </summary>
public class RuleContext
{
    public Bom Bom { get; }
    public ValidationOptions Options { get; }
    public HashSet<string> DependencyRefs { get; }

    internal RuleContext(Bom bom, ValidationOptions options, HashSet<string> dependencyRefs)
    {
        Bom = bom;
        Options = options;
        DependencyRefs = dependencyRefs;
    }
}
