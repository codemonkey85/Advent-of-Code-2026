namespace AdventOfCode.Days;

[AocExpected("", "")]
public sealed class Day03() : TextDay(SolvePart1, SolvePart2)
{
    private const char tree = '#';
    //private const char ground = '.';

    /*
        The map is a grid where each position either contains a
        tree (#) or just ground (.). Your job is to count the
        number of times that four trees occur exactly at the
        four corners of a grid-aligned square.
    */
    // https://adventofcode.com/2026/day/3
    public static string SolvePart1(string input)
    {
        input = """
            #.###
            .##.#
            ##.##
            .#.#.
            .##.#
            """;

        var map = ReadLines(input);

        var width = map.First().Length;
        var height = map.Length;

        var numTrees = 0;

        for (var y = 0; y < height; y++)
        {
            var line = map[y];
            for (var x = 0; x < width; x++)
            {
                var topLeft = new Coordinate(x, y);
                if (!IsCoordinateTree(map, topLeft))
                {
                    continue;
                }

                if (x + 1 >= width)
                {
                    continue;
                }

                var topRight = new Coordinate(-1, y);
                var topRightCol = -1;
                var next = x;
                do
                {
                    topRightCol = line.IndexOf(tree, next + 1);
                    if (topRightCol == -1)
                    {
                        next++;
                        continue;
                    }

                    topRight = topRight with { X = topRightCol };
                    if (!IsCoordinateTree(map, topRight))
                    {
                        continue;
                    }
                }
                while (topRightCol == -1 && next < width);

                if (topRightCol == -1)
                {
                    continue;
                }

                var length = topRight.X - topLeft.X;

                if (y + length >= height)
                {
                    continue;
                }

                if (x + length >= width)
                {
                    continue;
                }

                var bottomLeft = new Coordinate(x, y + length);
                var bottomRight = new Coordinate(x + length, y + length);

                var possibleSquare = new PossibleSquareCoordinates(topLeft, topRight, bottomLeft, bottomRight);
                if (AreCoordinatesSquare(map, possibleSquare))
                {
                    Console.WriteLine($"Square found at {possibleSquare}");
                    numTrees++;
                }
            }
        }

        return numTrees.ToString();
    }

    public static string SolvePart2(string input) => string.Empty;


    private static string[] ReadLines(string input) =>
        input.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);

    private static bool AreCoordinatesSquare(string[] map, PossibleSquareCoordinates coordinates) =>
        coordinates.AsEnumerable().All(c => IsCoordinateTree(map, c)) && coordinates.AreAllEqualLength();

    private static bool IsCoordinateTree(string[] map, Coordinate coordinate)
    {
        var (x, y) = coordinate;

        if (y < 0 || y >= map.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(coordinate));
        }

        var line = map[y];

        if (x < 0 || x >= line.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(coordinate));
        }

        var isTree = line[x] == tree;

        if (isTree)
        {
            Console.WriteLine($"Tree found at {coordinate}");
        }

        return isTree;
    }

    private record Coordinate(int X, int Y);

    private record PossibleSquareCoordinates(Coordinate TL, Coordinate TR, Coordinate BL, Coordinate BR)
    {
        public Coordinate[] AsEnumerable() => [TL, TR, BL, BR];

        public bool AreAllEqualLength()
        {
            var topLength = TR.X - TL.X;
            var bottomLength = BR.X - BL.X;
            var leftLength = BL.Y - TL.Y;
            var rightLength = BR.Y - TR.Y;

            return topLength == bottomLength && topLength == leftLength && topLength == rightLength;
        }
    }
}
