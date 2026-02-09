using CycloneDX.CRA.Validator.Models;
using FluentAssertions;

namespace CycloneDX.CRA.Validator.Tests.Integration;

public class XmlFormatTests
{
    private static string LoadFixture(string name)
        => File.ReadAllText(Path.Combine("Fixtures", name));

    [Fact]
    public void ValidateXml_ValidComplete_ReturnsValid()
    {
        var xml = LoadFixture("valid-complete.cdx.xml");

        var result = CraValidator.ValidateXml(xml);

        result.IsValid.Should().BeTrue();
        result.Summary.TotalErrors.Should().Be(0);
        result.Metadata.InputFormat.Should().Be("XML");
    }

    [Fact]
    public void ValidateFile_XmlAutoDetect_ReturnsValid()
    {
        var path = Path.Combine("Fixtures", "valid-complete.cdx.xml");

        var result = CraValidator.ValidateFile(path);

        result.IsValid.Should().BeTrue();
        result.Metadata.InputFormat.Should().Be("XML");
    }

    [Fact]
    public void ValidateXml_InvalidXml_ReturnsTrT1Error()
    {
        var result = CraValidator.ValidateXml("<not valid xml");

        result.IsValid.Should().BeFalse();
        result.Findings.Should().Contain(f => f.RuleId == "TR-T1");
    }

    [Fact]
    public void ValidateXml_MatchesJsonResult()
    {
        var jsonResult = CraValidator.ValidateJson(LoadFixture("valid-complete.cdx.json"));
        var xmlResult = CraValidator.ValidateXml(LoadFixture("valid-complete.cdx.xml"));

        // Both should be valid with same error count (may differ in info/warnings slightly due to format)
        jsonResult.IsValid.Should().Be(xmlResult.IsValid);
        jsonResult.Summary.TotalErrors.Should().Be(xmlResult.Summary.TotalErrors);
    }
}
