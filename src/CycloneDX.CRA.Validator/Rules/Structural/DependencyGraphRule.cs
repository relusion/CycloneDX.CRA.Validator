using CycloneDX.CRA.Validator.Models;

namespace CycloneDX.CRA.Validator.Rules.Structural;

internal class DependencyGraphRule : IStructuralRule
{
    public string RuleId => "TR-T3";
    public string Category => "Structure";

    public StructuralRuleResult Evaluate(RuleContext context)
    {
        var bom = context.Bom;
        var components = bom.Components;

        if (components == null || components.Count == 0)
            return StructuralRuleResult.Pass();

        var findings = new List<ValidationFinding>();

        foreach (var component in components)
        {
            if (string.IsNullOrEmpty(component.BomRef))
                continue;

            if (!context.DependencyRefs.Contains(component.BomRef))
            {
                var displayName = string.IsNullOrEmpty(component.Version)
                    ? component.Name ?? "(unnamed)"
                    : $"{component.Name ?? "(unnamed)"}@{component.Version}";

                findings.Add(new ValidationFinding(
                    Severity: ValidationSeverity.Warning,
                    RuleId: RuleId,
                    Category: Category,
                    Message: $"Component '{displayName}' (bom-ref: {component.BomRef}) is not present in the dependency graph.",
                    ComponentRef: component.BomRef,
                    ComponentName: displayName,
                    TrSection: "5.3",
                    Remediation: "Add the component's bom-ref to the dependencies array."));
            }
        }

        return new StructuralRuleResult(findings, isBlocking: false);
    }
}
