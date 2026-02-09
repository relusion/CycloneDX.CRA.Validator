using CycloneDX.CRA.Validator.Models;

namespace CycloneDX.CRA.Validator.Rules.ComponentLevel;

internal class DependencyRule : IComponentRule
{
    public string RuleId => "TR-C8";
    public string Category => "Component";

    public IEnumerable<ValidationFinding> Evaluate(ComponentContext context)
    {
        // Skip if component has no bom-ref (can't be in dependency graph without one)
        if (string.IsNullOrEmpty(context.BomRef))
            yield break;

        if (!context.IsInDependencyGraph)
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Warning,
                RuleId: RuleId,
                Category: Category,
                Message: $"Component '{context.ComponentDisplayName}' is not referenced in the dependency graph.",
                ComponentRef: context.BomRef,
                ComponentName: context.ComponentDisplayName,
                TrSection: "5.5.8",
                Remediation: "Add this component's bom-ref to the dependencies array.");
        }
    }
}
