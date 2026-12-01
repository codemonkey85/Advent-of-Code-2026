namespace AdventOfCode.Tests;

public sealed class Day01Tests
{
    [Fact]
    public void Scaffold_solves_inline_input()
    {
        const string sample = """
            57
            57
            55
            57
            76
            78
            57
            45
            43
            78
            43
            76
            43
            78
            57
            45
            57
            76
            43
            43
            76
            """;

        Assert.Equal("186276", Day01.SolvePart1(sample));
        Assert.Equal("193050", Day01.SolvePart2(sample));
    }
}
