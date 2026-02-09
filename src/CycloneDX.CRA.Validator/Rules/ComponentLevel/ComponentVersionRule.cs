using CycloneDX.CRA.Validator.Models;

namespace CycloneDX.CRA.Validator.Rules.ComponentLevel;

internal class ComponentVersionRule : IComponentRule
{
    public string RuleId => "TR-C2";
    public string Category => "Component";

    public IEnumerable<ValidationFinding> Evaluate(ComponentContext context)
    {
        if (string.IsNullOrWhiteSpace(context.Component.Version))
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Error,
                RuleId: RuleId,
                Category: Category,
                Message: $"Component '{context.ComponentDisplayName}' has a missing or empty version.",
                ComponentRef: context.BomRef,
                ComponentName: context.ComponentDisplayName,
                TrSection: "5.5.2",
                Remediation: "Set the component version field.");
        }
    }
}
