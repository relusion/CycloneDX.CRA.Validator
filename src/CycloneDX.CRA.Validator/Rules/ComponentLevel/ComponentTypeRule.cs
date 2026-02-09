using CycloneDX.CRA.Validator.Models;
using CycloneDX.Models;

namespace CycloneDX.CRA.Validator.Rules.ComponentLevel;

internal class ComponentTypeRule : IComponentRule
{
    public string RuleId => "TR-C7";
    public string Category => "Component";

    public IEnumerable<ValidationFinding> Evaluate(ComponentContext context)
    {
        var component = context.Component;

        // CycloneDX.Core deserializes the type enum; if it's the default (null-equivalent),
        // the type was not specified. Classification enum default is 0 which may be valid.
        // Check if type is set to a known classification.
        if (component.Type == Component.Classification.Null)
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Error,
                RuleId: RuleId,
                Category: Category,
                Message: $"Component '{context.ComponentDisplayName}' has no type specified.",
                ComponentRef: context.BomRef,
                ComponentName: context.ComponentDisplayName,
                TrSection: "5.5.7",
                Remediation: "Set the component type field (e.g., library, framework, application).");
        }
    }
}
