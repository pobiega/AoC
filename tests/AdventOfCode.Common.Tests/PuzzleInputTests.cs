namespace AdventOfCode.Common.Tests;

public class PuzzleInputTests
{
    [Fact]
    public void Text_is_the_whole_input_without_trailing_newlines()
    {
        var input = new PuzzleInput("hello\nworld\n\n");

        Assert.Equal("hello\nworld", input.Text);
    }

    [Fact]
    public void Windows_line_endings_are_normalised()
    {
        var input = new PuzzleInput("a\r\nb\r\n");

        Assert.Equal(["a", "b"], input.Lines);
    }

    [Fact]
    public void Leading_whitespace_is_kept()
    {
        // Some puzzles (e.g. stacks of crates) depend on leading spaces.
        var input = new PuzzleInput("    [D]\n[N] [C]\n");

        Assert.Equal("    [D]", input.Lines[0]);
    }

    [Fact]
    public void Lines_splits_on_newlines()
    {
        var input = new PuzzleInput("3   4\n4   3\n2   5\n");

        var pairs = input.Lines.Select(l => l.Split(' ', StringSplitOptions.RemoveEmptyEntries)).ToList();

        Assert.Equal(3, pairs.Count);
        Assert.Equal(["2", "5"], pairs[2]);
    }

    [Fact]
    public void Chunks_split_on_blank_lines_and_can_be_read_like_any_input()
    {
        // Typical "rules, blank line, updates" input.
        var input = new PuzzleInput("""
            47|53
            97|13

            75,47,61
            97,61,53
            """);

        var rules = input.Chunks[0];
        var updates = input.Chunks[1];

        Assert.Equal(2, input.Chunks.Count);
        Assert.Equal(["47|53", "97|13"], rules.Lines);
        Assert.Equal([75, 47, 61], updates.IntsPerLine()[0]);
    }

    [Fact]
    public void Ints_finds_every_number_including_negatives()
    {
        var input = new PuzzleInput("p=0,4 v=3,-3\np=6,3 v=-1,-3");

        Assert.Equal([0, 4, 3, -3, 6, 3, -1, -3], input.Ints());
    }

    [Fact]
    public void A_dash_between_digits_is_a_separator_not_a_sign()
    {
        var input = new PuzzleInput("2-4,6-8");

        Assert.Equal([2, 4, 6, 8], input.Ints());
    }

    [Fact]
    public void Longs_handles_numbers_too_big_for_int()
    {
        var input = new PuzzleInput("190: 10 19\n21037: 9 7 18 13\n3267000000000: 81 40 27");

        Assert.Equal(3267000000000L, input.Longs()[^4]);
    }

    [Fact]
    public void AsNumbers_parses_one_long_per_line()
    {
        var input = new PuzzleInput("199\n-200\n+208\n3000000000\n");

        Assert.Equal(3_000_000_207L, input.AsNumbers().Sum());
    }

    [Fact]
    public void AsNumbers_can_parse_any_number_type()
    {
        var input = new PuzzleInput("1.5\n2.25");

        Assert.Equal([1, 2], new PuzzleInput("1\n2").AsNumbers<int>());
        Assert.Equal(3.75, input.AsNumbers<double>().Sum()); // '.' decimals regardless of locale
    }

    [Fact]
    public void AsNumbers_on_chunks_for_grouped_lists()
    {
        // Elves carrying calories, groups separated by blank lines: the biggest total.
        var input = new PuzzleInput("1000\n2000\n\n4000\n\n5000\n6000");

        Assert.Equal(11000, input.Chunks.Max(c => c.AsNumbers().Sum()));
    }

    [Fact]
    public void AsNumbers_reports_the_bad_line()
    {
        var input = new PuzzleInput("1\nx\n3");

        var e = Assert.Throws<FormatException>(() => input.AsNumbers());

        Assert.Contains("line 2", e.Message);
    }

    [Fact]
    public void ToGrid_gives_a_char_grid()
    {
        var input = new PuzzleInput("#.\n.S");

        var grid = input.ToGrid();

        Assert.Equal(2, grid.Width);
        Assert.Equal(2, grid.Height);
        Assert.Equal('S', grid[1, 1]);
    }

    [Fact]
    public void ToGrid_with_a_mapping_gives_a_typed_grid()
    {
        var input = new PuzzleInput("0123\n1234");

        var heights = input.ToGrid(c => c - '0');

        Assert.Equal(4, heights[3, 1]);
    }

    [Fact]
    public void ToGrid_returns_a_fresh_copy_each_time()
    {
        var input = new PuzzleInput("..");

        var grid = input.ToGrid();
        grid[0, 0] = '#';

        Assert.Equal('.', input.ToGrid()[0, 0]);
    }

    [Fact]
    public void Converts_implicitly_to_string()
    {
        string text = new PuzzleInput("mul(2,4)\n");

        Assert.Equal("mul(2,4)", text);
    }

    [Fact]
    public void IsSample_lets_a_solution_use_different_parameters_for_examples()
    {
        var sample = new PuzzleInput("...", "sample1", isSample: true);

        var size = sample.IsSample ? 7 : 71;

        Assert.Equal(7, size);
    }
}
