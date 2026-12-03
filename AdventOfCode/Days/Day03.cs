namespace AdventOfCode.Days;

[AocExpected("", "")]
public sealed class Day03() : TextDay(SolvePart1, SolvePart2)
{
    /*
        The map is a grid where each position either contains a
        tree (#) or just ground (.). Your job is to count the
        number of times that four trees occur exactly at the
        four corners of a grid-aligned square.
    */
    // https://adventofcode.com/2026/day/3
    public static string SolvePart1(string input)
    {
        var numTrees = 0;



        return numTrees.ToString();
    }

    public static string SolvePart2(string input) => string.Empty;

    private const char tree = '#';
    private const char ground = '.';
}
