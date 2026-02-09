using CycloneDX.CRA.Validator.Models;
using Bom = CycloneDX.Models.Bom;

namespace CycloneDX.CRA.Validator;

/// <summary>
/// Validates CycloneDX SBOM documents against BSI TR-03183-2 for EU Cyber Resilience Act compliance.
/// </summary>
public static class CraValidator
{
    private static readonly ValidationEngine Engine = new();

    /// <summary>
    /// Validates a deserialized CycloneDX BOM object.
    /// </summary>
    /// <param name="bom">The CycloneDX BOM to validate.</param>
    /// <param name="options">Optional validation options.</param>
    /// <returns>An immutable validation result.</returns>
    public static ValidationResult Validate(Bom bom, ValidationOptions? options = null)
    {
        options ??= new ValidationOptions();
        return Engine.Execute(bom, options, inputFormat: "BOM");
    }

    /// <summary>
    /// Validates a CycloneDX BOM from a JSON string.
    /// </summary>
    /// <param name="json">The JSON content of the CycloneDX BOM.</param>
    /// <param name="options">Optional validation options.</param>
    /// <returns>An immutable validation result.</returns>
    public static ValidationResult ValidateJson(string json, ValidationOptions? options = null)
    {
        options ??= new ValidationOptions();

        Bom bom;
        try
        {
            bom = CycloneDX.Json.Serializer.Deserialize(json);
        }
        catch (Exception ex)
        {
            return CreateDeserializationFailure(ex, "JSON", options);
        }

        return Engine.Execute(bom, options, inputFormat: "JSON");
    }

    /// <summary>
    /// Validates a CycloneDX BOM from an XML string.
    /// </summary>
    /// <param name="xml">The XML content of the CycloneDX BOM.</param>
    /// <param name="options">Optional validation options.</param>
    /// <returns>An immutable validation result.</returns>
    public static ValidationResult ValidateXml(string xml, ValidationOptions? options = null)
    {
        options ??= new ValidationOptions();

        Bom bom;
        try
        {
            bom = CycloneDX.Xml.Serializer.Deserialize(xml);
        }
        catch (Exception ex)
        {
            return CreateDeserializationFailure(ex, "XML", options);
        }

        return Engine.Execute(bom, options, inputFormat: "XML");
    }

    /// <summary>
    /// Validates a CycloneDX BOM from a file, auto-detecting JSON or XML format.
    /// </summary>
    /// <param name="filePath">The path to the CycloneDX BOM file.</param>
    /// <param name="options">Optional validation options.</param>
    /// <returns>An immutable validation result.</returns>
    public static ValidationResult ValidateFile(string filePath, ValidationOptions? options = null)
    {
        options ??= new ValidationOptions();

        string content;
        try
        {
            content = File.ReadAllText(filePath);
        }
        catch (Exception ex)
        {
            return CreateFileReadFailure(ex, filePath, options);
        }

        var firstChar = content.AsSpan().TrimStart().Length > 0
            ? content.AsSpan().TrimStart()[0]
            : '\0';

        return firstChar switch
        {
            '{' or '[' => ValidateJsonContent(content, options),
            '<' => ValidateXmlContent(content, options),
            _ => throw new ArgumentException($"Cannot determine format of '{filePath}'. Expected JSON or XML content.")
        };
    }

    private static ValidationResult ValidateJsonContent(string json, ValidationOptions options)
    {
        Bom bom;
        try
        {
            bom = CycloneDX.Json.Serializer.Deserialize(json);
        }
        catch (Exception ex)
        {
            return CreateDeserializationFailure(ex, "JSON", options);
        }

        return Engine.Execute(bom, options, inputFormat: "JSON");
    }

    private static ValidationResult ValidateXmlContent(string xml, ValidationOptions options)
    {
        Bom bom;
        try
        {
            bom = CycloneDX.Xml.Serializer.Deserialize(xml);
        }
        catch (Exception ex)
        {
            return CreateDeserializationFailure(ex, "XML", options);
        }

        return Engine.Execute(bom, options, inputFormat: "XML");
    }

    private static ValidationResult CreateDeserializationFailure(Exception ex, string format, ValidationOptions options)
    {
        var finding = new ValidationFinding(
            Severity: ValidationSeverity.Error,
            RuleId: "TR-T1",
            Category: "Structure",
            Message: $"Failed to deserialize {format} input: {ex.Message}",
            Remediation: $"Ensure the file is valid CycloneDX {format}.");

        var version = typeof(CraValidator).Assembly.GetName().Version;
        var metadata = new ValidationMetadata(
            validatorVersion: version?.ToString(3) ?? "0.0.0",
            validatedAt: DateTimeOffset.UtcNow,
            inputFormat: format);

        return new ValidationResult(
            new[] { finding },
            options.TrVersion,
            metadata,
            componentsChecked: 0,
            options.StrictMode);
    }

    private static ValidationResult CreateFileReadFailure(Exception ex, string filePath, ValidationOptions options)
    {
        var finding = new ValidationFinding(
            Severity: ValidationSeverity.Error,
            RuleId: "TR-T1",
            Category: "Structure",
            Message: $"Failed to read file '{filePath}': {ex.Message}",
            Remediation: "Ensure the file exists and is readable.");

        var version = typeof(CraValidator).Assembly.GetName().Version;
        var metadata = new ValidationMetadata(
            validatorVersion: version?.ToString(3) ?? "0.0.0",
            validatedAt: DateTimeOffset.UtcNow,
            inputFormat: "Unknown");

        return new ValidationResult(
            new[] { finding },
            options.TrVersion,
            metadata,
            componentsChecked: 0,
            options.StrictMode);
    }
}
