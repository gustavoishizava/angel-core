using Angel.Core.ExtensionMethods;

namespace Angel.Core.UnitTest.ExtensionMethods;

public class EnumerableExtensionTests
{
    private sealed record Item(int Id, string Name);

    [Fact]
    public void IsNullOrEmpty_WhenSourceIsNull_ShouldReturnTrue()
    {
        // Arrange
        IEnumerable<int> source = null!;

        // Act
        var result = source.IsNullOrEmpty();

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsNullOrEmpty_WhenSourceIsEmpty_ShouldReturnTrue()
    {
        // Arrange
        IEnumerable<int> source = [];

        // Act
        var result = source.IsNullOrEmpty();

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsNullOrEmpty_WhenSourceHasItems_ShouldReturnFalse()
    {
        // Arrange
        IEnumerable<int> source = [1];

        // Act
        var result = source.IsNullOrEmpty();

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void ContainsSingle_WhenSourceIsNull_ShouldReturnFalse()
    {
        // Arrange
        IEnumerable<int> source = null!;

        // Act
        var result = source.ContainsSingle();

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void ContainsSingle_WhenSourceIsEmpty_ShouldReturnFalse()
    {
        // Arrange
        IEnumerable<int> source = [];

        // Act
        var result = source.ContainsSingle();

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void ContainsSingle_WhenSourceHasOneItem_ShouldReturnTrue()
    {
        // Arrange
        IEnumerable<int> source = [1];

        // Act
        var result = source.ContainsSingle();

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void ContainsSingle_WhenSourceHasMoreThanOneItem_ShouldReturnFalse()
    {
        // Arrange
        IEnumerable<int> source = [1, 2];

        // Act
        var result = source.ContainsSingle();

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void ThereAreDuplicates_WhenSourceIsNull_ShouldReturnFalse()
    {
        // Arrange
        IEnumerable<Item> source = null!;

        // Act
        var result = source.ThereAreDuplicates(x => x.Id);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void ThereAreDuplicates_WhenSourceIsEmpty_ShouldReturnFalse()
    {
        // Arrange
        IEnumerable<Item> source = [];

        // Act
        var result = source.ThereAreDuplicates(x => x.Id);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void ThereAreDuplicates_WhenKeysAreUnique_ShouldReturnFalse()
    {
        // Arrange
        IEnumerable<Item> source = [new(1, "A"), new(2, "A")];

        // Act
        var result = source.ThereAreDuplicates(x => x.Id);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void ThereAreDuplicates_WhenKeysRepeat_ShouldReturnTrue()
    {
        // Arrange
        IEnumerable<Item> source = [new(1, "A"), new(2, "A")];

        // Act
        var result = source.ThereAreDuplicates(x => x.Name);

        // Assert
        Assert.True(result);
    }
}
