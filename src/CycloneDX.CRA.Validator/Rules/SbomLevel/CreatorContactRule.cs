using CycloneDX.CRA.Validator.Models;

namespace CycloneDX.CRA.Validator.Rules.SbomLevel;

internal class CreatorContactRule : ISbomRule
{
    public string RuleId => "TR-S1";
    public string Category => "SbomMetadata";

    public IEnumerable<ValidationFinding> Evaluate(RuleContext context)
    {
        var metadata = context.Bom.Metadata;

        if (metadata == null)
        {
            yield return new ValidationFinding(
                Severity: ValidationSeverity.Error,
                RuleId: RuleId,
                Category: Category,
                Message: "SBOM metadata is missing.",
                TrSection: "5.4.1",
                Remediation: "Add metadata with creator contact information (manufacturer, supplier, or authors with email or URL).");
            yield break;
        }

        if (HasValidContact(metadata))
            yield break;

        yield return new ValidationFinding(
            Severity: ValidationSeverity.Error,
            RuleId: RuleId,
            Category: Category,
            Message: "No creator contact information found. At least one manufacturer, supplier, or author must include an email address or URL.",
            TrSection: "5.4.1",
            Remediation: "Add an email or URL to the SBOM manufacturer, supplier, or authors field.");
    }

    private static bool HasValidContact(CycloneDX.Models.Metadata metadata)
    {
        // Check manufacturer
        if (HasEntityContact(metadata.Manufacturer))
            return true;

        // Check supplier
        if (HasEntityContact(metadata.Supplier))
            return true;

        // Check authors
        if (metadata.Authors != null)
        {
            foreach (var author in metadata.Authors)
            {
                if (!string.IsNullOrWhiteSpace(author.Email))
                    return true;
            }
        }

        return false;
    }

    private static bool HasEntityContact(CycloneDX.Models.OrganizationalEntity? entity)
    {
        if (entity == null)
            return false;

        // Check entity URLs
        if (entity.Url != null)
        {
            foreach (var url in entity.Url)
            {
                if (!string.IsNullOrWhiteSpace(url))
                    return true;
            }
        }

        // Check entity contacts for email
        if (entity.Contact != null)
        {
            foreach (var contact in entity.Contact)
            {
                if (!string.IsNullOrWhiteSpace(contact.Email))
                    return true;
            }
        }

        return false;
    }
}
