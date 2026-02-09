namespace CycloneDX.CRA.Validator.Models;

/// <summary>
/// Represents a single validation finding (error, warning, or info).
/// </summary>
public record ValidationFinding(
    ValidationSeverity Severity,
    string RuleId,
    string Category,
    string Message,
    string? ComponentRef = null,
    string? ComponentName = null,
    string? TrSection = null,
    string? Remediation = null);
