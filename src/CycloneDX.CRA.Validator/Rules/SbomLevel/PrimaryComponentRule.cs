using CycloneDX.CRA.Validator.Models;

namespace CycloneDX.CRA.Validator.Rules.SbomLevel;

internal class PrimaryComponentRule : ISbomRule
{
    public string RuleId => "TR-S3";
    public string Category => "SbomMetadata";

    public IEnumerable<ValidationFinding> Evaluate(RuleContext context)
    {
        var metadata = context.Bom.Metadata;

        if (metadata == null)
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Error,
                RuleId: RuleId,
                Category: Category,
                Message: "SBOM metadata is missing. Cannot verify primary component.",
                TrSection: "5.4.3",
                Remediation: "Add metadata with a primary component (metadata.component).");
            yield break;
        }

        if (metadata.Component == null)
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Error,
                RuleId: RuleId,
                Category: Category,
                Message: "Primary component (metadata.component) is missing.",
                TrSection: "5.4.3",
                Remediation: "Add the primary component to metadata.component.");
        }
    }
}
