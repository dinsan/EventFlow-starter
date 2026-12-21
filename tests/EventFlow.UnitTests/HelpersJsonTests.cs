using Utils;

namespace EventFlow.UnitTests;

public class HelpersJsonTests
{
    [Theory]
    [InlineData("Alice", 30)]
    [InlineData("Bob", 25)]
    [InlineData("Charlie", 35)]
    public void FindAgeByName_returns_expected_age(string name, int expectedAge)
    {
        var helpersJson = new HelpersJson();

        Assert.Equal(expectedAge, helpersJson.finAgeByName(name));
    }

    [Fact]
    public void FindAgeByName_throws_for_unknown_name()
    {
        var helpersJson = new HelpersJson();

        Assert.Throws<ArgumentException>(() => helpersJson.finAgeByName("Unknown"));
    }
}
