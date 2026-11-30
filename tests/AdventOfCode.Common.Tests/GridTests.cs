namespace AdventOfCode.Common.Tests;

public class GridTests
{
    private static Grid<char> Sample() => new PuzzleInput("""
        ....#
        .#..S
        #....
        """).ToGrid();

    [Fact]
    public void Index_by_x_y_or_point()
    {
        var grid = Sample();

        Assert.Equal('#', grid[4, 0]);
        Assert.Equal('#', grid[new Point(1, 1)]);
    }

    [Fact]
    public void Cells_can_be_changed()
    {
        var grid = Sample();

        grid[0, 0] = 'O';

        Assert.Equal('O', grid[Point.Zero]);
    }

    [Fact]
    public void Reading_outside_the_grid_throws_but_GetOrDefault_does_not()
    {
        var grid = Sample();

        Assert.Throws<IndexOutOfRangeException>(() => grid[5, 0]);
        Assert.Equal('?', grid.GetOrDefault(new Point(-1, 0), '?'));
        Assert.False(grid.TryGet(new Point(0, 3), out _));
    }

    [Fact]
    public void InBounds()
    {
        var grid = Sample();

        Assert.True(grid.InBounds(new Point(4, 2)));
        Assert.False(grid.InBounds(new Point(5, 2)));
    }

    [Fact]
    public void Find_and_FindAll()
    {
        var grid = Sample();

        Assert.Equal(new Point(4, 1), grid.Find('S'));
        Assert.Equal(3, grid.FindAll('#').Count());
        Assert.Throws<InvalidOperationException>(() => grid.Find('E'));
    }

    [Fact]
    public void Neighbors_stay_inside_the_grid()
    {
        var grid = Sample();

        Assert.Equal(2, grid.Neighbors4(Point.Zero).Count());
        Assert.Equal(3, grid.Neighbors8(Point.Zero).Count());
        Assert.Equal(8, grid.Neighbors8(new Point(2, 1)).Count());
    }

    [Fact]
    public void Counting_with_Cells()
    {
        // Count '.' cells that touch a '#' orthogonally.
        var grid = Sample();

        var count = grid.Cells.Count(c => c.Value == '.' && grid.Neighbors4(c.Pos).Any(n => grid[n] == '#'));

        Assert.Equal(5, count);
    }

    [Fact]
    public void Rows_and_columns()
    {
        var grid = Sample();

        Assert.Equal("#....", string.Concat(grid.Row(2)));
        Assert.Equal("..#", string.Concat(grid.Column(0)));
    }

    [Fact]
    public void Select_maps_every_cell()
    {
        var walls = Sample().Select(c => c == '#');

        Assert.True(walls[1, 1]);
        Assert.False(walls[0, 0]);
    }

    [Fact]
    public void Clone_is_independent()
    {
        var grid = Sample();
        var copy = grid.Clone();

        copy[0, 0] = 'X';

        Assert.Equal('.', grid[0, 0]);
    }

    [Fact]
    public void A_new_grid_can_be_filled_with_a_value()
    {
        var grid = new Grid<int>(3, 2, fill: -1);

        Assert.All(grid.Positions, p => Assert.Equal(-1, grid[p]));
    }

    [Fact]
    public void ToString_prints_the_grid()
    {
        var grid = new PuzzleInput("ab\ncd").ToGrid();

        Assert.Equal("ab\ncd\n", grid.ToString());
    }
}
