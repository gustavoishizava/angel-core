using Angel.Core.Results;

namespace Angel.Core.UnitTest.Results;

public class ResultTests
{
    [Fact]
    public void Success_ShouldReturnSuccessfulResultWithoutErrors()
    {
        // Arrange & Act
        var result = Result.Success();

        // Assert
        Assert.True(result.Successfully);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Failure_WhenErrorsAreProvided_ShouldReturnFailedResultWithSameErrors()
    {
        // Arrange
        var errors = new Dictionary<string, string[]> { { "Name", ["Required", "Too short"] } };

        // Act
        var result = Result.Failure(errors);

        // Assert
        Assert.False(result.Successfully);
        Assert.Same(errors, result.Errors);
    }

    [Fact]
    public void Failure_WhenErrorsAreEmpty_ShouldBeConsideredSuccessful()
    {
        // Arrange & Act
        var result = Result.Failure(new Dictionary<string, string[]>());

        // Assert
        Assert.True(result.Successfully);
    }

    [Fact]
    public void Failure_WhenErrorAndDetailAreProvided_ShouldReturnSingleError()
    {
        // Arrange & Act
        var result = Result.Failure("Name", "Required");

        // Assert
        Assert.False(result.Successfully);
        var error = Assert.Single(result.Errors);
        Assert.Equal("Name", error.Key);
        Assert.Equal(["Required"], error.Value);
    }
}
