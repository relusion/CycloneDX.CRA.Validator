using CycloneDX.CRA.Validator.Models;

namespace CycloneDX.CRA.Validator.Rules;

/// <summary>
/// Result of a structural rule evaluation, which may block further validation.
/// </summary>
public readonly struct StructuralRuleResult
{
    public IReadOnlyList<ValidationFinding> Findings { get; }
    public bool IsBlocking { get; }

    public StructuralRuleResult(IReadOnlyList<ValidationFinding> findings, bool isBlocking)
    {
        Findings = findings;
        IsBlocking = isBlocking;
    }

    public static StructuralRuleResult Pass() =>
        new(Array.Empty<ValidationFinding>(), false);

    public static StructuralRuleResult NonBlocking(params ValidationFinding[] findings) =>
        new(findings, false);

    public static StructuralRuleResult Blocking(params ValidationFinding[] findings) =>
        new(findings, true);
}
