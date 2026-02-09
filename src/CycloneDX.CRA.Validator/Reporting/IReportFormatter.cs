using CycloneDX.CRA.Validator.Models;

namespace CycloneDX.CRA.Validator.Reporting;

/// <summary>
/// Formats a validation result into a string representation.
/// </summary>
public interface IReportFormatter
{
    /// <summary>Formats the validation result.</summary>
    string Format(ValidationResult result);
}
