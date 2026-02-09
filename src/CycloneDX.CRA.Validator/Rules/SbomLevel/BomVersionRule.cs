using CycloneDX.CRA.Validator.Models;

namespace CycloneDX.CRA.Validator.Rules.SbomLevel;

internal class BomVersionRule : ISbomRule
{
    public string RuleId => "TR-S6";
    public string Category => "SbomMetadata";

    public IEnumerable<ValidationFinding> Evaluate(RuleContext context)
    {
        // version is an int with default 0 in CycloneDX.Core
        // A version of 0 likely means it was not explicitly set
        if (context.Bom.Version == null || context.Bom.Version < 1)
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Warning,
                RuleId: RuleId,
                Category: Category,
                Message: "SBOM version is not set. The BOM version SHOULD be present.",
                TrSection: "5.4.6",
                Remediation: "Set the BOM version field (e.g., version: 1).");
        }
    }
}
