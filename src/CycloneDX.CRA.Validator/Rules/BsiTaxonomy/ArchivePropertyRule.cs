using CycloneDX.CRA.Validator.Helpers;
using CycloneDX.CRA.Validator.Models;

namespace CycloneDX.CRA.Validator.Rules.BsiTaxonomy;

internal class ArchivePropertyRule : IBsiPropertyRule
{
    public string RuleId => "TR-P2";
    public string Category => "BsiProperty";

    public IEnumerable<ValidationFinding> Evaluate(ComponentContext context)
    {
        if (!context.BsiProperties.TryGetValue(BsiPropertyHelper.Archive, out var values))
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Error,
                RuleId: RuleId,
                Category: Category,
                Message: $"Component '{context.ComponentDisplayName}' is missing the BSI archive property.",
                ComponentRef: context.BomRef,
                ComponentName: context.ComponentDisplayName,
                TrSection: "5.6.2",
                Remediation: $"Add property '{BsiPropertyHelper.Archive}' with value 'archive' or 'no archive'.");
            yield break;
        }

        if (values.Count > 1)
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Error,
                RuleId: RuleId,
                Category: Category,
                Message: $"Component '{context.ComponentDisplayName}' has {values.Count} '{BsiPropertyHelper.Archive}' properties; exactly one is required.",
                ComponentRef: context.BomRef,
                ComponentName: context.ComponentDisplayName,
                TrSection: "5.6.2",
                Remediation: "Remove duplicate archive properties so exactly one remains.");
            yield break;
        }

        var value = values[0];
        var allowed = BsiPropertyHelper.AllowedValues[BsiPropertyHelper.Archive];
        if (!allowed.Contains(value))
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Error,
                RuleId: RuleId,
                Category: Category,
                Message: $"Component '{context.ComponentDisplayName}' has invalid archive property value '{value}'. Allowed: {string.Join(", ", allowed)}.",
                ComponentRef: context.BomRef,
                ComponentName: context.ComponentDisplayName,
                TrSection: "5.6.2",
                Remediation: $"Set the value to 'archive' or 'no archive'.");
        }
    }
}
