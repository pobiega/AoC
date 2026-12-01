namespace AdventOfCode.Y2026;

public sealed class Day01 : Solution
{
    public override object? Part1(PuzzleInput input)
    {
        return input.AsNumbers()
            .GroupBy(x => x).OrderByDescending(x => x.Count())
            .Take(3)
            .Product(x => x.Key);
    }

    public override object? Part2(PuzzleInput input)
    {
        return input.AsNumbers()
            .GroupBy(x => x).OrderBy(x => x.Count())
            .Take(3)
            .Product(x => x.Key);
    }
}
