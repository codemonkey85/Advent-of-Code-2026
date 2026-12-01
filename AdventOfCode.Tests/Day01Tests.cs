namespace AdventOfCode.Tests;

public sealed class Day01Tests
{
    [Fact]
    public void Scaffold_solves_inline_input()
    {
        const string sample = """
            test line 1
            test line 2
            """;

        Assert.Equal("test line 1", Day01.SolvePart1(sample));
        Assert.Equal("test line 2", Day01.SolvePart2(sample));
    }
}
