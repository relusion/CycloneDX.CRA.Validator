using CycloneDX.CRA.Validator.Helpers;
using CycloneDX.CRA.Validator.Models;

namespace CycloneDX.CRA.Validator.Rules.BsiTaxonomy;

internal class ExecutablePropertyRule : IBsiPropertyRule
{
    public string RuleId => "TR-P1";
    public string Category => "BsiProperty";

    public IEnumerable<ValidationFinding> Evaluate(ComponentContext context)
    {
        if (!context.BsiProperties.TryGetValue(BsiPropertyHelper.Executable, out var values))
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Error,
                RuleId: RuleId,
                Category: Category,
                Message: $"Component '{context.ComponentDisplayName}' is missing the BSI executable property.",
                ComponentRef: context.BomRef,
                ComponentName: context.ComponentDisplayName,
                TrSection: "5.6.1",
                Remediation: $"Add property '{BsiPropertyHelper.Executable}' with value 'executable' or 'non-executable'.");
            yield break;
        }

        if (values.Count > 1)
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Error,
                RuleId: RuleId,
                Category: Category,
                Message: $"Component '{context.ComponentDisplayName}' has {values.Count} '{BsiPropertyHelper.Executable}' properties; exactly one is required.",
                ComponentRef: context.BomRef,
                ComponentName: context.ComponentDisplayName,
                TrSection: "5.6.1",
                Remediation: "Remove duplicate executable properties so exactly one remains.");
            yield break;
        }

        var value = values[0];
        var allowed = BsiPropertyHelper.AllowedValues[BsiPropertyHelper.Executable];
        if (!allowed.Contains(value))
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Error,
                RuleId: RuleId,
                Category: Category,
                Message: $"Component '{context.ComponentDisplayName}' has invalid executable property value '{value}'. Allowed: {string.Join(", ", allowed)}.",
                ComponentRef: context.BomRef,
                ComponentName: context.ComponentDisplayName,
                TrSection: "5.6.1",
                Remediation: $"Set the value to 'executable' or 'non-executable'.");
        }
    }
}
