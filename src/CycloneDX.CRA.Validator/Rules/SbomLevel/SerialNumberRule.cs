using CycloneDX.CRA.Validator.Models;

namespace CycloneDX.CRA.Validator.Rules.SbomLevel;

internal class SerialNumberRule : ISbomRule
{
    public string RuleId => "TR-S5";
    public string Category => "SbomMetadata";

    public IEnumerable<ValidationFinding> Evaluate(RuleContext context)
    {
        var serialNumber = context.Bom.SerialNumber;

        if (string.IsNullOrWhiteSpace(serialNumber))
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Error,
                RuleId: RuleId,
                Category: Category,
                Message: "SBOM serialNumber is missing or empty.",
                TrSection: "5.4.5",
                Remediation: "Add a unique serial number in URN UUID format (e.g., 'urn:uuid:...').");
        }
    }
}
