namespace AdventOfCode.Y2026;

public sealed class Day01 : Solution
{
    public override object? Part1(PuzzleInput input)
    {
        var grouped = input.Lines
            .Select(int.Parse)
            .GroupBy(x => x).OrderByDescending(x => x.Count());
        
        var topThree = grouped.Take(3);
        
        var product = topThree.Aggregate(1, (acc, x) => acc * x.Key);
        
        return product;
    }

    public override object? Part2(PuzzleInput input)
    {
        var grouped = input.Lines
            .Select(int.Parse)
            .GroupBy(x => x).OrderBy(x => x.Count());
        
        var topThree = grouped.Take(3);
        
        var product = topThree.Aggregate(1, (acc, x) => acc * x.Key);
        
        return product;
    }
}
