using CycloneDX.CRA.Validator.Models;

namespace CycloneDX.CRA.Validator.Reporting;

/// <summary>SARIF report formatter stub (not yet implemented).</summary>
public class SarifReportFormatter : IReportFormatter
{
    public string Format(ValidationResult result)
        => throw new NotSupportedException("SARIF output is planned for a future release.");
}
