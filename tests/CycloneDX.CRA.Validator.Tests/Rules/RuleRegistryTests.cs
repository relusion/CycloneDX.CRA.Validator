using CycloneDX.CRA.Validator.Rules;
using FluentAssertions;

namespace CycloneDX.CRA.Validator.Tests.Rules;

public class RuleRegistryTests
{
    [Fact]
    public void GetRules_V210_ReturnsRuleSet()
    {
        var ruleSet = RuleRegistry.GetRules("2.1.0");

        ruleSet.Should().NotBeNull();
        ruleSet.StructuralRules.Should().HaveCount(4);
        ruleSet.SbomRules.Should().HaveCount(6);
        ruleSet.ComponentRules.Should().HaveCount(8);
        ruleSet.BsiPropertyRules.Should().HaveCount(5);
    }

    [Fact]
    public void GetRules_UnsupportedVersion_Throws()
    {
        Action act = () => RuleRegistry.GetRules("99.0.0");

        act.Should().Throw<ArgumentException>()
           .WithMessage("*Unsupported TR version*");
    }
}
