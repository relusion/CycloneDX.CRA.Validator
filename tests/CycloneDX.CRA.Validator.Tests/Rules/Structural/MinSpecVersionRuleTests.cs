using CycloneDX.CRA.Validator.Models;
using CycloneDX.CRA.Validator.Rules;
using CycloneDX.CRA.Validator.Rules.Structural;
using CycloneDX.Models;
using FluentAssertions;

namespace CycloneDX.CRA.Validator.Tests.Rules.Structural;

public class MinSpecVersionRuleTests
{
    private readonly MinSpecVersionRule _rule = new();

    [Fact]
    public void Evaluate_V16_ReturnsPass()
    {
        var context = CreateContext(SpecificationVersion.v1_6);

        var result = _rule.Evaluate(context);

        result.IsBlocking.Should().BeFalse();
        result.Findings.Should().BeEmpty();
    }

    [Fact]
    public void Evaluate_V15_ReturnsBlockingError()
    {
        var context = CreateContext(SpecificationVersion.v1_5);

        var result = _rule.Evaluate(context);

        result.IsBlocking.Should().BeTrue();
        result.Findings.Should().ContainSingle()
              .Which.Severity.Should().Be(ValidationSeverity.Error);
    }

    [Fact]
    public void Evaluate_V14_ReturnsBlockingError()
    {
        var context = CreateContext(SpecificationVersion.v1_4);

        var result = _rule.Evaluate(context);

        result.IsBlocking.Should().BeTrue();
        result.Findings.Should().ContainSingle()
              .Which.RuleId.Should().Be("TR-T4");
    }

    [Fact]
    public void Evaluate_V15_MessageContainsSpecVersion()
    {
        var context = CreateContext(SpecificationVersion.v1_5);

        var result = _rule.Evaluate(context);

        result.Findings.Should().ContainSingle()
              .Which.Message.Should().Contain("1.6");
    }

    private static RuleContext CreateContext(SpecificationVersion version)
    {
        var bom = new Bom { SpecVersion = version };
        return new RuleContext(bom, new ValidationOptions(), new HashSet<string>());
    }
}
