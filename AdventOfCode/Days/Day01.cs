namespace AdventOfCode.Days;

[AocExpected("43117448", "9623400")]
public sealed class Day01() : TextDay(SolvePart1, SolvePart2)
{
    // https://adventofcode.com/2026/day/1
    public static string SolvePart1(string input)
    {
        var lines = ReadLines(input);
        var numbers = GetNumbersFromLines(lines);
        var numbersAndCounts = GetNumbersAndCounts(numbers);
        var ourNumbers = numbersAndCounts.OrderByDescending(kvp => kvp.Value).Take(3).Select(kvp => kvp.Key);
        return MultiplyNumbers(ourNumbers).ToString();
    }

    public static string SolvePart2(string input)
    {
        var lines = ReadLines(input);
        var numbers = GetNumbersFromLines(lines);
        var numbersAndCounts = GetNumbersAndCounts(numbers);
        var ourNumbers = numbersAndCounts.OrderBy(kvp => kvp.Value).Take(3).Select(kvp => kvp.Key);
        return MultiplyNumbers(ourNumbers).ToString();
    }

    private static string[] ReadLines(string input) =>
        input.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);

    private static List<int> GetNumbersFromLines(string[] lines) =>
    [
        ..
        from line in lines
        let number = int.Parse(line)
        orderby number
        select number
    ];

    private static Dictionary<int, int> GetNumbersAndCounts(List<int> numbers) =>
        numbers.CountBy(n => n).ToDictionary();

    private static int MultiplyNumbers(IEnumerable<int> ourNumbers) =>
        ourNumbers.Aggregate(1, (total, next) => total * next);
}
