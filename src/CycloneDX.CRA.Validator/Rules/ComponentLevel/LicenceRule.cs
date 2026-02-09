using CycloneDX.CRA.Validator.Helpers;
using CycloneDX.CRA.Validator.Models;

namespace CycloneDX.CRA.Validator.Rules.ComponentLevel;

internal class LicenceRule : IComponentRule
{
    public string RuleId => "TR-C4";
    public string Category => "Component";

    public IEnumerable<ValidationFinding> Evaluate(ComponentContext context)
    {
        var licenses = context.Component.Licenses;

        if (licenses == null || licenses.Count == 0)
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Error,
                RuleId: RuleId,
                Category: Category,
                Message: $"Component '{context.ComponentDisplayName}' has no licence information.",
                ComponentRef: context.BomRef,
                ComponentName: context.ComponentDisplayName,
                TrSection: "5.5.4",
                Remediation: "Add at least one licence with a valid SPDX id or expression.");
            yield break;
        }

        bool hasSpdxId = false;
        bool hasExpression = false;
        bool hasNameOnly = false;

        foreach (var choice in licenses)
        {
            if (choice.Expression != null && !string.IsNullOrWhiteSpace(choice.Expression))
            {
                hasExpression = true;
            }
            else if (choice.License != null)
            {
                if (!string.IsNullOrWhiteSpace(choice.License.Id))
                    hasSpdxId = true;
                else if (!string.IsNullOrWhiteSpace(choice.License.Name))
                    hasNameOnly = true;
            }
        }

        if (!hasSpdxId && !hasExpression)
        {
            if (hasNameOnly)
            {
                yield return new ValidationFinding(
                    Severity: ValidationSeverity.Warning,
                    RuleId: RuleId,
                    Category: Category,
                    Message: $"Component '{context.ComponentDisplayName}' has licence(s) with name only (no SPDX id or expression).",
                    ComponentRef: context.BomRef,
                    ComponentName: context.ComponentDisplayName,
                    TrSection: "5.5.4",
                    Remediation: "Replace the licence name with a valid SPDX licence id or expression.");
            }
            else
            {
                yield return new ValidationFinding(
                    Severity: ValidationSeverity.Error,
                    RuleId: RuleId,
                    Category: Category,
                    Message: $"Component '{context.ComponentDisplayName}' has no valid licence identifier.",
                    ComponentRef: context.BomRef,
                    ComponentName: context.ComponentDisplayName,
                    TrSection: "5.5.4",
                    Remediation: "Add at least one licence with a valid SPDX id or expression.");
            }
        }
    }
}
