namespace AdventOfCode.Tests;

public sealed class Day01Tests
{
    [Fact]
    public void Scaffold_solves_inline_input()
    {
        const string sample = """
            
            """;

        Assert.Equal("", Day01.SolvePart1(sample));
        Assert.Equal("", Day01.SolvePart2(sample));
    }
}
