namespace CycloneDX.CRA.Validator.Models;

/// <summary>
/// Metadata about a validation run.
/// </summary>
public class ValidationMetadata
{
    public string ValidatorVersion { get; }
    public DateTimeOffset ValidatedAt { get; }
    public string InputFormat { get; }

    internal ValidationMetadata(string validatorVersion, DateTimeOffset validatedAt, string inputFormat)
    {
        ValidatorVersion = validatorVersion;
        ValidatedAt = validatedAt;
        InputFormat = inputFormat;
    }
}
