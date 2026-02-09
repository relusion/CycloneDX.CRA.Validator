using System.Text.Json;
using System.Text.Json.Serialization;
using CycloneDX.CRA.Validator.Models;

namespace CycloneDX.CRA.Validator.Reporting;

/// <summary>Formats validation results as JSON.</summary>
public class JsonReportFormatter : IReportFormatter
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public string Format(ValidationResult result)
    {
        var report = new JsonReport
        {
            IsValid = result.IsValid,
            TrVersion = result.TrVersion,
            Metadata = new JsonReportMetadata
            {
                ValidatorVersion = result.Metadata.ValidatorVersion,
                ValidatedAt = result.Metadata.ValidatedAt,
                InputFormat = result.Metadata.InputFormat
            },
            Summary = new JsonReportSummary
            {
                TotalErrors = result.Summary.TotalErrors,
                TotalWarnings = result.Summary.TotalWarnings,
                TotalInfo = result.Summary.TotalInfo,
                ComponentsChecked = result.Summary.ComponentsChecked
            },
            Findings = result.Findings.Select(f => new JsonReportFinding
            {
                Severity = f.Severity,
                RuleId = f.RuleId,
                Category = f.Category,
                Message = f.Message,
                ComponentRef = f.ComponentRef,
                ComponentName = f.ComponentName,
                TrSection = f.TrSection,
                Remediation = f.Remediation
            }).ToList()
        };

        return JsonSerializer.Serialize(report, Options);
    }

    private sealed class JsonReport
    {
        public bool IsValid { get; init; }
        public string TrVersion { get; init; } = default!;
        public JsonReportMetadata Metadata { get; init; } = default!;
        public JsonReportSummary Summary { get; init; } = default!;
        public List<JsonReportFinding> Findings { get; init; } = default!;
    }

    private sealed class JsonReportMetadata
    {
        public string ValidatorVersion { get; init; } = default!;
        public DateTimeOffset ValidatedAt { get; init; }
        public string InputFormat { get; init; } = default!;
    }

    private sealed class JsonReportSummary
    {
        public int TotalErrors { get; init; }
        public int TotalWarnings { get; init; }
        public int TotalInfo { get; init; }
        public int ComponentsChecked { get; init; }
    }

    private sealed class JsonReportFinding
    {
        public ValidationSeverity Severity { get; init; }
        public string RuleId { get; init; } = default!;
        public string Category { get; init; } = default!;
        public string Message { get; init; } = default!;
        public string? ComponentRef { get; init; }
        public string? ComponentName { get; init; }
        public string? TrSection { get; init; }
        public string? Remediation { get; init; }
    }
}
