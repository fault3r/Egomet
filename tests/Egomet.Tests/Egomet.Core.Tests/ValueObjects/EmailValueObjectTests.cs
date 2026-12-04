
using System;
using Xunit;
using Egomet.Core.Exceptions;
using Egomet.Core.ValueObjects;

namespace Egomet.Tests.Egomet.Core.Tests.ValueObjects;

public class EmailValueObjectTests
{
    [Fact]
    public void Parse_ValidEmail_ShouldNormalizeValue()
    {
        const string email = "  Hamed@Example.com  ";

        var result = EmailValueObject.Parse(email);

        Assert.Equal("hamed@example.com", result.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("invalid-email")]
    [InlineData("@example.com")]
    [InlineData("user@.com")]
    [InlineData("user@example.")]
    [InlineData("user@example..com")]
    public void Parse_InvalidEmail_ShouldThrowDomainException(
        string email)
    {
        Assert.Throws<DomainException>(
            () => EmailValueObject.Parse(email));
    }

    [Fact]
    public void Parse_SameEmail_ShouldBeEqual()
    {
        var first = EmailValueObject.Parse("Hamed@Example.com");
        var second = EmailValueObject.Parse("hamed@example.com");

        Assert.Equal(first, second);
    }
}
