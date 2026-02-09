using CycloneDX.CRA.Validator.Models;
using CycloneDX.CRA.Validator.Rules;
using CycloneDX.CRA.Validator.Rules.SbomLevel;
using CycloneDX.Models;
using FluentAssertions;

namespace CycloneDX.CRA.Validator.Tests.Rules.SbomLevel;

public class CreatorContactRuleTests
{
    private readonly CreatorContactRule _rule = new();

    [Fact]
    public void Evaluate_WithManufacturerUrl_ReturnsPass()
    {
        var bom = new Bom
        {
            SpecVersion = SpecificationVersion.v1_6,
            Metadata = new Metadata
            {
                Manufacturer = new OrganizationalEntity
                {
                    Name = "Acme",
                    Url = new List<string> { "https://acme.example.com" }
                }
            }
        };
        var context = CreateContext(bom);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().BeEmpty();
    }

    [Fact]
    public void Evaluate_WithAuthorEmail_ReturnsPass()
    {
        var bom = new Bom
        {
            SpecVersion = SpecificationVersion.v1_6,
            Metadata = new Metadata
            {
                Authors = new List<OrganizationalContact>
                {
                    new() { Name = "John", Email = "john@example.com" }
                }
            }
        };
        var context = CreateContext(bom);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().BeEmpty();
    }

    [Fact]
    public void Evaluate_WithSupplierEmail_ReturnsPass()
    {
        var bom = new Bom
        {
            SpecVersion = SpecificationVersion.v1_6,
            Metadata = new Metadata
            {
                Supplier = new OrganizationalEntity
                {
                    Contact = new List<OrganizationalContact>
                    {
                        new() { Email = "supplier@example.com" }
                    }
                }
            }
        };
        var context = CreateContext(bom);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().BeEmpty();
    }

    [Fact]
    public void Evaluate_NoMetadata_ReturnsError()
    {
        var bom = new Bom { SpecVersion = SpecificationVersion.v1_6 };
        var context = CreateContext(bom);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.Severity.Should().Be(ValidationSeverity.Error);
    }

    [Fact]
    public void Evaluate_MetadataWithNoContact_ReturnsError()
    {
        var bom = new Bom
        {
            SpecVersion = SpecificationVersion.v1_6,
            Metadata = new Metadata
            {
                Manufacturer = new OrganizationalEntity { Name = "Acme" }
            }
        };
        var context = CreateContext(bom);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.RuleId.Should().Be("TR-S1");
    }

    [Fact]
    public void Evaluate_AuthorWithPhoneOnly_ReturnsError()
    {
        var bom = new Bom
        {
            SpecVersion = SpecificationVersion.v1_6,
            Metadata = new Metadata
            {
                Authors = new List<OrganizationalContact>
                {
                    new() { Name = "John", Phone = "+1234567890" }
                }
            }
        };
        var context = CreateContext(bom);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.Severity.Should().Be(ValidationSeverity.Error);
    }

    private static RuleContext CreateContext(Bom bom) =>
        new(bom, new ValidationOptions(), new HashSet<string>());
}
