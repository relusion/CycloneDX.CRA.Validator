using CycloneDX.CRA.Validator.Helpers;
using CycloneDX.CRA.Validator.Models;
using CycloneDX.CRA.Validator.Rules;
using CycloneDX.CRA.Validator.Rules.BsiTaxonomy;
using CycloneDX.Models;
using FluentAssertions;

namespace CycloneDX.CRA.Validator.Tests.Rules.BsiTaxonomy;

public class AssociatedLicenceRuleTests
{
    private readonly AssociatedLicenceRule _rule = new();

    [Theory]
    [InlineData("MIT")]
    [InlineData("Apache-2.0")]
    [InlineData("MIT OR Apache-2.0")]
    public void Evaluate_ValidSpdx_ReturnsPass(string value)
    {
        var context = CreateContext(BsiPropertyHelper.AssociatedLicences, value);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().BeEmpty();
    }

    [Fact]
    public void Evaluate_Missing_ReturnsError()
    {
        var context = CreateContext();

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.Severity.Should().Be(ValidationSeverity.Error);
    }

    [Fact]
    public void Evaluate_InvalidSpdx_ReturnsError()
    {
        var context = CreateContext(BsiPropertyHelper.AssociatedLicences, "NotALicense");

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.Severity.Should().Be(ValidationSeverity.Error);
    }

    [Fact]
    public void Evaluate_Duplicate_ReturnsError()
    {
        var bsiProps = new Dictionary<string, List<string>>
        {
            [BsiPropertyHelper.AssociatedLicences] = new() { "MIT", "Apache-2.0" }
        };
        var context = CreateContext(bsiProps);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.Severity.Should().Be(ValidationSeverity.Error);
    }

    [Fact]
    public void Evaluate_LicenseRefCustom_ReturnsPass()
    {
        var context = CreateContext(BsiPropertyHelper.AssociatedLicences, "LicenseRef-proprietary");

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().BeEmpty();
    }

    private static ComponentContext CreateContext(string? propName = null, string? propValue = null)
    {
        var bsiProps = new Dictionary<string, List<string>>();
        if (propName != null)
            bsiProps[propName] = new List<string> { propValue! };
        return CreateContext(bsiProps);
    }

    private static ComponentContext CreateContext(Dictionary<string, List<string>> bsiProps)
    {
        var ruleContext = new RuleContext(
            new Bom { SpecVersion = SpecificationVersion.v1_6 },
            new ValidationOptions(),
            new HashSet<string>());
        var component = new Component { Name = "lib", Version = "1.0" };
        return new ComponentContext(component, ruleContext, bsiProps);
    }
}
