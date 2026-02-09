using CycloneDX.CRA.Validator.Helpers;
using CycloneDX.CRA.Validator.Models;
using CycloneDX.CRA.Validator.Rules;
using CycloneDX.CRA.Validator.Rules.BsiTaxonomy;
using CycloneDX.Models;
using FluentAssertions;

namespace CycloneDX.CRA.Validator.Tests.Rules.BsiTaxonomy;

public class FilenamePropertyRuleTests
{
    private readonly FilenamePropertyRule _rule = new();

    [Fact]
    public void Evaluate_ValidFilename_ReturnsPass()
    {
        var context = CreateContext(BsiPropertyHelper.Filename, "library.dll");

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().BeEmpty();
    }

    [Fact]
    public void Evaluate_Absent_ReturnsPass()
    {
        var context = CreateContext();

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().BeEmpty();
    }

    [Fact]
    public void Evaluate_Duplicate_ReturnsWarning()
    {
        var bsiProps = new Dictionary<string, List<string>>
        {
            [BsiPropertyHelper.Filename] = new() { "lib.dll", "lib.so" }
        };
        var context = CreateContext(bsiProps);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().Contain(f => f.Severity == ValidationSeverity.Warning);
    }

    [Theory]
    [InlineData("/usr/lib/lib.so")]
    [InlineData("path\\to\\lib.dll")]
    public void Evaluate_WithPathSeparator_ReturnsWarning(string filename)
    {
        var context = CreateContext(BsiPropertyHelper.Filename, filename);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.Severity.Should().Be(ValidationSeverity.Warning);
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
