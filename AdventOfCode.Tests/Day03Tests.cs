namespace AdventOfCode.Tests;

public sealed class Day03Tests
{
    [Fact]
    public void Scaffold_solves_inline_input()
    {
        string[] oneSquareSamples =
        [
            """
            #...#
            .....
            .....
            .....
            #...#
            """,
            """
            .#..#
            .....
            .....
            .#..#
            .....
            """,
            """
            .....
            .....
            .##..
            .##..
            .....
            """,
            """
            #.###
            .##.#
            ##.##
            .#.#.
            .##.#
            """
        ];

        string[] twoSquareSamples =
        [
            """
            #..#
            .##.
            .##.
            #..#
            """,
            """
            #...#
            .....
            ..#.#
            .....
            #.#.#
            """,
            """
            #...#..
            .......
            ..#...#
            .......
            #...#..
            .......
            ..#...#
            """,
            """
            .##..
            .##.#
            .....
            #.##.
            ..##.
            """
        ];

        const string fiveSquareSample = """
                                        #.#.#
                                        .....
                                        #.#.#
                                        .....
                                        #.#.#
                                        """;

        const string thirtySquareSample = """
                                          #####
                                          #####
                                          #####
                                          #####
                                          #####
                                          """;

        foreach (var sample in oneSquareSamples)
        {
            Assert.Equal("1", Day03.SolvePart1(sample));
        }

        foreach (var sample in twoSquareSamples)
        {
            Assert.Equal("2", Day03.SolvePart1(sample));
        }

        Assert.Equal("5", Day03.SolvePart1(fiveSquareSample));
        Assert.Equal("30", Day03.SolvePart1(thirtySquareSample));
    }
}
