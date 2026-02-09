using System.Reflection;
using System.Text.Json;

namespace CycloneDX.CRA.Validator.Helpers;

/// <summary>
/// Validates SPDX license identifiers and expressions against the embedded SPDX license list.
/// </summary>
public static class SpdxLicenseValidator
{
    private static readonly Lazy<SpdxData> Data = new(LoadSpdxData);

    public static bool IsValidLicenseId(string id)
        => Data.Value.LicenseIds.Contains(id);

    public static bool IsDeprecated(string id)
        => Data.Value.DeprecatedIds.Contains(id);

    public static bool IsValidExceptionId(string id)
        => Data.Value.ExceptionIds.Contains(id);

    /// <summary>
    /// Validates an SPDX license expression (e.g., "MIT OR Apache-2.0").
    /// Accepts LicenseRef-* custom identifiers per SPDX spec.
    /// Returns true if the expression is syntactically valid and all IDs are recognized.
    /// </summary>
    public static bool IsValidExpression(string expression, out List<string> unknownIds)
    {
        unknownIds = new List<string>();

        if (string.IsNullOrWhiteSpace(expression))
            return false;

        var tokens = Tokenize(expression);
        return ValidateTokens(tokens, unknownIds);
    }

    private static List<string> Tokenize(string expression)
    {
        var tokens = new List<string>();
        var current = new System.Text.StringBuilder();

        foreach (var ch in expression)
        {
            if (ch == '(' || ch == ')')
            {
                if (current.Length > 0)
                {
                    tokens.Add(current.ToString());
                    current.Clear();
                }
                tokens.Add(ch.ToString());
            }
            else if (char.IsWhiteSpace(ch))
            {
                if (current.Length > 0)
                {
                    tokens.Add(current.ToString());
                    current.Clear();
                }
            }
            else
            {
                current.Append(ch);
            }
        }

        if (current.Length > 0)
            tokens.Add(current.ToString());

        return tokens;
    }

    private static bool ValidateTokens(List<string> tokens, List<string> unknownIds)
    {
        if (tokens.Count == 0)
            return false;

        // Strip parentheses and operators, validate remaining IDs
        bool expectId = true;
        int parenDepth = 0;

        for (int i = 0; i < tokens.Count; i++)
        {
            var token = tokens[i];

            if (token == "(")
            {
                if (!expectId) return false;
                parenDepth++;
                continue;
            }

            if (token == ")")
            {
                if (expectId) return false;
                parenDepth--;
                if (parenDepth < 0) return false;
                continue;
            }

            if (string.Equals(token, "AND", StringComparison.Ordinal) ||
                string.Equals(token, "OR", StringComparison.Ordinal))
            {
                if (expectId) return false;
                expectId = true;
                continue;
            }

            if (string.Equals(token, "WITH", StringComparison.Ordinal))
            {
                if (expectId) return false;
                // Next token must be an exception ID
                i++;
                if (i >= tokens.Count) return false;
                var exceptionId = tokens[i];
                if (!IsValidExceptionId(exceptionId))
                    unknownIds.Add(exceptionId);
                continue;
            }

            // Must be a license ID
            if (!expectId) return false;

            // Handle SPDX id with optional + suffix (e.g., "GPL-2.0+")
            var licenseId = token.EndsWith("+") ? token[..^1] : token;

            if (licenseId.StartsWith("LicenseRef-", StringComparison.Ordinal))
            {
                // Custom license references are always valid per SPDX spec
            }
            else if (!IsValidLicenseId(licenseId))
            {
                unknownIds.Add(licenseId);
            }

            expectId = false;
        }

        return parenDepth == 0 && !expectId && unknownIds.Count == 0;
    }

    private static SpdxData LoadSpdxData()
    {
        var assembly = typeof(SpdxLicenseValidator).Assembly;
        using var stream = assembly.GetManifestResourceStream(
            "CycloneDX.CRA.Validator.Resources.spdx-licenses.json");

        if (stream == null)
            throw new InvalidOperationException("Embedded SPDX license list resource not found.");

        using var doc = JsonDocument.Parse(stream);
        var root = doc.RootElement;

        var licenseIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var deprecatedIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var exceptionIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var id in root.GetProperty("licenseIds").EnumerateArray())
            licenseIds.Add(id.GetString()!);

        foreach (var id in root.GetProperty("deprecatedIds").EnumerateArray())
            deprecatedIds.Add(id.GetString()!);

        foreach (var id in root.GetProperty("exceptionIds").EnumerateArray())
            exceptionIds.Add(id.GetString()!);

        return new SpdxData(licenseIds, deprecatedIds, exceptionIds);
    }

    private sealed record SpdxData(
        HashSet<string> LicenseIds,
        HashSet<string> DeprecatedIds,
        HashSet<string> ExceptionIds);
}
