namespace AdventOfCode.Tests;

public sealed class Day02Tests
{
    [Fact]
    public void Scaffold_solves_inline_input()
    {
        const string sample = """
            obbvb
            """;

        Assert.Equal("16", Day02.SolvePart1(sample));
        Assert.Equal("", Day02.SolvePart2(sample));
    }
}
