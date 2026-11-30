namespace AdventOfCode.Common.Tests;

public class PointTests
{
    [Fact]
    public void Y_grows_downwards()
    {
        var p = new Point(2, 2);

        Assert.Equal(new Point(2, 1), p + Point.Up);
        Assert.Equal(new Point(2, 3), p + Point.Down);
    }

    [Fact]
    public void Points_support_vector_arithmetic()
    {
        var a = new Point(1, 2);
        var b = new Point(4, 6);

        Assert.Equal(new Point(3, 4), b - a);
        Assert.Equal(new Point(3, 6), a * 3);
        Assert.Equal(new Point(-1, -2), -a);
    }

    [Fact]
    public void Turning_right_goes_clockwise_on_screen()
    {
        var dir = Point.Up;

        dir = dir.TurnRight();
        Assert.Equal(Point.Right, dir);

        dir = dir.TurnRight();
        Assert.Equal(Point.Down, dir);

        Assert.Equal(Point.Right, dir.TurnLeft());
    }

    [Fact]
    public void Walking_a_guard_with_turns()
    {
        // Walk 2 steps, turn right, walk 3 steps.
        var pos = Point.Zero;
        var dir = Point.Up;

        pos += dir * 2;
        dir = dir.TurnRight();
        pos += dir * 3;

        Assert.Equal(new Point(3, -2), pos);
    }

    [Fact]
    public void Manhattan_distance()
    {
        Assert.Equal(7, new Point(1, 1).ManhattanDistance(new Point(4, -3)));
        Assert.Equal(7, new Point(-3, 4).ManhattanLength);
    }

    [Fact]
    public void Neighbors_ignore_grid_bounds()
    {
        Assert.Equal(4, Point.Zero.Neighbors4().Count());
        Assert.Equal(8, Point.Zero.Neighbors8().Count());
        Assert.Contains(new Point(-1, -1), Point.Zero.Neighbors8());
    }

    [Fact]
    public void Points_work_as_dictionary_keys()
    {
        var visited = new HashSet<Point> { new(1, 2) };

        Assert.Contains(new Point(1, 2), visited);
    }
}
