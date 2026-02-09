using CycloneDX.CRA.Validator.Helpers;
using CycloneDX.CRA.Validator.Models;
using CycloneDX.CRA.Validator.Rules;
using Bom = CycloneDX.Models.Bom;
using Component = CycloneDX.Models.Component;

namespace CycloneDX.CRA.Validator;

internal class ValidationEngine
{
    public ValidationResult Execute(Bom bom, ValidationOptions options, string inputFormat)
    {
        var ruleSet = RuleRegistry.GetRules(options.TrVersion);
        var suppressedRules = options.SuppressRules;

        // Pre-compute dependency reference set for O(1) lookup
        var dependencyRefs = BuildDependencyRefs(bom);
        var ruleContext = new RuleContext(bom, options, dependencyRefs);

        var findings = new List<ValidationFinding>();
        bool blocked = false;

        // Phase 1: Structural Gate
        foreach (var rule in ruleSet.StructuralRules)
        {
            if (suppressedRules.Contains(rule.RuleId))
                continue;

            var result = rule.Evaluate(ruleContext);
            findings.AddRange(result.Findings);

            if (result.IsBlocking)
                blocked = true;
        }

        if (blocked)
        {
            return BuildResult(findings, options, inputFormat, componentsChecked: 0);
        }

        // Phase 2a: SBOM-level rules
        foreach (var rule in ruleSet.SbomRules)
        {
            if (suppressedRules.Contains(rule.RuleId))
                continue;

            findings.AddRange(rule.Evaluate(ruleContext));
        }

        // Phase 2b: Component-level + BSI taxonomy rules
        var components = CollectComponents(bom, options.ValidatePrimaryComponent);
        int componentsChecked = 0;

        foreach (var component in components)
        {
            var bsiProperties = BsiPropertyHelper.ExtractBsiProperties(component);
            var componentContext = new ComponentContext(component, ruleContext, bsiProperties);
            componentsChecked++;

            foreach (var rule in ruleSet.ComponentRules)
            {
                if (suppressedRules.Contains(rule.RuleId))
                    continue;

                findings.AddRange(rule.Evaluate(componentContext));
            }

            foreach (var rule in ruleSet.BsiPropertyRules)
            {
                if (suppressedRules.Contains(rule.RuleId))
                    continue;

                findings.AddRange(rule.Evaluate(componentContext));
            }
        }

        return BuildResult(findings, options, inputFormat, componentsChecked);
    }

    private static HashSet<string> BuildDependencyRefs(Bom bom)
    {
        var refs = new HashSet<string>(StringComparer.Ordinal);

        if (bom.Dependencies == null)
            return refs;

        foreach (var dep in bom.Dependencies)
        {
            if (!string.IsNullOrEmpty(dep.Ref))
                refs.Add(dep.Ref);
        }

        return refs;
    }

    private static List<Component> CollectComponents(Bom bom, bool includePrimaryComponent)
    {
        var components = new List<Component>();

        if (includePrimaryComponent && bom.Metadata?.Component != null)
        {
            components.Add(bom.Metadata.Component);
        }

        if (bom.Components != null)
        {
            components.AddRange(bom.Components);
        }

        return components;
    }

    private static ValidationResult BuildResult(
        List<ValidationFinding> findings,
        ValidationOptions options,
        string inputFormat,
        int componentsChecked)
    {
        var version = typeof(ValidationEngine).Assembly.GetName().Version;
        var metadata = new ValidationMetadata(
            validatorVersion: version?.ToString(3) ?? "0.0.0",
            validatedAt: DateTimeOffset.UtcNow,
            inputFormat: inputFormat);

        return new ValidationResult(
            findings,
            options.TrVersion,
            metadata,
            componentsChecked,
            options.StrictMode);
    }
}
