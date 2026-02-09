using CycloneDX.CRA.Validator.Models;
using CycloneDX.CRA.Validator.Rules;
using CycloneDX.CRA.Validator.Rules.ComponentLevel;
using CycloneDX.Models;
using FluentAssertions;

namespace CycloneDX.CRA.Validator.Tests.Rules.ComponentLevel;

public class UniqueIdentifierRuleTests
{
    private readonly UniqueIdentifierRule _rule = new();

    [Fact]
    public void Evaluate_WithPurl_ReturnsPass()
    {
        var component = new Component
        {
            Name = "lib", Version = "1.0",
            Purl = "pkg:npm/express@4.18.0"
        };
        var context = CreateContext(component);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().BeEmpty();
    }

    [Fact]
    public void Evaluate_WithCpe_ReturnsPass()
    {
        var component = new Component
        {
            Name = "lib", Version = "1.0",
            Cpe = "cpe:2.3:a:vendor:product:1.0:*:*:*:*:*:*:*"
        };
        var context = CreateContext(component);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().BeEmpty();
    }

    [Fact]
    public void Evaluate_NoIdentifier_ReturnsWarning()
    {
        var component = new Component { Name = "lib", Version = "1.0" };
        var context = CreateContext(component);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.Severity.Should().Be(ValidationSeverity.Warning);
    }

    [Fact]
    public void Evaluate_WarningNotError_ForShouldRequirement()
    {
        var component = new Component { Name = "lib", Version = "1.0" };
        var context = CreateContext(component);

        var findings = _rule.Evaluate(context).ToList();

        // EAR-14: SHOULD requirements produce Warning, not Error
        findings.Should().ContainSingle()
                .Which.Severity.Should().NotBe(ValidationSeverity.Error);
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
