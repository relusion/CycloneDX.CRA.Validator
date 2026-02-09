using System.Text;
using CycloneDX.CRA.Validator.Models;

namespace CycloneDX.CRA.Validator.Reporting;

/// <summary>Formats validation results as human-readable text.</summary>
public class TextReportFormatter : IReportFormatter
{
    public bool IncludeInfoFindings { get; init; }

    public string Format(ValidationResult result)
    {
        var sb = new StringBuilder();

        sb.AppendLine("╔══════════════════════════════════════════════════════════════╗");
        sb.AppendLine("║        CycloneDX CRA Validator — BSI TR-03183-2            ║");
        sb.AppendLine("╚══════════════════════════════════════════════════════════════╝");
        sb.AppendLine();

        // Summary
        sb.AppendLine($"Result:              {(result.IsValid ? "PASS" : "FAIL")}");
        sb.AppendLine($"TR Version:          {result.TrVersion}");
        sb.AppendLine($"Input Format:        {result.Metadata.InputFormat}");
        sb.AppendLine($"Validated At:        {result.Metadata.ValidatedAt:O}");
        sb.AppendLine($"Components Checked:  {result.Summary.ComponentsChecked}");
        sb.AppendLine($"Errors:              {result.Summary.TotalErrors}");
        sb.AppendLine($"Warnings:            {result.Summary.TotalWarnings}");
        sb.AppendLine($"Info:                {result.Summary.TotalInfo}");
        sb.AppendLine();

        // Errors
        var errors = result.Findings.Where(f => f.Severity == ValidationSeverity.Error).ToList();
        if (errors.Count > 0)
        {
            sb.AppendLine("── Errors ──────────────────────────────────────────────────────");
            foreach (var finding in errors)
            {
                FormatFinding(sb, finding);
            }
            sb.AppendLine();
        }

        // Warnings
        var warnings = result.Findings.Where(f => f.Severity == ValidationSeverity.Warning).ToList();
        if (warnings.Count > 0)
        {
            sb.AppendLine("── Warnings ────────────────────────────────────────────────────");
            foreach (var finding in warnings)
            {
                FormatFinding(sb, finding);
            }
            sb.AppendLine();
        }

        // Info (optional)
        if (IncludeInfoFindings)
        {
            var info = result.Findings.Where(f => f.Severity == ValidationSeverity.Info).ToList();
            if (info.Count > 0)
            {
                sb.AppendLine("── Info ────────────────────────────────────────────────────────");
                foreach (var finding in info)
                {
                    FormatFinding(sb, finding);
                }
                sb.AppendLine();
            }
        }

        return sb.ToString();
    }

    private static void FormatFinding(StringBuilder sb, ValidationFinding finding)
    {
        sb.AppendLine($"  [{finding.RuleId}] {finding.Message}");
        if (finding.ComponentName != null)
            sb.AppendLine($"           Component: {finding.ComponentName}");
        if (finding.TrSection != null)
            sb.AppendLine($"           Section:   {finding.TrSection}");
        if (finding.Remediation != null)
            sb.AppendLine($"           Fix:       {finding.Remediation}");
    }
}
