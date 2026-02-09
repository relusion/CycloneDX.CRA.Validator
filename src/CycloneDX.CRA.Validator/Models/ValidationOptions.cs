namespace CycloneDX.CRA.Validator.Models;

/// <summary>
/// Options controlling validation behavior.
/// </summary>
public class ValidationOptions
{
    /// <summary>BSI TR-03183-2 version to validate against. Default: "2.1.0".</summary>
    public string TrVersion { get; set; } = "2.1.0";
    /// <summary>When true, warnings are promoted to errors.</summary>
    public bool StrictMode { get; set; }
    /// <summary>Set of rule IDs to skip during validation.</summary>
    public HashSet<string> SuppressRules { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    /// <summary>When true, metadata.component is validated as a component. Default: true.</summary>
    public bool ValidatePrimaryComponent { get; set; } = true;
}
