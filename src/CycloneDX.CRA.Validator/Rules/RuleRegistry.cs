using CycloneDX.CRA.Validator.Rules.BsiTaxonomy;
using CycloneDX.CRA.Validator.Rules.ComponentLevel;
using CycloneDX.CRA.Validator.Rules.SbomLevel;
using CycloneDX.CRA.Validator.Rules.Structural;

namespace CycloneDX.CRA.Validator.Rules;

internal static class RuleRegistry
{
    public static RuleSet GetRules(string trVersion) => trVersion switch
    {
        "2.1.0" => CreateV210Rules(),
        _ => throw new ArgumentException($"Unsupported TR version: {trVersion}", nameof(trVersion))
    };

    private static RuleSet CreateV210Rules()
    {
        return new RuleSet(
            structuralRules: new IStructuralRule[]
            {
                new SchemaValidityRule(),       // TR-T1
                new MinSpecVersionRule(),        // TR-T4 (blocking)
                new NoVulnerabilityDataRule(),   // TR-T2
                new DependencyGraphRule(),       // TR-T3
            },
            sbomRules: new ISbomRule[]
            {
                new CreatorContactRule(),        // TR-S1
                new TimestampRule(),             // TR-S2
                new PrimaryComponentRule(),      // TR-S3
                new SpecVersionRule(),           // TR-S4
                new SerialNumberRule(),          // TR-S5
                new BomVersionRule(),            // TR-S6
            },
            componentRules: new IComponentRule[]
            {
                new ComponentNameRule(),         // TR-C1
                new ComponentVersionRule(),      // TR-C2
                new ComponentCreatorRule(),      // TR-C3
                new LicenceRule(),               // TR-C4
                new HashRule(),                  // TR-C5
                new UniqueIdentifierRule(),      // TR-C6
                new ComponentTypeRule(),         // TR-C7
                new DependencyRule(),            // TR-C8
            },
            bsiPropertyRules: new IBsiPropertyRule[]
            {
                new ExecutablePropertyRule(),    // TR-P1
                new ArchivePropertyRule(),       // TR-P2
                new StructuredPropertyRule(),    // TR-P3
                new FilenamePropertyRule(),      // TR-P4
                new AssociatedLicenceRule(),     // TR-P5
            });
    }
}
