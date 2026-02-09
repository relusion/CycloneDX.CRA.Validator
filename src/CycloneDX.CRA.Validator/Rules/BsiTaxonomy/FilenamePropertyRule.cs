using CycloneDX.CRA.Validator.Helpers;
using CycloneDX.CRA.Validator.Models;

namespace CycloneDX.CRA.Validator.Rules.BsiTaxonomy;

internal class FilenamePropertyRule : IBsiPropertyRule
{
    public string RuleId => "TR-P4";
    public string Category => "BsiProperty";

    public IEnumerable<ValidationFinding> Evaluate(ComponentContext context)
    {
        if (!context.BsiProperties.TryGetValue(BsiPropertyHelper.Filename, out var values))
        {
            // Absence is acceptable per spec
            yield break;
        }

        if (values.Count > 1)
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Warning,
                RuleId: RuleId,
                Category: Category,
                Message: $"Component '{context.ComponentDisplayName}' has {values.Count} filename properties; at most one is expected.",
                ComponentRef: context.BomRef,
                ComponentName: context.ComponentDisplayName,
                TrSection: "5.6.4",
                Remediation: "Remove duplicate filename properties so at most one remains.");
        }

        foreach (var value in values)
        {
            if (value.Contains('/') || value.Contains('\\'))
            {
                yield return new ValidationFinding(
                    Severity: ValidationSeverity.Warning,
                    RuleId: RuleId,
                    Category: Category,
                    Message: $"Component '{context.ComponentDisplayName}' filename property '{value}' contains path separators.",
                    ComponentRef: context.BomRef,
                    ComponentName: context.ComponentDisplayName,
                    TrSection: "5.6.4",
                    Remediation: "Use a filename without path separators (no '/' or '\\').");
            }
        }
    }
}
