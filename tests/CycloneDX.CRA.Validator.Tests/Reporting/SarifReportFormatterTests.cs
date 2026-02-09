using CycloneDX.CRA.Validator.Reporting;
using FluentAssertions;

namespace CycloneDX.CRA.Validator.Tests.Reporting;

public class SarifReportFormatterTests
{
    [Fact]
    public void Format_ThrowsNotSupportedException()
    {
        var result = CraValidator.ValidateJson(
            File.ReadAllText(Path.Combine("Fixtures", "valid-complete.cdx.json")));
        var formatter = new SarifReportFormatter();

        Action act = () => formatter.Format(result);

        act.Should().Throw<NotSupportedException>();
    }
}
