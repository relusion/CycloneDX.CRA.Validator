using CycloneDX.CRA.Validator.Models;

namespace CycloneDX.CRA.Validator.Rules.ComponentLevel;

internal class UniqueIdentifierRule : IComponentRule
{
    public string RuleId => "TR-C6";
    public string Category => "Component";

    public IEnumerable<ValidationFinding> Evaluate(ComponentContext context)
    {
        var component = context.Component;

        bool hasPurl = !string.IsNullOrWhiteSpace(component.Purl);
        bool hasCpe = !string.IsNullOrWhiteSpace(component.Cpe);
        bool hasSwid = component.Swid != null;

        if (!hasPurl && !hasCpe && !hasSwid)
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Warning,
                RuleId: RuleId,
                Category: Category,
                Message: $"Component '{context.ComponentDisplayName}' has no unique identifier (PURL, CPE, or SWID).",
                ComponentRef: context.BomRef,
                ComponentName: context.ComponentDisplayName,
                TrSection: "5.5.6",
                Remediation: "Add a PURL, CPE, or SWID identifier to the component.");
        }
    }
}
