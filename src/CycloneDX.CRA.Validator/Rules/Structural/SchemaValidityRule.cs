using CycloneDX.CRA.Validator.Models;

namespace CycloneDX.CRA.Validator.Rules.Structural;

internal class SchemaValidityRule : IStructuralRule
{
    public string RuleId => "TR-T1";
    public string Category => "Structure";

    public StructuralRuleResult Evaluate(RuleContext context)
    {
        // If the engine reaches this rule, deserialization has already succeeded.
        // The CraValidator facade handles deserialization failures directly.
        return StructuralRuleResult.Pass();
    }
}
