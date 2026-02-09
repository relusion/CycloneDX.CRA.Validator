using CycloneDX.CRA.Validator.Models;

namespace CycloneDX.CRA.Validator.Rules;

/// <summary>Base interface for all validation rules.</summary>
public interface IValidationRule
{
    /// <summary>The rule identifier (e.g., "TR-S1", "TR-C4").</summary>
    string RuleId { get; }
    /// <summary>The rule category (e.g., "Structure", "SbomMetadata", "Component", "BsiProperty").</summary>
    string Category { get; }
}

/// <summary>Structural validation rule executed in the blocking gate phase.</summary>
public interface IStructuralRule : IValidationRule
{
    /// <summary>Evaluates the structural rule against the BOM context.</summary>
    StructuralRuleResult Evaluate(RuleContext context);
}

/// <summary>SBOM-level validation rule executed once per BOM.</summary>
public interface ISbomRule : IValidationRule
{
    /// <summary>Evaluates the SBOM-level rule against the BOM context.</summary>
    IEnumerable<ValidationFinding> Evaluate(RuleContext context);
}

/// <summary>Component-level validation rule executed per component.</summary>
public interface IComponentRule : IValidationRule
{
    /// <summary>Evaluates the component-level rule against a component context.</summary>
    IEnumerable<ValidationFinding> Evaluate(ComponentContext context);
}

/// <summary>BSI taxonomy property rule executed per component.</summary>
public interface IBsiPropertyRule : IValidationRule
{
    /// <summary>Evaluates the BSI property rule against a component context.</summary>
    IEnumerable<ValidationFinding> Evaluate(ComponentContext context);
}
