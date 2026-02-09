using CycloneDX.CRA.Validator.Models;

namespace CycloneDX.CRA.Validator.Rules.SbomLevel;

internal class TimestampRule : ISbomRule
{
    public string RuleId => "TR-S2";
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
                Message: "SBOM metadata is missing. Cannot verify timestamp.",
                TrSection: "5.4.2",
                Remediation: "Add metadata with a valid ISO 8601 timestamp.");
            yield break;
        }

        if (metadata.Timestamp == null)
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Error,
                RuleId: RuleId,
                Category: Category,
                Message: "SBOM metadata.timestamp is missing.",
                TrSection: "5.4.2",
                Remediation: "Add a valid ISO 8601 timestamp to metadata.timestamp.");
        }
    }
}
