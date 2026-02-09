using CycloneDX.CRA.Validator.Models;
using CycloneDX.CRA.Validator.Rules;
using CycloneDX.CRA.Validator.Rules.SbomLevel;
using CycloneDX.Models;
using FluentAssertions;

namespace CycloneDX.CRA.Validator.Tests.Rules.SbomLevel;

public class PrimaryComponentRuleTests
{
    private readonly PrimaryComponentRule _rule = new();

    [Fact]
    public void Evaluate_WithPrimaryComponent_ReturnsPass()
    {
        var bom = new Bom
        {
            SpecVersion = SpecificationVersion.v1_6,
            Metadata = new Metadata
            {
                Component = new Component { Name = "MyApp", Version = "1.0.0" }
            }
        };
        var context = CreateContext(bom);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().BeEmpty();
    }

    [Fact]
    public void Evaluate_NoPrimaryComponent_ReturnsError()
    {
        var bom = new Bom
        {
            SpecVersion = SpecificationVersion.v1_6,
            Metadata = new Metadata()
        };
        var context = CreateContext(bom);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.Severity.Should().Be(ValidationSeverity.Error);
    }

    [Fact]
    public void Evaluate_NoMetadata_ReturnsError()
    {
        var bom = new Bom { SpecVersion = SpecificationVersion.v1_6 };
        var context = CreateContext(bom);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.RuleId.Should().Be("TR-S3");
    }

    private static RuleContext CreateContext(Bom bom) =>
        new(bom, new ValidationOptions(), new HashSet<string>());
}
