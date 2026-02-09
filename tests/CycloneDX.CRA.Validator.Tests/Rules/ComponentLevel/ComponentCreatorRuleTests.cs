using CycloneDX.CRA.Validator.Models;
using CycloneDX.CRA.Validator.Rules;
using CycloneDX.CRA.Validator.Rules.ComponentLevel;
using CycloneDX.Models;
using FluentAssertions;

namespace CycloneDX.CRA.Validator.Tests.Rules.ComponentLevel;

public class ComponentCreatorRuleTests
{
    private readonly ComponentCreatorRule _rule = new();

    [Fact]
    public void Evaluate_SupplierWithUrl_ReturnsPass()
    {
        var component = new Component
        {
            Name = "lib", Version = "1.0",
            Supplier = new OrganizationalEntity
            {
                Name = "Acme",
                Url = new List<string> { "https://acme.com" }
            }
        };
        var context = CreateContext(component);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().BeEmpty();
    }

    [Fact]
    public void Evaluate_SupplierWithContactEmail_ReturnsPass()
    {
        var component = new Component
        {
            Name = "lib", Version = "1.0",
            Supplier = new OrganizationalEntity
            {
                Name = "Acme",
                Contact = new List<OrganizationalContact>
                {
                    new() { Email = "dev@acme.com" }
                }
            }
        };
        var context = CreateContext(component);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().BeEmpty();
    }

    [Fact]
    public void Evaluate_AuthorWithEmail_ReturnsPass()
    {
        var component = new Component
        {
            Name = "lib", Version = "1.0",
            Authors = new List<OrganizationalContact>
            {
                new() { Name = "Dev", Email = "dev@example.com" }
            }
        };
        var context = CreateContext(component);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().BeEmpty();
    }

    [Fact]
    public void Evaluate_NoCreator_ReturnsError()
    {
        var component = new Component { Name = "lib", Version = "1.0" };
        var context = CreateContext(component);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.Severity.Should().Be(ValidationSeverity.Error);
    }

    [Fact]
    public void Evaluate_SupplierWithoutContact_ReturnsError()
    {
        var component = new Component
        {
            Name = "lib", Version = "1.0",
            Supplier = new OrganizationalEntity { Name = "Acme" }
        };
        var context = CreateContext(component);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.Severity.Should().Be(ValidationSeverity.Error);
    }

    [Fact]
    public void Evaluate_AuthorWithoutEmail_ReturnsError()
    {
        var component = new Component
        {
            Name = "lib", Version = "1.0",
            Authors = new List<OrganizationalContact>
            {
                new() { Name = "Dev" }
            }
        };
        var context = CreateContext(component);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.Severity.Should().Be(ValidationSeverity.Error);
    }

    private static ComponentContext CreateContext(Component component)
    {
        var ruleContext = new RuleContext(
            new Bom { SpecVersion = SpecificationVersion.v1_6 },
            new ValidationOptions(),
            new HashSet<string>());
        return new ComponentContext(component, ruleContext,
            new Dictionary<string, List<string>>());
    }
}
