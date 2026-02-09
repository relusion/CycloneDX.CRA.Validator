using CycloneDX.CRA.Validator.Helpers;
using CycloneDX.CRA.Validator.Models;

namespace CycloneDX.CRA.Validator.Rules.BsiTaxonomy;

internal class AssociatedLicenceRule : IBsiPropertyRule
{
    public string RuleId => "TR-P5";
    public string Category => "BsiProperty";

    public IEnumerable<ValidationFinding> Evaluate(ComponentContext context)
    {
        if (!context.BsiProperties.TryGetValue(BsiPropertyHelper.AssociatedLicences, out var values))
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Error,
                RuleId: RuleId,
                Category: Category,
                Message: $"Component '{context.ComponentDisplayName}' is missing the BSI associated licence property.",
                ComponentRef: context.BomRef,
                ComponentName: context.ComponentDisplayName,
                TrSection: "5.6.5",
                Remediation: $"Add property '{BsiPropertyHelper.AssociatedLicences}' with a valid SPDX license identifier or expression.");
            yield break;
        }

        if (values.Count > 1)
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Error,
                RuleId: RuleId,
                Category: Category,
                Message: $"Component '{context.ComponentDisplayName}' has {values.Count} '{BsiPropertyHelper.AssociatedLicences}' properties; exactly one is required.",
                ComponentRef: context.BomRef,
                ComponentName: context.ComponentDisplayName,
                TrSection: "5.6.5",
                Remediation: "Remove duplicate associated licence properties so exactly one remains.");
            yield break;
        }

        var value = values[0];

        // Check if it's a valid SPDX license ID
        if (SpdxLicenseValidator.IsValidLicenseId(value))
            yield break;

        // Check if it's a valid SPDX expression
        if (SpdxLicenseValidator.IsValidExpression(value, out var unknownIds))
            yield break;

        yield return new ValidationFinding(
            Severity: ValidationSeverity.Error,
            RuleId: RuleId,
            Category: Category,
            Message: $"Component '{context.ComponentDisplayName}' has invalid associated licence value '{value}'."
                + (unknownIds.Count > 0 ? $" Unknown identifiers: {string.Join(", ", unknownIds)}." : string.Empty),
            ComponentRef: context.BomRef,
            ComponentName: context.ComponentDisplayName,
            TrSection: "5.6.5",
            Remediation: "Set the value to a valid SPDX license identifier (e.g., 'MIT') or expression (e.g., 'MIT OR Apache-2.0').");
    }
}
