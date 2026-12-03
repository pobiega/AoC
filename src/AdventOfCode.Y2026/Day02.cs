namespace AdventOfCode.Y2026;

public sealed class Day02 : Solution
{
    private const string Waypoints = "roygbv";

    public override object Part1(PuzzleInput input)
    {
        var result = 0L;
        var current = Waypoints[0];
        foreach (var next in input.Text)
        {
            result += GetDistance(current, next);
            current = next;
        }
        return result;
    }

    private int GetDistance(char current, char next)
    {
        var currentIndex = Waypoints.IndexOf(current);
        var nextIndex = Waypoints.IndexOf(next);

        if (nextIndex == currentIndex)
            return Waypoints.Length;

        if (nextIndex < currentIndex)
        {
            return Waypoints.Length - currentIndex + nextIndex;
        }

        return nextIndex - currentIndex;
    }

    public override object Part2(PuzzleInput input)
    {
        const string part2Waypoints = "rvbgyo";
        
        var histo = input.Text
            .ToCharArray()
            .GroupBy(x => x)
            .ToDictionary(x => x.Key, x => x.Count());

        var result = 0L;
        var current = part2Waypoints[0];
        
        foreach (var ch in part2Waypoints)
        {
            int count = 0;
            histo.TryGetValue(ch, out count);

            while (count > 0)
            {
                var distance = GetDistance(current, ch);
                
                result += distance;
                current = ch;
                histo[ch] -= 1;
                count--;
            }
        }

        return result;
    }
}
