namespace AdventOfCode.Days;

[AocExpected("real line 1", "real line 2")]
public sealed class Day01() : TextDay(SolvePart1, SolvePart2)
{
    // Smoke-test logic for the scaffold. Replace it when the puzzle is released.
    public static string SolvePart1(string input) =>
        ReadLines(input).First();

    public static string SolvePart2(string input) =>
        ReadLines(input).Last();

    private static string[] ReadLines(string input) =>
        input.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
}
