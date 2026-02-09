using CycloneDX.CRA.Validator.Models;
using CycloneDX.CRA.Validator.Rules;
using CycloneDX.CRA.Validator.Rules.ComponentLevel;
using CycloneDX.Models;
using FluentAssertions;

namespace CycloneDX.CRA.Validator.Tests.Rules.ComponentLevel;

public class HashRuleTests
{
    private readonly HashRule _rule = new();

    [Fact]
    public void Evaluate_WithSha256_ReturnsPass()
    {
        var component = new Component
        {
            Name = "lib", Version = "1.0",
            Hashes = new List<Hash>
            {
                new() { Alg = Hash.HashAlgorithm.SHA_256, Content = "abc123" }
            }
        };
        var context = CreateContext(component);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().BeEmpty();
    }

    [Fact]
    public void Evaluate_NoHashes_ReturnsError()
    {
        var component = new Component { Name = "lib", Version = "1.0" };
        var context = CreateContext(component);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.Severity.Should().Be(ValidationSeverity.Error);
    }

    [Fact]
    public void Evaluate_Md5Only_ReturnsWarning()
    {
        var component = new Component
        {
            Name = "lib", Version = "1.0",
            Hashes = new List<Hash>
            {
                new() { Alg = Hash.HashAlgorithm.MD5, Content = "abc123" }
            }
        };
        var context = CreateContext(component);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.Severity.Should().Be(ValidationSeverity.Warning);
    }

    [Fact]
    public void Evaluate_Sha1Only_ReturnsWarning()
    {
        var component = new Component
        {
            Name = "lib", Version = "1.0",
            Hashes = new List<Hash>
            {
                new() { Alg = Hash.HashAlgorithm.SHA_1, Content = "abc123" }
            }
        };
        var context = CreateContext(component);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().ContainSingle()
                .Which.Severity.Should().Be(ValidationSeverity.Warning);
    }

    [Fact]
    public void Evaluate_Md5PlusSha256_ReturnsPass()
    {
        var component = new Component
        {
            Name = "lib", Version = "1.0",
            Hashes = new List<Hash>
            {
                new() { Alg = Hash.HashAlgorithm.MD5, Content = "abc" },
                new() { Alg = Hash.HashAlgorithm.SHA_256, Content = "def" }
            }
        };
        var context = CreateContext(component);

        var findings = _rule.Evaluate(context).ToList();

        findings.Should().BeEmpty();
    }

    private static ComponentContext CreateContext(Component component)
    {
        var ruleContext = new RuleContext(
            new Bom { SpecVersion = SpecificationVersion.v1_6 },
            new ValidationOptions(),
            new HashSet<string>());
        return new ComponentContext(component, ruleContext,
            new Dictionary<string, List<string>>());
    }
}
