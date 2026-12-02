namespace AdventOfCode.Days;

[AocExpected("", "")]
public sealed class Day02() : TextDay(SolvePart1, SolvePart2)
{
    /*
        The waypoints appear in a repeating pattern of six colors:
        red (r), orange (o), yellow (y), green (g), blue (b), and violet (v).
        The robot starts at a red waypoint.

        The robot has a program (your puzzle input) which tells it which color
        of waypoint to go to next. The robot always goes to the very next waypoint
        of the indicated color. So, if the robot were at a red waypoint, an
        instruction of o would cause it to travel a distance of 1 (to the waypoint
        directly in front of it), while an instruction of r would cause it to
        travel a distance of 6 before it found the next red waypoint.
    */

    // https://adventofcode.com/2026/day/2
    public static string SolvePart1(string input)
    {
        var distance = StepsFromProgram(input.Trim());
        return distance.ToString();
    }

    private static int StepsFromProgram(string program)
    {
        var routeProgress = new RouteProgress(pattern, 0);

        foreach (var step in program)
        {
            routeProgress = FindNextStop(routeProgress.Route, routeProgress.CurrentPosition + 1, step);
        }

        return routeProgress.CurrentPosition;
    }

    /*
        The Elves would just give the robot a longer program, but some of the keys
        on their keyboard are broken, so they can't type the letters they need.
        The only thing they can do is rearrange the colors in the existing program.

        However, they do know a trick for making the robot travel long distances.
        Whenever the robot is about to move, it should always get the instruction
        that would cause it to move the furthest. So, if the robot is at an orange
        waypoint, it would be best if the robot's next instruction were o
        (for distance 6); if there aren't any o instructions left, the next-best
        instruction would be r (for distance 5), and so on.

        So, your job is to rearrange the colors in the robot's program so that
        each color causes the robot to move as far as possible.
    */
    public static string SolvePart2(string input) => string.Empty;

    private const string pattern = "roygbv";

    private static string AddPattern(string input) => input + pattern;

    private static RouteProgress FindNextStop(string input, int startIndex, char stop)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(startIndex);

        if (startIndex >= input.Length)
        {
            input = AddPattern(input);
        }

        var stopIndex = input.IndexOf(stop, startIndex);

        while (stopIndex == -1)
        {
            try
            {
                input = AddPattern(input);
                stopIndex = input.IndexOf(stop, startIndex);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                Console.WriteLine($"{nameof(startIndex)}: {startIndex}");
                Console.WriteLine($"{nameof(stopIndex)}: {stopIndex}");
                Console.WriteLine($"{nameof(input)}: {input}");
                Console.WriteLine($"{nameof(stop)}: {stop}");
                throw;
            }
        }

        return new(input, stopIndex);
    }

    internal record RouteProgress(string Route, int CurrentPosition);
}
