using CycloneDX.CRA.Validator.Models;

namespace CycloneDX.CRA.Validator.Rules.ComponentLevel;

internal class ComponentCreatorRule : IComponentRule
{
    public string RuleId => "TR-C3";
    public string Category => "Component";

    public IEnumerable<ValidationFinding> Evaluate(ComponentContext context)
    {
        var component = context.Component;

        if (HasCreatorContact(component))
            yield break;

        yield return new ValidationFinding(
            Severity: ValidationSeverity.Error,
            RuleId: RuleId,
            Category: Category,
            Message: $"Component '{context.ComponentDisplayName}' has no creator contact information (supplier or author with email/URL).",
            ComponentRef: context.BomRef,
            ComponentName: context.ComponentDisplayName,
            TrSection: "5.5.3",
            Remediation: "Add a supplier or author with an email address or URL to the component.");
    }

    private static bool HasCreatorContact(CycloneDX.Models.Component component)
    {
        // Check supplier
        if (component.Supplier != null)
        {
            if (HasEntityContact(component.Supplier))
                return true;
        }

        // Check authors
        if (component.Authors != null)
        {
            foreach (var author in component.Authors)
            {
                if (!string.IsNullOrWhiteSpace(author.Email))
                    return true;
            }
        }

        return false;
    }

    private static bool HasEntityContact(CycloneDX.Models.OrganizationalEntity entity)
    {
        if (entity.Url != null)
        {
            foreach (var url in entity.Url)
            {
                if (!string.IsNullOrWhiteSpace(url))
                    return true;
            }
        }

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
