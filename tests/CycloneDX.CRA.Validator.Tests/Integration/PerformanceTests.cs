using System.Diagnostics;
using CycloneDX.Models;
using FluentAssertions;
using Bom = CycloneDX.Models.Bom;
using Component = CycloneDX.Models.Component;

namespace CycloneDX.CRA.Validator.Tests.Integration;

public class PerformanceTests
{
    [Fact]
    public void Validate_5000Components_CompletesWithin2Seconds()
    {
        var components = new List<Component>();
        var dependencies = new List<Dependency>();

        for (int i = 0; i < 5000; i++)
        {
            var bomRef = $"ref-{i}";
            components.Add(new Component
            {
                Name = $"component-{i}",
                Version = "1.0.0",
                Type = Component.Classification.Library,
                BomRef = bomRef,
                Purl = $"pkg:npm/component-{i}@1.0.0",
                Hashes = new List<Hash>
                {
                    new() { Alg = Hash.HashAlgorithm.SHA_256, Content = $"hash-{i}" }
                },
                Licenses = new List<LicenseChoice>
                {
                    new() { License = new CycloneDX.Models.License { Id = "MIT" } }
                },
                Supplier = new OrganizationalEntity
                {
                    Name = $"Vendor-{i}",
                    Url = new List<string> { $"https://vendor-{i}.com" }
                },
                Properties = new List<Property>
                {
                    new() { Name = "bsi:component:executable", Value = "non-executable" },
                    new() { Name = "bsi:component:archive", Value = "no archive" },
                    new() { Name = "bsi:component:structured", Value = "structured" },
                    new() { Name = "bsi:component:associatedLicences", Value = "MIT" }
                }
            });
            dependencies.Add(new Dependency { Ref = bomRef });
        }

        var bom = new Bom
        {
            SpecVersion = SpecificationVersion.v1_6,
            SerialNumber = "urn:uuid:perf-test",
            Version = 1,
            Metadata = new Metadata
            {
                Timestamp = DateTime.UtcNow,
                Authors = new List<OrganizationalContact>
                {
                    new() { Email = "test@example.com" }
                }
            },
            Components = components,
            Dependencies = dependencies
        };

        var sw = Stopwatch.StartNew();
        var result = CraValidator.Validate(bom);
        sw.Stop();

        sw.Elapsed.TotalSeconds.Should().BeLessThan(2.0,
            "5,000 components must validate in under 2 seconds");
        result.Summary.ComponentsChecked.Should().Be(5000);
    }
}
