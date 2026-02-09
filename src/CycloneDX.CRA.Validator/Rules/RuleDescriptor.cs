using CycloneDX.CRA.Validator.Models;

namespace CycloneDX.CRA.Validator.Rules;

public class RuleDescriptor
{
    public string RuleId { get; }
    public string Name { get; }
    public ValidationSeverity DefaultSeverity { get; }
    public string TrSection { get; }
    public string MessageFormat { get; }
    public string RemediationFormat { get; }

    public RuleDescriptor(
        string ruleId,
        string name,
        ValidationSeverity defaultSeverity,
        string trSection,
        string messageFormat,
        string remediationFormat)
    {
        RuleId = ruleId;
        Name = name;
        DefaultSeverity = defaultSeverity;
        TrSection = trSection;
        MessageFormat = messageFormat;
        RemediationFormat = remediationFormat;
    }
}
