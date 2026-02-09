using CycloneDX.CRA.Validator.Models;
using CycloneDX.CRA.Validator.Rules;
using CycloneDX.CRA.Validator.Rules.ComponentLevel;
using CycloneDX.Models;
using FluentAssertions;
using License = CycloneDX.Models.License;

namespace CycloneDX.CRA.Validator.Tests.Rules.ComponentLevel;

public class LicenceRuleTests
{
    private readonly LicenceRule _rule = new();

    [Fact]
    public void Evaluate_WithSpdxId_ReturnsPass()
    {
        var component = new Component
        {
            Name = "lib", Version = "1.0",
            Licenses = new List<LicenseChoice>
            {
                new() { License = new License { Id = "MIT" } }
            }
        };
        var context = CreateContext(component);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().BeEmpty();
    }

    [Fact]
    public void Evaluate_WithExpression_ReturnsPass()
    {
        var component = new Component
        {
            Name = "lib", Version = "1.0",
            Licenses = new List<LicenseChoice>
            {
                new() { Expression = "MIT OR Apache-2.0" }
            }
        };
        var context = CreateContext(component);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().BeEmpty();
    }

    [Fact]
    public void Evaluate_NoLicenses_ReturnsError()
    {
        var component = new Component { Name = "lib", Version = "1.0" };
        var context = CreateContext(component);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.Severity.Should().Be(ValidationSeverity.Error);
    }

    [Fact]
    public void Evaluate_NameOnly_ReturnsWarning()
    {
        var component = new Component
        {
            Name = "lib", Version = "1.0",
            Licenses = new List<LicenseChoice>
            {
                new() { License = new License { Name = "Some Custom License" } }
            }
        };
        var context = CreateContext(component);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.Severity.Should().Be(ValidationSeverity.Warning);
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
