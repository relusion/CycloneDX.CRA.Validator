using CycloneDX.CRA.Validator.Reporting;

namespace CycloneDX.CRA.Validator.Models;

/// <summary>
/// Immutable result of validating a CycloneDX SBOM against BSI TR-03183-2.
/// </summary>
public class ValidationResult
{
    /// <summary>True if validation passed with zero errors.</summary>
    public bool IsValid { get; }
    /// <summary>The BSI TR-03183-2 version used for validation.</summary>
    public string TrVersion { get; }
    /// <summary>Aggregated counts of findings by severity.</summary>
    public ValidationSummary Summary { get; }
    /// <summary>All validation findings.</summary>
    public IReadOnlyList<ValidationFinding> Findings { get; }
    /// <summary>Metadata about the validation run.</summary>
    public ValidationMetadata Metadata { get; }

    /// <summary>Convenience accessor for error-level findings.</summary>
    public IEnumerable<ValidationFinding> Errors =>
        Findings.Where(f => f.Severity == ValidationSeverity.Error);

    /// <summary>Convenience accessor for warning-level findings.</summary>
    public IEnumerable<ValidationFinding> Warnings =>
        Findings.Where(f => f.Severity == ValidationSeverity.Warning);

    /// <summary>Formats the result as JSON.</summary>
    public string ToJson() => new JsonReportFormatter().Format(this);
    /// <summary>Formats the result as human-readable text.</summary>
    public string ToText(bool includeInfo = false) =>
        new TextReportFormatter { IncludeInfoFindings = includeInfo }.Format(this);
    /// <summary>Formats the result as SARIF (not yet supported).</summary>
    public string ToSarif() => new SarifReportFormatter().Format(this);

    internal ValidationResult(
        IReadOnlyList<ValidationFinding> findings,
        string trVersion,
        ValidationMetadata metadata,
        int componentsChecked,
        bool strictMode)
    {
        TrVersion = trVersion;
        Metadata = metadata;

        if (strictMode)
        {
            var promoted = findings.Select(f =>
                f.Severity == ValidationSeverity.Warning
                    ? f with { Severity = ValidationSeverity.Error }
                    : f).ToList();

            Findings = promoted;
            IsValid = !promoted.Any(f => f.Severity == ValidationSeverity.Error);
            Summary = new ValidationSummary(
                promoted.Count(f => f.Severity == ValidationSeverity.Error),
                promoted.Count(f => f.Severity == ValidationSeverity.Warning),
                promoted.Count(f => f.Severity == ValidationSeverity.Info),
                componentsChecked);
        }
        else
        {
            Findings = findings;
            IsValid = !findings.Any(f => f.Severity == ValidationSeverity.Error);
            Summary = new ValidationSummary(
                findings.Count(f => f.Severity == ValidationSeverity.Error),
                findings.Count(f => f.Severity == ValidationSeverity.Warning),
                findings.Count(f => f.Severity == ValidationSeverity.Info),
                componentsChecked);
        }
    }
}
