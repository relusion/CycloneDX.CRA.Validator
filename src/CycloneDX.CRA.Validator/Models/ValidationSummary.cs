namespace CycloneDX.CRA.Validator.Models;

/// <summary>
/// Aggregated counts of validation findings by severity.
/// </summary>
public class ValidationSummary
{
    public int TotalErrors { get; }
    public int TotalWarnings { get; }
    public int TotalInfo { get; }
    public int ComponentsChecked { get; }

    internal ValidationSummary(int totalErrors, int totalWarnings, int totalInfo, int componentsChecked)
    {
        TotalErrors = totalErrors;
        TotalWarnings = totalWarnings;
        TotalInfo = totalInfo;
        ComponentsChecked = componentsChecked;
    }
}
