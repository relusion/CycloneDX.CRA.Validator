using CycloneDX.CRA.Validator.Models;
using CycloneDX.CRA.Validator.Rules;
using CycloneDX.CRA.Validator.Rules.ComponentLevel;
using CycloneDX.Models;
using FluentAssertions;

namespace CycloneDX.CRA.Validator.Tests.Rules.ComponentLevel;

public class ComponentTypeRuleTests
{
    private readonly ComponentTypeRule _rule = new();

    [Fact]
    public void Evaluate_WithLibraryType_ReturnsPass()
    {
        var component = new Component
        {
            Name = "lib", Version = "1.0",
            Type = Component.Classification.Library
        };
        var context = CreateContext(component);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().BeEmpty();
    }

    [Fact]
    public void Evaluate_WithFrameworkType_ReturnsPass()
    {
        var component = new Component
        {
            Name = "lib", Version = "1.0",
            Type = Component.Classification.Framework
        };
        var context = CreateContext(component);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().BeEmpty();
    }

    [Fact]
    public void Evaluate_NullType_ReturnsError()
    {
        var component = new Component
        {
            Name = "lib", Version = "1.0",
            Type = Component.Classification.Null
        };
        var context = CreateContext(component);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.Severity.Should().Be(ValidationSeverity.Error);
    }

    private static ComponentContext CreateContext(Component component)
    {
        var ruleContext = new RuleContext(
            new Bom { SpecVersion = SpecificationVersion.v1_6 },
            new ValidationOptions(),
            new HashSet<string>());
        return new ComponentContext(component, ruleContext,
            new Dictionary<string, List<string>>());
    }
}
