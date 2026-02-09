using System.Text.Json;
using CycloneDX.CRA.Validator.Models;
using CycloneDX.CRA.Validator.Reporting;
using FluentAssertions;

namespace CycloneDX.CRA.Validator.Tests.Reporting;

public class JsonReportFormatterTests
{
    [Fact]
    public void Format_ProducesValidJson()
    {
        var result = CraValidator.ValidateJson(LoadFixture("valid-complete.cdx.json"));
        var formatter = new JsonReportFormatter();

        var json = formatter.Format(result);

        var act = () => JsonDocument.Parse(json);
        act.Should().NotThrow();
    }

    [Fact]
    public void Format_ContainsExpectedFields()
    {
        var result = CraValidator.ValidateJson(LoadFixture("valid-complete.cdx.json"));
        var formatter = new JsonReportFormatter();

        var json = formatter.Format(result);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        root.GetProperty("isValid").GetBoolean().Should().BeTrue();
        root.GetProperty("trVersion").GetString().Should().Be("2.1.0");
        root.GetProperty("metadata").GetProperty("inputFormat").GetString().Should().Be("JSON");
        root.GetProperty("summary").GetProperty("totalErrors").GetInt32().Should().Be(0);
        root.GetProperty("findings").GetArrayLength().Should().BeGreaterThanOrEqualTo(0);
    }

    [Fact]
    public void Format_InvalidResult_ContainsFindings()
    {
        var result = CraValidator.ValidateJson(LoadFixture("missing-bsi-props.cdx.json"));
        var formatter = new JsonReportFormatter();

        var json = formatter.Format(result);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        root.GetProperty("isValid").GetBoolean().Should().BeFalse();
        root.GetProperty("findings").GetArrayLength().Should().BeGreaterThan(0);
    }

    [Fact]
    public void Format_FindingsContainSeverityAndRuleId()
    {
        var result = CraValidator.ValidateJson(LoadFixture("missing-bsi-props.cdx.json"));
        var formatter = new JsonReportFormatter();

        var json = formatter.Format(result);
        using var doc = JsonDocument.Parse(json);
        var findings = doc.RootElement.GetProperty("findings");
        var first = findings[0];

        first.TryGetProperty("severity", out _).Should().BeTrue();
        first.TryGetProperty("ruleId", out _).Should().BeTrue();
        first.TryGetProperty("message", out _).Should().BeTrue();
    }

    private static string LoadFixture(string name)
        => File.ReadAllText(Path.Combine("Fixtures", name));
}
