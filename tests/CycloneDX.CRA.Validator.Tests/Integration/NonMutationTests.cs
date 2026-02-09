using CycloneDX.Models;
using FluentAssertions;
using Bom = CycloneDX.Models.Bom;
using Component = CycloneDX.Models.Component;

namespace CycloneDX.CRA.Validator.Tests.Integration;

public class NonMutationTests
{
    [Fact]
    public void Validate_DoesNotModifyBom()
    {
        var bom = new Bom
        {
            SpecVersion = SpecificationVersion.v1_6,
            SerialNumber = "urn:uuid:test-123",
            Version = 1,
            Components = new List<Component>
            {
                new()
                {
                    Name = "test-lib",
                    Version = "1.0.0",
                    Type = Component.Classification.Library,
                    BomRef = "ref-1"
                }
            }
        };

        // Serialize before
        var jsonBefore = CycloneDX.Json.Serializer.Serialize(bom);

        // Validate
        CraValidator.Validate(bom);

        // Serialize after
        var jsonAfter = CycloneDX.Json.Serializer.Serialize(bom);

        jsonAfter.Should().Be(jsonBefore, "validation must not modify the input BOM");
    }
}
