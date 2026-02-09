using CycloneDX.CRA.Validator.Models;
using CycloneDX.CRA.Validator.Rules;
using CycloneDX.CRA.Validator.Rules.Structural;
using CycloneDX.Models;
using FluentAssertions;

namespace CycloneDX.CRA.Validator.Tests.Rules.Structural;

public class SchemaValidityRuleTests
{
    private readonly SchemaValidityRule _rule = new();

    [Fact]
    public void Evaluate_ValidBom_ReturnsPass()
    {
        var context = CreateContext(new Bom { SpecVersion = SpecificationVersion.v1_6 });

        var result = _rule.Evaluate(context);

        result.IsBlocking.Should().BeFalse();
        result.Findings.Should().BeEmpty();
    }

    [Fact]
    public void Evaluate_EmptyBom_ReturnsPass()
    {
        var context = CreateContext(new Bom());

        var result = _rule.Evaluate(context);

        result.IsBlocking.Should().BeFalse();
        result.Findings.Should().BeEmpty();
    }

    [Fact]
    public void RuleId_IsTRT1()
    {
        _rule.RuleId.Should().Be("TR-T1");
        _rule.Category.Should().Be("Structure");
    }

    private static RuleContext CreateContext(Bom bom) =>
        new(bom, new ValidationOptions(), new HashSet<string>());
}
