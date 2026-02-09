using CycloneDX.CRA.Validator.Models;
using FluentAssertions;

namespace CycloneDX.CRA.Validator.Tests.Models;

public class ValidationResultTests
{
    private static ValidationMetadata TestMetadata => new("1.0.0", DateTimeOffset.UtcNow, "JSON");

    [Fact]
    public void IsValid_NoFindings_ReturnsTrue()
    {
        var result = new ValidationResult(
            Array.Empty<ValidationFinding>(), "2.1.0", TestMetadata, componentsChecked: 0, strictMode: false);

        result.IsValid.Should().BeTrue();
        result.Summary.TotalErrors.Should().Be(0);
    }

    [Fact]
    public void IsValid_WithErrorFinding_ReturnsFalse()
    {
        var findings = new[]
        {
            new ValidationFinding(ValidationSeverity.Error, "TR-S1", "SbomMetadata", "Missing creator")
        };

        var result = new ValidationResult(findings, "2.1.0", TestMetadata, componentsChecked: 1, strictMode: false);

        result.IsValid.Should().BeFalse();
        result.Summary.TotalErrors.Should().Be(1);
    }

    [Fact]
    public void IsValid_WithWarningOnly_ReturnsTrue()
    {
        var findings = new[]
        {
            new ValidationFinding(ValidationSeverity.Warning, "TR-S6", "SbomMetadata", "Missing BOM version")
        };

        var result = new ValidationResult(findings, "2.1.0", TestMetadata, componentsChecked: 0, strictMode: false);

        result.IsValid.Should().BeTrue();
        result.Summary.TotalWarnings.Should().Be(1);
        result.Summary.TotalErrors.Should().Be(0);
    }

    [Fact]
    public void StrictMode_PromotesWarningsToErrors()
    {
        var findings = new[]
        {
            new ValidationFinding(ValidationSeverity.Warning, "TR-S6", "SbomMetadata", "Missing BOM version")
        };

        var result = new ValidationResult(findings, "2.1.0", TestMetadata, componentsChecked: 0, strictMode: true);

        result.IsValid.Should().BeFalse();
        result.Summary.TotalErrors.Should().Be(1);
        result.Summary.TotalWarnings.Should().Be(0);
        result.Findings.Should().AllSatisfy(f => f.Severity.Should().Be(ValidationSeverity.Error));
    }

    [Fact]
    public void StrictMode_DoesNotAffectInfoFindings()
    {
        var findings = new[]
        {
            new ValidationFinding(ValidationSeverity.Info, "TR-T4", "Structure", "Newer spec detected")
        };

        var result = new ValidationResult(findings, "2.1.0", TestMetadata, componentsChecked: 0, strictMode: true);

        result.IsValid.Should().BeTrue();
        result.Summary.TotalInfo.Should().Be(1);
    }

    [Fact]
    public void Errors_FiltersByErrorSeverity()
    {
        var findings = new[]
        {
            new ValidationFinding(ValidationSeverity.Error, "TR-S1", "SbomMetadata", "Error 1"),
            new ValidationFinding(ValidationSeverity.Warning, "TR-S6", "SbomMetadata", "Warning 1"),
            new ValidationFinding(ValidationSeverity.Info, "TR-T4", "Structure", "Info 1"),
        };

        var result = new ValidationResult(findings, "2.1.0", TestMetadata, componentsChecked: 0, strictMode: false);

        result.Errors.Should().HaveCount(1);
        result.Warnings.Should().HaveCount(1);
    }

    [Fact]
    public void Summary_CountsComponentsChecked()
    {
        var result = new ValidationResult(
            Array.Empty<ValidationFinding>(), "2.1.0", TestMetadata, componentsChecked: 42, strictMode: false);

        result.Summary.ComponentsChecked.Should().Be(42);
    }

    [Fact]
    public void Metadata_IsPreserved()
    {
        var metadata = new ValidationMetadata("1.2.3", DateTimeOffset.UtcNow, "XML");
        var result = new ValidationResult(
            Array.Empty<ValidationFinding>(), "2.1.0", metadata, componentsChecked: 0, strictMode: false);

        result.Metadata.ValidatorVersion.Should().Be("1.2.3");
        result.Metadata.InputFormat.Should().Be("XML");
        result.TrVersion.Should().Be("2.1.0");
    }
}
