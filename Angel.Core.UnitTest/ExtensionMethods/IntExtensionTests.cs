using Angel.Core.ExtensionMethods;

namespace Angel.Core.UnitTest.ExtensionMethods;

public class IntExtensionTests
{
    [Theory]
    [InlineData(int.MinValue, false)]
    [InlineData(-1, false)]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(int.MaxValue, true)]
    public void IsPositive_ShouldReturnExpectedResult(int value, bool expected)
    {
        // Arrange & Act
        var isPositive = value.IsPositive();

        // Assert
        Assert.Equal(expected, isPositive);
    }

    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, true)]
    [InlineData(1, false)]
    [InlineData(int.MaxValue, false)]
    public void IsFirstIndex_ShouldReturnExpectedResult(int index, bool expected)
    {
        // Arrange & Act
        var isFirstIndex = index.IsFirstIndex();

        // Assert
        Assert.Equal(expected, isFirstIndex);
    }
}
