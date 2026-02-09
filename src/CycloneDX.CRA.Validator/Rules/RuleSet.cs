namespace CycloneDX.CRA.Validator.Rules;

internal class RuleSet
{
    public IReadOnlyList<IStructuralRule> StructuralRules { get; }
    public IReadOnlyList<ISbomRule> SbomRules { get; }
    public IReadOnlyList<IComponentRule> ComponentRules { get; }
    public IReadOnlyList<IBsiPropertyRule> BsiPropertyRules { get; }

    public RuleSet(
        IReadOnlyList<IStructuralRule> structuralRules,
        IReadOnlyList<ISbomRule> sbomRules,
        IReadOnlyList<IComponentRule> componentRules,
        IReadOnlyList<IBsiPropertyRule> bsiPropertyRules)
    {
        StructuralRules = structuralRules;
        SbomRules = sbomRules;
        ComponentRules = componentRules;
        BsiPropertyRules = bsiPropertyRules;
    }
}
