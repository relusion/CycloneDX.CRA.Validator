using CycloneDX.CRA.Validator.Models;
using CycloneDX.CRA.Validator.Rules;
using CycloneDX.CRA.Validator.Rules.SbomLevel;
using CycloneDX.Models;
using FluentAssertions;

namespace CycloneDX.CRA.Validator.Tests.Rules.SbomLevel;

public class SpecVersionRuleTests
{
    private readonly SpecVersionRule _rule = new();

    [Fact]
    public void Evaluate_V16_ReturnsPass()
    {
        var bom = new Bom { SpecVersion = SpecificationVersion.v1_6 };
        var context = CreateContext(bom);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().BeEmpty();
    }

    [Fact]
    public void Evaluate_V15_ReturnsError()
    {
        var bom = new Bom { SpecVersion = SpecificationVersion.v1_5 };
        var context = CreateContext(bom);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.Severity.Should().Be(ValidationSeverity.Error);
    }

    [Fact]
    public void Evaluate_V14_ReturnsError()
    {
        var bom = new Bom { SpecVersion = SpecificationVersion.v1_4 };
        var context = CreateContext(bom);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.RuleId.Should().Be("TR-S4");
    }

    private static RuleContext CreateContext(Bom bom) =>
        new(bom, new ValidationOptions(), new HashSet<string>());
}
