namespace AdventOfCode.Common;

/// <summary>
/// Base class for a day's solution. Name the class <c>DayNN</c> (e.g. <c>Day01</c>) and the
/// <see cref="Runner"/> finds it. Return any value (int, long, string, …); <c>null</c> means "not solved yet".
/// </summary>
public abstract class Solution
{
    public virtual object? Part1(PuzzleInput input) => null;

    public virtual object? Part2(PuzzleInput input) => null;
}
