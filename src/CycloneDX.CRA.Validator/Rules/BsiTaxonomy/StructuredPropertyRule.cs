using CycloneDX.CRA.Validator.Helpers;
using CycloneDX.CRA.Validator.Models;

namespace CycloneDX.CRA.Validator.Rules.BsiTaxonomy;

internal class StructuredPropertyRule : IBsiPropertyRule
{
    public string RuleId => "TR-P3";
    public string Category => "BsiProperty";

    public IEnumerable<ValidationFinding> Evaluate(ComponentContext context)
    {
        if (!context.BsiProperties.TryGetValue(BsiPropertyHelper.Structured, out var values))
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Error,
                RuleId: RuleId,
                Category: Category,
                Message: $"Component '{context.ComponentDisplayName}' is missing the BSI structured property.",
                ComponentRef: context.BomRef,
                ComponentName: context.ComponentDisplayName,
                TrSection: "5.6.3",
                Remediation: $"Add property '{BsiPropertyHelper.Structured}' with value 'structured' or 'unstructured'.");
            yield break;
        }

        if (values.Count > 1)
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Error,
                RuleId: RuleId,
                Category: Category,
                Message: $"Component '{context.ComponentDisplayName}' has {values.Count} '{BsiPropertyHelper.Structured}' properties; exactly one is required.",
                ComponentRef: context.BomRef,
                ComponentName: context.ComponentDisplayName,
                TrSection: "5.6.3",
                Remediation: "Remove duplicate structured properties so exactly one remains.");
            yield break;
        }

        var value = values[0];
        var allowed = BsiPropertyHelper.AllowedValues[BsiPropertyHelper.Structured];
        if (!allowed.Contains(value))
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Error,
                RuleId: RuleId,
                Category: Category,
                Message: $"Component '{context.ComponentDisplayName}' has invalid structured property value '{value}'. Allowed: {string.Join(", ", allowed)}.",
                ComponentRef: context.BomRef,
                ComponentName: context.ComponentDisplayName,
                TrSection: "5.6.3",
                Remediation: $"Set the value to 'structured' or 'unstructured'.");
        }
    }
}
