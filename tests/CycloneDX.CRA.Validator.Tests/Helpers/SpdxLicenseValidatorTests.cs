using CycloneDX.CRA.Validator.Helpers;
using FluentAssertions;

namespace CycloneDX.CRA.Validator.Tests.Helpers;

public class SpdxLicenseValidatorTests
{
    [Theory]
    [InlineData("MIT")]
    [InlineData("Apache-2.0")]
    [InlineData("GPL-3.0-only")]
    [InlineData("BSD-2-Clause")]
    public void IsValidLicenseId_KnownId_ReturnsTrue(string id)
    {
        SpdxLicenseValidator.IsValidLicenseId(id).Should().BeTrue();
    }

    [Theory]
    [InlineData("FAKE-LICENSE")]
    [InlineData("")]
    [InlineData("Not-A-License")]
    public void IsValidLicenseId_UnknownId_ReturnsFalse(string id)
    {
        SpdxLicenseValidator.IsValidLicenseId(id).Should().BeFalse();
    }

    [Theory]
    [InlineData("GPL-2.0")]
    [InlineData("AGPL-1.0")]
    public void IsDeprecated_DeprecatedId_ReturnsTrue(string id)
    {
        SpdxLicenseValidator.IsDeprecated(id).Should().BeTrue();
    }

    [Fact]
    public void IsDeprecated_CurrentId_ReturnsFalse()
    {
        SpdxLicenseValidator.IsDeprecated("MIT").Should().BeFalse();
    }

    [Theory]
    [InlineData("Classpath-exception-2.0")]
    [InlineData("LLVM-exception")]
    public void IsValidExceptionId_KnownException_ReturnsTrue(string id)
    {
        SpdxLicenseValidator.IsValidExceptionId(id).Should().BeTrue();
    }

    [Fact]
    public void IsValidExceptionId_UnknownException_ReturnsFalse()
    {
        SpdxLicenseValidator.IsValidExceptionId("Fake-exception").Should().BeFalse();
    }

    [Theory]
    [InlineData("MIT")]
    [InlineData("MIT OR Apache-2.0")]
    [InlineData("MIT AND BSD-2-Clause")]
    [InlineData("(MIT OR Apache-2.0) AND BSD-3-Clause")]
    [InlineData("GPL-2.0-only WITH Classpath-exception-2.0")]
    [InlineData("Apache-2.0+")]
    [InlineData("LicenseRef-custom")]
    public void IsValidExpression_ValidExpression_ReturnsTrue(string expression)
    {
        var result = SpdxLicenseValidator.IsValidExpression(expression, out var unknownIds);

        result.Should().BeTrue();
        unknownIds.Should().BeEmpty();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("AND")]
    [InlineData("MIT AND")]
    [InlineData("OR MIT")]
    [InlineData("MIT AND OR Apache-2.0")]
    [InlineData("(MIT")]
    [InlineData("MIT)")]
    public void IsValidExpression_InvalidSyntax_ReturnsFalse(string expression)
    {
        var result = SpdxLicenseValidator.IsValidExpression(expression, out _);

        result.Should().BeFalse();
    }

    [Fact]
    public void IsValidExpression_UnknownId_ReturnsFalseWithIds()
    {
        var result = SpdxLicenseValidator.IsValidExpression(
            "MIT OR FakeLicense-1.0", out var unknownIds);

        result.Should().BeFalse();
        unknownIds.Should().Contain("FakeLicense-1.0");
    }

    [Fact]
    public void IsValidExpression_WithUnknownException_ReturnsFalseWithIds()
    {
        var result = SpdxLicenseValidator.IsValidExpression(
            "MIT WITH FakeException", out var unknownIds);

        result.Should().BeFalse();
        unknownIds.Should().Contain("FakeException");
    }

    [Fact]
    public void IsValidExpression_Null_ReturnsFalse()
    {
        var result = SpdxLicenseValidator.IsValidExpression(null!, out _);

        result.Should().BeFalse();
    }
}
