using CycloneDX.CRA.Validator.Models;
using CycloneDX.Models;

namespace CycloneDX.CRA.Validator.Rules.Structural;

internal class MinSpecVersionRule : IStructuralRule
{
    public string RuleId => "TR-T4";
    public string Category => "Structure";

    private static readonly SpecificationVersion MinRequired = SpecificationVersion.v1_6;

    // Highest version we know about for informational purposes
    private static readonly SpecificationVersion HighestKnown = SpecificationVersion.v1_6;

    public StructuralRuleResult Evaluate(RuleContext context)
    {
        var specVersion = context.Bom.SpecVersion;

        if (specVersion < MinRequired)
        {
            var finding = new ValidationFinding(
                Severity: ValidationSeverity.Error,
                RuleId: RuleId,
                Category: Category,
                Message: $"specVersion '{context.Bom.SpecVersionString}' is below the minimum required version 1.6.",
                TrSection: "5.1",
                Remediation: "Regenerate the SBOM with CycloneDX spec version 1.6 or higher.");

            return StructuralRuleResult.Blocking(finding);
        }

        if (specVersion > HighestKnown)
        {
            var finding = new ValidationFinding(
                Severity: ValidationSeverity.Info,
                RuleId: RuleId,
                Category: Category,
                Message: $"specVersion '{context.Bom.SpecVersionString}' is newer than the highest validated version (1.6). Validation will proceed with existing rules.",
                TrSection: "5.1");

            return StructuralRuleResult.NonBlocking(finding);
        }

        return StructuralRuleResult.Pass();
    }
}
