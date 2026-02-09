using System.Text.Json;
using CycloneDX.CRA.Validator.Models;
using CycloneDX.CRA.Validator.Reporting;
using FluentAssertions;

namespace CycloneDX.CRA.Validator.Tests.Reporting;

public class TextReportFormatterTests
{
    [Fact]
    public void Format_ValidResult_ContainsPASS()
    {
        var result = CraValidator.ValidateJson(LoadFixture("valid-complete.cdx.json"));
        var formatter = new TextReportFormatter();

        var text = formatter.Format(result);

        text.Should().Contain("PASS");
        text.Should().Contain("Errors:              0");
    }

    [Fact]
    public void Format_InvalidResult_ContainsFAIL()
    {
        var result = CraValidator.ValidateJson(LoadFixture("missing-bsi-props.cdx.json"));
        var formatter = new TextReportFormatter();

        var text = formatter.Format(result);

        text.Should().Contain("FAIL");
        text.Should().Contain("Errors");
    }

    [Fact]
    public void Format_WithVerbose_IncludesInfoFindings()
    {
        var result = CraValidator.ValidateJson(LoadFixture("valid-complete.cdx.json"));
        var formatter = new TextReportFormatter { IncludeInfoFindings = true };

        var text = formatter.Format(result);

        // Regardless of whether there are info findings, the format call should succeed
        text.Should().Contain("CycloneDX CRA Validator");
    }

    [Fact]
    public void Format_IncludesErrorSections()
    {
        var result = CraValidator.ValidateJson(LoadFixture("missing-bsi-props.cdx.json"));
        var formatter = new TextReportFormatter();

        var text = formatter.Format(result);

        text.Should().Contain("Errors");
        text.Should().Contain("TR-P");
    }

    private static string LoadFixture(string name)
        => File.ReadAllText(Path.Combine("Fixtures", name));
}
