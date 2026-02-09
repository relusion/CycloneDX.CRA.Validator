using CycloneDX.CRA.Validator.Models;
using CycloneDX.CRA.Validator.Rules;
using CycloneDX.CRA.Validator.Rules.SbomLevel;
using CycloneDX.Models;
using FluentAssertions;

namespace CycloneDX.CRA.Validator.Tests.Rules.SbomLevel;

public class SerialNumberRuleTests
{
    private readonly SerialNumberRule _rule = new();

    [Fact]
    public void Evaluate_WithSerialNumber_ReturnsPass()
    {
        var bom = new Bom
        {
            SpecVersion = SpecificationVersion.v1_6,
            SerialNumber = "urn:uuid:3e671687-395b-41f5-a30f-a58921a69b79"
        };
        var context = CreateContext(bom);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().BeEmpty();
    }

    [Fact]
    public void Evaluate_MissingSerialNumber_ReturnsError()
    {
        var bom = new Bom { SpecVersion = SpecificationVersion.v1_6 };
        var context = CreateContext(bom);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.Severity.Should().Be(ValidationSeverity.Error);
    }

    [Fact]
    public void Evaluate_EmptySerialNumber_ReturnsError()
    {
        var bom = new Bom
        {
            SpecVersion = SpecificationVersion.v1_6,
            SerialNumber = "   "
        };
        var context = CreateContext(bom);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.RuleId.Should().Be("TR-S5");
    }

    private static RuleContext CreateContext(Bom bom) =>
        new(bom, new ValidationOptions(), new HashSet<string>());
}
