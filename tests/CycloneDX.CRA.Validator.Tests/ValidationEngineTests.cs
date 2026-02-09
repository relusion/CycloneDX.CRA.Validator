using CycloneDX.CRA.Validator.Models;
using CycloneDX.Models;
using FluentAssertions;

namespace CycloneDX.CRA.Validator.Tests;

public class ValidationEngineTests
{
    [Fact]
    public void Validate_EmptyBom_ReturnsResultWithExpectedErrors()
    {
        // An empty BOM (no metadata, no serial, etc.) should trigger SBOM-level errors
        var bom = new Bom
        {
            SpecVersion = SpecificationVersion.v1_6,
        };

        var result = CraValidator.Validate(bom);

        result.Should().NotBeNull();
        result.IsValid.Should().BeFalse();
        result.Findings.Should().NotBeEmpty();
        result.Summary.ComponentsChecked.Should().Be(0);
    }

    [Fact]
    public void Validate_DefaultOptions_UsesTrVersion210()
    {
        var bom = new Bom { SpecVersion = SpecificationVersion.v1_6 };

        var result = CraValidator.Validate(bom);

        result.TrVersion.Should().Be("2.1.0");
    }

    [Fact]
    public void Validate_InvalidTrVersion_ThrowsArgumentException()
    {
        var bom = new Bom { SpecVersion = SpecificationVersion.v1_6 };
        var options = new ValidationOptions { TrVersion = "99.0.0" };

        Action act = () => CraValidator.Validate(bom, options);

        act.Should().Throw<ArgumentException>()
           .WithMessage("*Unsupported TR version*");
    }

    [Fact]
    public void ValidateJson_InvalidJson_ReturnsTrT1Error()
    {
        var result = CraValidator.ValidateJson("not valid json!");

        result.IsValid.Should().BeFalse();
        result.Findings.Should().ContainSingle()
              .Which.RuleId.Should().Be("TR-T1");
        result.Metadata.InputFormat.Should().Be("JSON");
    }

    [Fact]
    public void ValidateXml_InvalidXml_ReturnsTrT1Error()
    {
        var result = CraValidator.ValidateXml("<not valid xml");

        result.IsValid.Should().BeFalse();
        result.Findings.Should().ContainSingle()
              .Which.RuleId.Should().Be("TR-T1");
        result.Metadata.InputFormat.Should().Be("XML");
    }

    [Fact]
    public void ValidateJson_ValidMinimalBom_ReturnsResult()
    {
        var json = """
        {
          "bomFormat": "CycloneDX",
          "specVersion": "1.6",
          "version": 1,
          "components": []
        }
        """;

        var result = CraValidator.ValidateJson(json);

        result.Should().NotBeNull();
        result.Metadata.InputFormat.Should().Be("JSON");
    }

    [Fact]
    public void Validate_WithSuppressRules_SkipsSpecifiedRules()
    {
        var bom = new Bom { SpecVersion = SpecificationVersion.v1_6 };
        var options = new ValidationOptions
        {
            SuppressRules = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "TR-S1", "TR-C1" }
        };

        var result = CraValidator.Validate(bom, options);

        // With empty rule registry, suppression has no visible effect yet,
        // but verify it doesn't crash
        result.Should().NotBeNull();
    }

    [Fact]
    public void Validate_InputFormatSetToBom_WhenUsingBomObject()
    {
        var bom = new Bom { SpecVersion = SpecificationVersion.v1_6 };

        var result = CraValidator.Validate(bom);

        result.Metadata.InputFormat.Should().Be("BOM");
    }
}
