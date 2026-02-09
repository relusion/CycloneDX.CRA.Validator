using CycloneDX.CRA.Validator.Models;
using CycloneDX.CRA.Validator.Rules;
using CycloneDX.CRA.Validator.Rules.ComponentLevel;
using CycloneDX.Models;
using FluentAssertions;

namespace CycloneDX.CRA.Validator.Tests.Rules.ComponentLevel;

public class ComponentVersionRuleTests
{
    private readonly ComponentVersionRule _rule = new();

    [Fact]
    public void Evaluate_WithVersion_ReturnsPass()
    {
        var component = new Component { Name = "lib", Version = "1.0.0" };
        var context = CreateContext(component);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().BeEmpty();
    }

    [Fact]
    public void Evaluate_NullVersion_ReturnsError()
    {
        var component = new Component { Name = "lib" };
        var context = CreateContext(component);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.Severity.Should().Be(ValidationSeverity.Error);
    }

    [Fact]
    public void Evaluate_EmptyVersion_ReturnsError()
    {
        var component = new Component { Name = "lib", Version = "" };
        var context = CreateContext(component);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.Severity.Should().Be(ValidationSeverity.Error);
    }

    [Fact]
    public void Evaluate_WhitespaceVersion_ReturnsError()
    {
        var component = new Component { Name = "lib", Version = "   " };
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
