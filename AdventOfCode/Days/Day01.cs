namespace AdventOfCode.Days;

[AocExpected("43117448", "9623400")]
public sealed class Day01() : TextDay(SolvePart1, SolvePart2)
{
    // https://adventofcode.com/2026/day/1
    public static string SolvePart1(string input)
    {
        var lines = ReadLines(input);
        var numbers = GetNumbersFromLines(lines);

        numbers.Sort();

        var distinctNumbers = numbers.Distinct();
        var answer = 0;

        var numbersAndCounts = new Dictionary<int, int>();

        foreach (var number in distinctNumbers)
        {
            var count = numbers.Count(n => n == number);
            numbersAndCounts[number] = count;
        }

        var ourNumbers = numbersAndCounts.OrderByDescending(kvp => kvp.Value).Take(3).Select(kvp => kvp.Key);

        answer = ourNumbers.Aggregate(1, (total, next) => total * next);

        return answer.ToString();
    }

    public static string SolvePart2(string input)
    {
        var lines = ReadLines(input);
        var numbers = GetNumbersFromLines(lines);

        numbers.Sort();

        var distinctNumbers = numbers.Distinct();
        var answer = 0;

        var numbersAndCounts = new Dictionary<int, int>();

        foreach (var number in distinctNumbers)
        {
            var count = numbers.Count(n => n == number);
            numbersAndCounts[number] = count;
        }

        var ourNumbers = numbersAndCounts.OrderBy(kvp => kvp.Value).Take(3).Select(kvp => kvp.Key);

        answer = ourNumbers.Aggregate(1, (total, next) => total * next);

        return answer.ToString();
    }

    private static string[] ReadLines(string input) =>
        input.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);

    private static List<int> GetNumbersFromLines(string[] lines)
    {
        var numbers = new List<int>();
        foreach (var line in lines)
        {
            if (!int.TryParse(line, out var number))
            {
                continue;
            }
            numbers.Add(number);
        }
        return numbers;
    }
}
