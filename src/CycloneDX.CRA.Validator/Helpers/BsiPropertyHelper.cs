using CycloneDX.Models;

namespace CycloneDX.CRA.Validator.Helpers;

/// <summary>
/// Helper for extracting and validating BSI taxonomy properties from CycloneDX components.
/// </summary>
public static class BsiPropertyHelper
{
    public const string Namespace = "bsi:component:";
    public const string Executable = "bsi:component:executable";
    public const string Archive = "bsi:component:archive";
    public const string Structured = "bsi:component:structured";
    public const string Filename = "bsi:component:filename";
    public const string AssociatedLicences = "bsi:component:associatedLicences";

    public static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> AllowedValues =
        new Dictionary<string, IReadOnlyList<string>>
        {
            [Executable] = new[] { "executable", "non-executable" },
            [Archive] = new[] { "archive", "no archive" },
            [Structured] = new[] { "structured", "unstructured" },
        };

    public static IReadOnlyDictionary<string, List<string>> ExtractBsiProperties(Component component)
    {
        var result = new Dictionary<string, List<string>>(StringComparer.Ordinal);

        if (component.Properties == null)
            return result;

        foreach (var prop in component.Properties)
        {
            if (prop.Name != null && prop.Name.StartsWith(Namespace, StringComparison.Ordinal))
            {
                if (!result.TryGetValue(prop.Name, out var values))
                {
                    values = new List<string>();
                    result[prop.Name] = values;
                }
                values.Add(prop.Value ?? string.Empty);
            }
        }

        return result;
    }
}
