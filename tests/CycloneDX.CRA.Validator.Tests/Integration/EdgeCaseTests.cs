using CycloneDX.CRA.Validator.Helpers;
using CycloneDX.CRA.Validator.Models;
using CycloneDX.Models;
using FluentAssertions;
using Bom = CycloneDX.Models.Bom;
using Component = CycloneDX.Models.Component;

namespace CycloneDX.CRA.Validator.Tests.Integration;

public class EdgeCaseTests
{
    [Fact]
    public void Validate_NullComponents_ProducesNoComponentErrors()
    {
        var bom = new Bom
        {
            SpecVersion = SpecificationVersion.v1_6,
            Components = null
        };

        var result = CraValidator.Validate(bom);

        result.Summary.ComponentsChecked.Should().Be(0);
    }

    [Fact]
    public void Validate_EmptyComponents_ProducesNoComponentErrors()
    {
        var bom = new Bom
        {
            SpecVersion = SpecificationVersion.v1_6,
            Components = new List<Component>()
        };

        var result = CraValidator.Validate(bom);

        result.Summary.ComponentsChecked.Should().Be(0);
    }

    [Fact]
    public void Validate_LongComponentName_DoesNotCrash()
    {
        var longName = new string('A', 10_000);
        var bom = new Bom
        {
            SpecVersion = SpecificationVersion.v1_6,
            Components = new List<Component>
            {
                new() { Name = longName, Version = "1.0", Type = Component.Classification.Library }
            }
        };

        var result = CraValidator.Validate(bom);

        result.Should().NotBeNull();
    }

    [Fact]
    public void Validate_ComponentWithAllOptionalFieldsMissing_ProducesWarnings()
    {
        var bom = new Bom
        {
            SpecVersion = SpecificationVersion.v1_6,
            Components = new List<Component>
            {
                new() { Name = "lib", Version = "1.0", Type = Component.Classification.Library }
            }
        };

        var result = CraValidator.Validate(bom);

        // Should have findings for missing optional fields
        result.Findings.Should().NotBeEmpty();
    }

    [Fact]
    public void SpdxExpression_PlusModifier_Works()
    {
        var valid = SpdxLicenseValidator.IsValidExpression("Apache-2.0+", out var unknowns);

        valid.Should().BeTrue();
        unknowns.Should().BeEmpty();
    }

    [Fact]
    public void SpdxExpression_NestedParentheses_Works()
    {
        var valid = SpdxLicenseValidator.IsValidExpression(
            "(MIT OR Apache-2.0) AND (BSD-2-Clause OR BSD-3-Clause)", out var unknowns);

        valid.Should().BeTrue();
        unknowns.Should().BeEmpty();
    }

    [Fact]
    public void SpdxExpression_WithException_Works()
    {
        var valid = SpdxLicenseValidator.IsValidExpression(
            "GPL-2.0-only WITH Classpath-exception-2.0", out var unknowns);

        valid.Should().BeTrue();
        unknowns.Should().BeEmpty();
    }

    [Fact]
    public void Validate_BsiPropertyWrongCase_ReturnsError()
    {
        var bom = new Bom
        {
            SpecVersion = SpecificationVersion.v1_6,
            Components = new List<Component>
            {
                new()
                {
                    Name = "lib", Version = "1.0",
                    Type = Component.Classification.Library,
                    Properties = new List<Property>
                    {
                        new() { Name = "bsi:component:executable", Value = "Executable" },
                        new() { Name = "bsi:component:archive", Value = "Archive" },
                        new() { Name = "bsi:component:structured", Value = "Structured" },
                        new() { Name = "bsi:component:associatedLicences", Value = "MIT" }
                    }
                }
            }
        };

        var result = CraValidator.Validate(bom);

        // Wrong case values for executable/archive/structured should cause errors
        result.Findings
            .Where(f => f.RuleId is "TR-P1" or "TR-P2" or "TR-P3"
                        && f.Severity == ValidationSeverity.Error)
            .Should().HaveCount(3);
    }
}
