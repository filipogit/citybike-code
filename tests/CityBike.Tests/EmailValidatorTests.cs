using CityBike.Core;
using Xunit;

namespace CityBike.Tests;

public class EmailValidatorTests
{
    private readonly EmailValidator _validator = new();

    [Fact]
    public void IsValid_ValidEmail_ReturnsTrue()
    {
        // Arrange
        string email = "anna@stad.se";

        // Act
        bool result = _validator.IsValid(email);

        // Assert
        Assert.True(result);
    }

    [Theory]
    [InlineData("anna@")]
    [InlineData("anna@.")]
    [InlineData("@stad.se")]
    [InlineData("")]
    public void IsValid_InvalidEmail_ReturnsFalse(string email)
    {
        bool result = _validator.IsValid(email);

        Assert.False(result);
    }
}
