using CycloneDX.CRA.Validator.Models;
using FluentAssertions;

namespace CycloneDX.CRA.Validator.Tests.Integration;

public class FullPipelineTests
{
    private static string LoadFixture(string name)
        => File.ReadAllText(Path.Combine("Fixtures", name));

    [Fact]
    public void ValidComplete_ReturnsValid_ZeroErrors()
    {
        var json = LoadFixture("valid-complete.cdx.json");

        var result = CraValidator.ValidateJson(json);

        result.IsValid.Should().BeTrue();
        result.Summary.TotalErrors.Should().Be(0);
    }

    [Fact]
    public void ValidMinimal_ReturnsValid_ZeroErrors()
    {
        var json = LoadFixture("valid-minimal.cdx.json");

        var result = CraValidator.ValidateJson(json);

        result.IsValid.Should().BeTrue();
        result.Summary.TotalErrors.Should().Be(0);
    }

    [Fact]
    public void MissingBsiProps_ReturnsInvalid_WithBsiErrors()
    {
        var json = LoadFixture("missing-bsi-props.cdx.json");

        var result = CraValidator.ValidateJson(json);

        result.IsValid.Should().BeFalse();
        // Both components (metadata.component + express) missing BSI props
        // Each missing: executable, archive, structured, associatedLicences = 4 errors each
        result.Findings
            .Where(f => f.Category == "BsiProperty" && f.Severity == ValidationSeverity.Error)
            .Should().NotBeEmpty();
    }

    [Fact]
    public void ValidComplete_WithStrictMode_RemainsValid()
    {
        var json = LoadFixture("valid-complete.cdx.json");
        var options = new ValidationOptions { StrictMode = true };

        var result = CraValidator.ValidateJson(json, options);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void MissingBsiProps_WithSuppressRules_CanSuppressBsiErrors()
    {
        var json = LoadFixture("missing-bsi-props.cdx.json");
        var options = new ValidationOptions
        {
            SuppressRules = new HashSet<string> { "TR-P1", "TR-P2", "TR-P3", "TR-P5" }
        };

        var result = CraValidator.ValidateJson(json, options);

        result.Findings
            .Where(f => f.RuleId.StartsWith("TR-P"))
            .Should().BeEmpty();
    }

    [Fact]
    public void ValidComplete_HasAllRuleCategories()
    {
        var json = LoadFixture("valid-complete.cdx.json");

        var result = CraValidator.ValidateJson(json);

        // 23 rules registered: should have no errors across all categories
        result.Summary.TotalErrors.Should().Be(0);
        result.Metadata.InputFormat.Should().Be("JSON");
    }

    [Fact]
    public void InvalidJson_ReturnsTrT1Error()
    {
        var result = CraValidator.ValidateJson("not valid json");

        result.IsValid.Should().BeFalse();
        result.Findings.Should().Contain(f => f.RuleId == "TR-T1");
    }

    [Fact]
    public void ValidComplete_ComponentsChecked_MatchesCount()
    {
        var json = LoadFixture("valid-complete.cdx.json");

        var result = CraValidator.ValidateJson(json);

        // 2 components + 1 metadata.component = 3
        result.Summary.ComponentsChecked.Should().Be(3);
    }

    [Fact]
    public void ValidComplete_WithValidatePrimaryComponentFalse_SkipsPrimaryComponent()
    {
        var json = LoadFixture("valid-complete.cdx.json");
        var options = new ValidationOptions { ValidatePrimaryComponent = false };

        var result = CraValidator.ValidateJson(json, options);

        // Only 2 components (no metadata.component)
        result.Summary.ComponentsChecked.Should().Be(2);
    }
}
