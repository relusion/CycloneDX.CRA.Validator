using CycloneDX.Models;

namespace CycloneDX.CRA.Validator.Rules;

/// <summary>
/// Context provided to component-level and BSI property rules during validation.
/// </summary>
public class ComponentContext
{
    public Component Component { get; }
    public RuleContext RuleContext { get; }
    public string? BomRef { get; }
    public string ComponentDisplayName { get; }
    public bool IsInDependencyGraph { get; }
    public IReadOnlyDictionary<string, List<string>> BsiProperties { get; }

    internal ComponentContext(
        Component component,
        RuleContext ruleContext,
        IReadOnlyDictionary<string, List<string>> bsiProperties)
    {
        Component = component;
        RuleContext = ruleContext;
        BomRef = component.BomRef;
        ComponentDisplayName = string.IsNullOrEmpty(component.Version)
            ? component.Name ?? "(unnamed)"
            : $"{component.Name ?? "(unnamed)"}@{component.Version}";
        IsInDependencyGraph = !string.IsNullOrEmpty(component.BomRef)
            && ruleContext.DependencyRefs.Contains(component.BomRef);
        BsiProperties = bsiProperties;
    }
}
