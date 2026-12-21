using Angel.Core.Results;
using Angel.Core.Results.Abstractions;

namespace Angel.Core.UnitTest.Results;

public class ResultOfTDataTests
{
    private sealed record Data(int Id);

    [Fact]
    public void Success_ShouldReturnSuccessfulResultWithValue()
    {
        // Arrange
        var data = new Data(1);

        // Act
        var result = Result<Data>.Success(data);

        // Assert
        Assert.True(result.Successfully);
        Assert.Empty(result.Errors);
        Assert.Same(data, result.Value);
    }

    [Fact]
    public void Failure_WhenErrorsAreProvided_ShouldReturnFailedResultWithoutValue()
    {
        // Arrange
        var errors = new Dictionary<string, string[]> { { "Id", ["Invalid"] } };

        // Act
        var result = Result<Data>.Failure(errors);

        // Assert
        Assert.False(result.Successfully);
        Assert.Null(result.Value);
        Assert.Same(errors, result.Errors);
    }

    [Fact]
    public void Failure_WhenDataAndErrorsAreProvided_ShouldReturnFailedResultWithValue()
    {
        // Arrange
        var data = new Data(1);
        var errors = new Dictionary<string, string[]> { { "Id", ["Invalid"] } };

        // Act
        var result = Result<Data>.Failure(data, errors);

        // Assert
        Assert.False(result.Successfully);
        Assert.Same(data, result.Value);
        Assert.Same(errors, result.Errors);
    }

    [Fact]
    public void Failure_WhenErrorAndDetailAreProvided_ShouldReturnSingleErrorWithoutValue()
    {
        // Arrange & Act
        var result = Result<Data>.Failure("Id", "Invalid");

        // Assert
        Assert.False(result.Successfully);
        Assert.Null(result.Value);
        var error = Assert.Single(result.Errors);
        Assert.Equal("Id", error.Key);
        Assert.Equal(["Invalid"], error.Value);
    }

    [Fact]
    public void Result_ShouldBeAssignableToIResultOfTData()
    {
        // Arrange & Act
        var result = Result<Data>.Success(new Data(1));

        // Assert
        Assert.IsType<IResult<Data>>(result, exactMatch: false);
    }
}
