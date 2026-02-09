using CycloneDX.CRA.Validator.Models;
using CycloneDX.CRA.Validator.Rules;
using CycloneDX.CRA.Validator.Rules.ComponentLevel;
using CycloneDX.Models;
using FluentAssertions;

namespace CycloneDX.CRA.Validator.Tests.Rules.ComponentLevel;

public class DependencyRuleTests
{
    private readonly DependencyRule _rule = new();

    [Fact]
    public void Evaluate_InDependencyGraph_ReturnsPass()
    {
        var component = new Component { Name = "lib", Version = "1.0", BomRef = "ref-1" };
        var depRefs = new HashSet<string> { "ref-1" };
        var context = CreateContext(component, depRefs);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().BeEmpty();
    }

    [Fact]
    public void Evaluate_Orphaned_ReturnsWarning()
    {
        var component = new Component { Name = "lib", Version = "1.0", BomRef = "ref-1" };
        var depRefs = new HashSet<string>(); // not in graph
        var context = CreateContext(component, depRefs);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.Severity.Should().Be(ValidationSeverity.Warning);
    }

    [Fact]
    public void Evaluate_NoBomRef_ReturnsPass()
    {
        var component = new Component { Name = "lib", Version = "1.0" };
        var context = CreateContext(component, new HashSet<string>());

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().BeEmpty();
    }

    private static ComponentContext CreateContext(Component component, HashSet<string> depRefs)
    {
        var ruleContext = new RuleContext(
            new Bom { SpecVersion = SpecificationVersion.v1_6 },
            new ValidationOptions(),
            depRefs);
        return new ComponentContext(component, ruleContext,
            new Dictionary<string, List<string>>());
    }
}
