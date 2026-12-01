# Advent of Code 2026

[![CI](https://github.com/codemonkey85/Advent-of-Code-2026/actions/workflows/ci.yml/badge.svg)](https://github.com/codemonkey85/Advent-of-Code-2026/actions/workflows/ci.yml)

Based on [AoCTemplate](https://github.com/eduherminio/AdventOfCode.Template) by [eduherminio](https://github.com/eduherminio).

Puzzles: https://adventofcode.com/2026

The repository has scaffolds for Days 1–12. Puzzle solutions are written without AI assistance. See [AGENTS.md](AGENTS.md) for the repository policy.

## Run puzzles

Install the .NET 11 SDK specified in `global.json`. Save your personal puzzle inputs as `AdventOfCode/Inputs/01.txt`, `AdventOfCode/Inputs/02.txt`, and so on. Create the directory if needed. Git ignores it, so a fresh clone won't contain your input files. The build copies existing inputs to its output directory.

Run these commands from the repository root.

```console
dotnet run --project AdventOfCode                # Highest-numbered day with an input file
dotnet run --project AdventOfCode -- 1           # Day 1
dotnet run --project AdventOfCode -- 1 2         # Specific days
dotnet run --project AdventOfCode -- all         # All days with input files
dotnet run --project AdventOfCode -- --plain 1   # Plain text, no live display
```

An empty placeholder still counts as an input file when selecting days. Pass a day number to run just that day while later placeholders are present. Plain output is automatic when standard input or output is redirected.

## Solve and test a day

1. Implement the puzzle in the corresponding `DayXX` class under `AdventOfCode/Days`.
2. Update the corresponding `DayXXTests` class in `AdventOfCode.Tests` with the puzzle's sample input and expected answers.
3. Record verified personal answers with the `[AocExpected]` attribute on the day class. An omitted or `null` answer generates no test for that part. An explicit empty string generates a test that expects an empty answer.

The test project uses xUnit v3 (`xunit.v3.mtp-off`) with VSTest for `dotnet test` and Visual Studio Test Explorer.

```console
dotnet test AdventOfCode.slnx --filter "Category!=RealInput"
dotnet test AdventOfCode.slnx --filter "Category=RealInput"
```

The first command uses the same filter as CI and needs no personal inputs. The second runs only the generated personal-answer tests and needs the matching input files. Run `dotnet test AdventOfCode.slnx` without a filter to run both sets.
