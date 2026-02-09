using CycloneDX.CRA.Validator.Models;
using CycloneDX.CRA.Validator.Rules;
using CycloneDX.CRA.Validator.Rules.SbomLevel;
using CycloneDX.Models;
using FluentAssertions;

namespace CycloneDX.CRA.Validator.Tests.Rules.SbomLevel;

public class BomVersionRuleTests
{
    private readonly BomVersionRule _rule = new();

    [Fact]
    public void Evaluate_WithVersion1_ReturnsPass()
    {
        var bom = new Bom
        {
            SpecVersion = SpecificationVersion.v1_6,
            Version = 1
        };
        var context = CreateContext(bom);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().BeEmpty();
    }

    [Fact]
    public void Evaluate_NullVersion_ReturnsWarning()
    {
        var bom = new Bom
        {
            SpecVersion = SpecificationVersion.v1_6,
            Version = null
        };
        var context = CreateContext(bom);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.Severity.Should().Be(ValidationSeverity.Warning);
    }

    [Fact]
    public void Evaluate_WarningNotError_ForShouldRequirement()
    {
        var bom = new Bom
        {
            SpecVersion = SpecificationVersion.v1_6,
            Version = null
        };
        var context = CreateContext(bom);

        var findings = _rule.Evaluate(context).ToList();

        // EAR-14: SHOULD requirements produce Warning, not Error
        findings.Should().ContainSingle()
                .Which.Severity.Should().Be(ValidationSeverity.Warning);
        findings[0].RuleId.Should().Be("TR-S6");
    }

    private static RuleContext CreateContext(Bom bom) =>
        new(bom, new ValidationOptions(), new HashSet<string>());
}
