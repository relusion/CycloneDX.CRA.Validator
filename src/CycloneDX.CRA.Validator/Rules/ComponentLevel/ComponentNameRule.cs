using CycloneDX.CRA.Validator.Models;

namespace CycloneDX.CRA.Validator.Rules.ComponentLevel;

internal class ComponentNameRule : IComponentRule
{
    public string RuleId => "TR-C1";
    public string Category => "Component";

    public IEnumerable<ValidationFinding> Evaluate(ComponentContext context)
    {
        if (string.IsNullOrWhiteSpace(context.Component.Name))
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Error,
                RuleId: RuleId,
                Category: Category,
                Message: $"Component '{context.ComponentDisplayName}' has a missing or empty name.",
                ComponentRef: context.BomRef,
                ComponentName: context.ComponentDisplayName,
                TrSection: "5.5.1",
                Remediation: "Set the component name field.");
        }
    }
}
