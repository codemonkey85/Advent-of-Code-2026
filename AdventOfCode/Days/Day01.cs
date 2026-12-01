namespace AdventOfCode.Days;

[AocExpected("", "")]
public sealed class Day01() : TextDay(SolvePart1, SolvePart2)
{
    // https://adventofcode.com/2026/day/1
    public static string SolvePart1(string input)
    {
        var lines = ReadLines(input);
        return string.Empty;
    }

    public static string SolvePart2(string input)
    {
        var lines = ReadLines(input);
        return string.Empty;
    }

    private static string[] ReadLines(string input) =>
        input.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
}
