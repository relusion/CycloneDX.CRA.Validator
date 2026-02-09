using CycloneDX.CRA.Validator.Models;
using CycloneDX.Models;

namespace CycloneDX.CRA.Validator.Rules.SbomLevel;

internal class SpecVersionRule : ISbomRule
{
    public string RuleId => "TR-S4";
    public string Category => "SbomMetadata";

    public IEnumerable<ValidationFinding> Evaluate(RuleContext context)
    {
        if (context.Bom.SpecVersion < SpecificationVersion.v1_6)
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Error,
                RuleId: RuleId,
                Category: Category,
                Message: $"specVersion '{context.Bom.SpecVersionString}' is below the required version 1.6.",
                TrSection: "5.4.4",
                Remediation: "Regenerate the SBOM with CycloneDX spec version 1.6 or higher.");
        }
    }
}
