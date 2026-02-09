using CycloneDX.CRA.Validator.Models;
using CycloneDX.CRA.Validator.Rules;
using CycloneDX.CRA.Validator.Rules.Structural;
using CycloneDX.Models;
using FluentAssertions;

namespace CycloneDX.CRA.Validator.Tests.Rules.Structural;

public class DependencyGraphRuleTests
{
    private readonly DependencyGraphRule _rule = new();

    [Fact]
    public void Evaluate_AllComponentsInGraph_ReturnsPass()
    {
        var bom = new Bom
        {
            SpecVersion = SpecificationVersion.v1_6,
            Components = new List<Component>
            {
                new() { Name = "lib-a", BomRef = "ref-a" },
                new() { Name = "lib-b", BomRef = "ref-b" }
            },
            Dependencies = new List<Dependency>
            {
                new() { Ref = "ref-a" },
                new() { Ref = "ref-b" }
            }
        };
        var depRefs = new HashSet<string> { "ref-a", "ref-b" };
        var context = new RuleContext(bom, new ValidationOptions(), depRefs);

        var result = _rule.Evaluate(context);

        result.Findings.Should().BeEmpty();
    }

    [Fact]
    public void Evaluate_OrphanedComponent_ReturnsWarning()
    {
        var bom = new Bom
        {
            SpecVersion = SpecificationVersion.v1_6,
            Components = new List<Component>
            {
                new() { Name = "lib-a", BomRef = "ref-a" },
                new() { Name = "lib-b", BomRef = "ref-b" }
            }
        };
        var depRefs = new HashSet<string> { "ref-a" }; // ref-b is orphaned
        var context = new RuleContext(bom, new ValidationOptions(), depRefs);

        var result = _rule.Evaluate(context);

        result.IsBlocking.Should().BeFalse();
        result.Findings.Should().ContainSingle()
              .Which.Severity.Should().Be(ValidationSeverity.Warning);
        result.Findings[0].ComponentRef.Should().Be("ref-b");
    }

    [Fact]
    public void Evaluate_NoComponents_ReturnsPass()
    {
        var bom = new Bom { SpecVersion = SpecificationVersion.v1_6 };
        var context = new RuleContext(bom, new ValidationOptions(), new HashSet<string>());

        var result = _rule.Evaluate(context);

        result.Findings.Should().BeEmpty();
    }

    [Fact]
    public void Evaluate_ComponentWithoutBomRef_IsSkipped()
    {
        var bom = new Bom
        {
            SpecVersion = SpecificationVersion.v1_6,
            Components = new List<Component>
            {
                new() { Name = "no-ref" } // No BomRef
            }
        };
        var context = new RuleContext(bom, new ValidationOptions(), new HashSet<string>());

        var result = _rule.Evaluate(context);

        result.Findings.Should().BeEmpty();
    }
}
