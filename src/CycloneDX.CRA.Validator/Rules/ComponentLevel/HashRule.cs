using CycloneDX.CRA.Validator.Models;
using CycloneDX.Models;

namespace CycloneDX.CRA.Validator.Rules.ComponentLevel;

internal class HashRule : IComponentRule
{
    public string RuleId => "TR-C5";
    public string Category => "Component";

    private static readonly HashSet<Hash.HashAlgorithm> WeakAlgorithms = new()
    {
        Hash.HashAlgorithm.MD5,
        Hash.HashAlgorithm.SHA_1,
    };

    public IEnumerable<ValidationFinding> Evaluate(ComponentContext context)
    {
        var hashes = context.Component.Hashes;

        if (hashes == null || hashes.Count == 0)
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Error,
                RuleId: RuleId,
                Category: Category,
                Message: $"Component '{context.ComponentDisplayName}' has no hash values.",
                ComponentRef: context.BomRef,
                ComponentName: context.ComponentDisplayName,
                TrSection: "5.5.5",
                Remediation: "Add at least one hash value (SHA-256 or stronger recommended).");
            yield break;
        }

        bool hasStrongHash = false;

        foreach (var hash in hashes)
        {
            if (!WeakAlgorithms.Contains(hash.Alg))
            {
                hasStrongHash = true;
                break;
            }
        }

        if (!hasStrongHash)
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Warning,
                RuleId: RuleId,
                Category: Category,
                Message: $"Component '{context.ComponentDisplayName}' only has weak hash algorithms (MD5/SHA-1). SHA-256 or stronger is recommended.",
                ComponentRef: context.BomRef,
                ComponentName: context.ComponentDisplayName,
                TrSection: "5.5.5",
                Remediation: "Add a SHA-256 or stronger hash in addition to existing hashes.");
        }
    }
}
