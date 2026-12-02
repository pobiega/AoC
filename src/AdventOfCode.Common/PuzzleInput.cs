using System.Globalization;
using System.Numerics;
using System.Text.RegularExpressions;

namespace AdventOfCode.Common;

/// <summary>
/// Puzzle input (or a sample, or one chunk of either) with the common ways of reading it.
/// Line endings are normalized to \n and trailing newlines are removed; leading whitespace is kept.
/// </summary>
public sealed partial class PuzzleInput
{
    private string[]? _lines;
    private IReadOnlyList<PuzzleInput>? _chunks;

    public PuzzleInput(string text, string name = "input", bool isSample = false)
    {
        Text = text.Replace("\r\n", "\n").TrimEnd('\n');
        Name = name;
        IsSample = isSample;
    }

    /// <summary>"input", "sample1", "sample2", … (chunks get a ".N" suffix).</summary>
    public string Name { get; }

    /// <summary>True for example inputs – handy when a puzzle uses different parameters for the examples.</summary>
    public bool IsSample { get; }

    /// <summary>The whole input as one string.</summary>
    public string Text { get; }

    /// <summary>The input split into lines.</summary>
    public string[] Lines => _lines ??= Text.Length == 0 ? [] : Text.Split('\n');

    /// <summary>Blocks separated by blank lines, each a <see cref="PuzzleInput"/> of its own.</summary>
    public IReadOnlyList<PuzzleInput> Chunks => _chunks ??=
        BlankLineRegex().Split(Text)
            .Select((chunk, i) => new PuzzleInput(chunk, $"{Name}.{i + 1}", IsSample))
            .ToList();

    /// <summary>A new character grid (each call returns a fresh, mutable copy).</summary>
    public Grid<char> ToGrid() => Grid<char>.FromLines(Lines, c => c);

    /// <summary>A new grid with every character mapped, e.g. <c>ToGrid(c =&gt; c - '0')</c>.</summary>
    public Grid<T> ToGrid<T>(Func<char, T> map) => Grid<T>.FromLines(Lines, map);

    /// <summary>
    /// Parses each line as one number, e.g. <c>input.AsNumbers&lt;int&gt;().Sum()</c>.
    /// Uses the invariant culture, so decimals use '.' whatever the machine's locale.
    /// </summary>
    public T[] AsNumbers<T>() where T : INumber<T>
    {
        var lines = Lines;
        var numbers = new T[lines.Length];
        for (var i = 0; i < lines.Length; i++)
        {
            if (!T.TryParse(lines[i].Trim(), CultureInfo.InvariantCulture, out var n))
                throw new FormatException($"{Name} line {i + 1}: '{lines[i]}' is not a {typeof(T).Name}.");
            numbers[i] = n;
        }
        return numbers;
    }

    /// <summary>Parses each line as a <see cref="long"/>, e.g. <c>input.AsNumbers().Sum()</c>.</summary>
    public long[] AsNumbers() => AsNumbers<long>();

    /// <summary>Every integer in the text, including negative ones.</summary>
    public int[] Ints() => NumberRegex().Matches(Text).Select(m => int.Parse(m.Value)).ToArray();

    /// <summary>Every integer in the text as <see cref="long"/>, including negative ones.</summary>
    public long[] Longs() => NumberRegex().Matches(Text).Select(m => long.Parse(m.Value)).ToArray();

    /// <summary>The integers on each line.</summary>
    public int[][] IntsPerLine() =>
        Lines.Select(l => NumberRegex().Matches(l).Select(m => int.Parse(m.Value)).ToArray()).ToArray();

    public override string ToString() => Text;

    public static implicit operator string(PuzzleInput input) => input.Text;

    [GeneratedRegex(@"\n[ \t]*\n")]
    private static partial Regex BlankLineRegex();

    // A '-' counts as a sign only when it doesn't follow a letter or digit, so "2-4" gives 2 and 4.
    [GeneratedRegex(@"(?<![\w])-?\d+|\d+")]
    private static partial Regex NumberRegex();
}
