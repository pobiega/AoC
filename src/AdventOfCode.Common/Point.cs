namespace AdventOfCode.Common;

/// <summary>A 2D integer point/vector. Y grows downwards, matching how puzzle grids are printed.</summary>
public readonly record struct Point(int X, int Y)
{
    public static readonly Point Zero = new(0, 0);
    public static readonly Point Up = new(0, -1);
    public static readonly Point Down = new(0, 1);
    public static readonly Point Left = new(-1, 0);
    public static readonly Point Right = new(1, 0);

    /// <summary>Up, Right, Down, Left (clockwise).</summary>
    public static readonly Point[] Directions4 = [Up, Right, Down, Left];

    /// <summary>All eight neighbours, clockwise starting with Up.</summary>
    public static readonly Point[] Directions8 =
        [Up, new(1, -1), Right, new(1, 1), Down, new(-1, 1), Left, new(-1, -1)];

    public static Point operator +(Point a, Point b) => new(a.X + b.X, a.Y + b.Y);
    public static Point operator -(Point a, Point b) => new(a.X - b.X, a.Y - b.Y);
    public static Point operator -(Point a) => new(-a.X, -a.Y);
    public static Point operator *(Point a, int k) => new(a.X * k, a.Y * k);
    public static Point operator *(int k, Point a) => new(a.X * k, a.Y * k);

    /// <summary>Rotates 90° clockwise (as seen on screen): Up → Right.</summary>
    public Point TurnRight() => new(-Y, X);

    /// <summary>Rotates 90° counter-clockwise (as seen on screen): Up → Left.</summary>
    public Point TurnLeft() => new(Y, -X);

    public int ManhattanLength => Math.Abs(X) + Math.Abs(Y);
    public int ManhattanDistance(Point other) => (this - other).ManhattanLength;

    public IEnumerable<Point> Neighbors4()
    {
        var self = this;
        return Directions4.Select(d => self + d);
    }

    public IEnumerable<Point> Neighbors8()
    {
        var self = this;
        return Directions8.Select(d => self + d);
    }

    public override string ToString() => $"({X},{Y})";
}
