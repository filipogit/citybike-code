using CityBike.Core;
using Xunit;

namespace CityBike.Tests;

public class AgeValidatorTests
{
    private readonly AgeValidator _validator = new();
    private readonly DateOnly _today = new(2026, 3, 19);

    [Fact]
    public void IsAdult_Turns18Tomorrow_ReturnsFalse()
    {
        // Arrange
        var birthDate = new DateOnly(2008, 3, 20);

        // Act
        bool result = _validator.IsAdult(birthDate, _today);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsAdult_Turns18Today_ReturnsTrue()
    {
        // Arrange
        var birthDate = new DateOnly(2008, 3, 19);

        // Act
        bool result = _validator.IsAdult(birthDate, _today);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsAdult_Turned18Yesterday_ReturnsTrue()
    {
        // Arrange
        var birthDate = new DateOnly(2008, 3, 18);

        // Act
        bool result = _validator.IsAdult(birthDate, _today);

        // Assert
        Assert.True(result);
    }
}
