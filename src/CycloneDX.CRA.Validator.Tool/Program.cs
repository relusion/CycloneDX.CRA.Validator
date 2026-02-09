using System.CommandLine;
using System.CommandLine.Invocation;
using CycloneDX.CRA.Validator;
using CycloneDX.CRA.Validator.Models;
using CycloneDX.CRA.Validator.Reporting;
using CycloneDX.CRA.Validator.Tool;

var fileArg = new Argument<FileInfo>("file", "Path to CycloneDX SBOM file (JSON or XML)");
var formatOption = new Option<string>("--format", () => "text", "Output format: text, json");
var strictOption = new Option<bool>("--strict", "Treat warnings as errors");
var suppressOption = new Option<string[]>("--suppress", "Rule IDs to suppress (e.g., TR-P1 TR-P2)")
{
    AllowMultipleArgumentsPerToken = true
};
var trVersionOption = new Option<string>("--tr-version", () => "2.1.0", "BSI TR-03183-2 version to validate against");
var verboseOption = new Option<bool>("--verbose", "Show info-level findings");
var quietOption = new Option<bool>("--quiet", "Suppress output; exit code only");
var outputOption = new Option<FileInfo?>("--output", "Write output to file instead of stdout");

var rootCommand = new RootCommand("Validate CycloneDX SBOMs against BSI TR-03183-2 for CRA compliance")
{
    fileArg, formatOption, strictOption, suppressOption,
    trVersionOption, verboseOption, quietOption, outputOption
};

rootCommand.SetHandler((InvocationContext ctx) =>
{
    var file = ctx.ParseResult.GetValueForArgument(fileArg);
    var format = ctx.ParseResult.GetValueForOption(formatOption)!;
    var strict = ctx.ParseResult.GetValueForOption(strictOption);
    var suppress = ctx.ParseResult.GetValueForOption(suppressOption);
    var trVersion = ctx.ParseResult.GetValueForOption(trVersionOption)!;
    var verbose = ctx.ParseResult.GetValueForOption(verboseOption);
    var quiet = ctx.ParseResult.GetValueForOption(quietOption);
    var output = ctx.ParseResult.GetValueForOption(outputOption);

    if (!file.Exists)
    {
        if (!quiet)
            Console.Error.WriteLine($"Error: File not found: {file.FullName}");
        ctx.ExitCode = ExitCodes.InputError;
        return;
    }

    var options = new ValidationOptions
    {
        TrVersion = trVersion,
        StrictMode = strict,
        SuppressRules = suppress != null ? new HashSet<string>(suppress) : new HashSet<string>()
    };

    ValidationResult result;
    try
    {
        result = CraValidator.ValidateFile(file.FullName, options);
    }
    catch (ArgumentException ex)
    {
        if (!quiet)
            Console.Error.WriteLine($"Error: {ex.Message}");
        ctx.ExitCode = ExitCodes.InputError;
        return;
    }

    if (!quiet)
    {
        string report = format.ToLowerInvariant() switch
        {
            "json" => result.ToJson(),
            "text" => result.ToText(includeInfo: verbose),
            _ => result.ToText(includeInfo: verbose)
        };

        if (output != null)
        {
            File.WriteAllText(output.FullName, report);
        }
        else
        {
            Console.Write(report);
        }
    }

    ctx.ExitCode = result.IsValid ? ExitCodes.Success : ExitCodes.ValidationFailed;
});

return await rootCommand.InvokeAsync(args);
