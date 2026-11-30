using System.Text;

namespace AdventOfCode.Common;

/// <summary>A mutable, rectangular 2D grid indexed by (x, y) with (0, 0) top-left.</summary>
public sealed class Grid<T>
{
    private readonly T[] _cells;

    public Grid(int width, int height, T fill = default!)
    {
        Width = width;
        Height = height;
        _cells = new T[width * height];
        if (!EqualityComparer<T>.Default.Equals(fill, default!))
            Array.Fill(_cells, fill);
    }

    private Grid(int width, int height, T[] cells)
    {
        Width = width;
        Height = height;
        _cells = cells;
    }

    public int Width { get; }
    public int Height { get; }

    public T this[int x, int y]
    {
        get => _cells[Index(x, y)];
        set => _cells[Index(x, y)] = value;
    }

    public T this[Point p]
    {
        get => this[p.X, p.Y];
        set => this[p.X, p.Y] = value;
    }

    public bool InBounds(Point p) => InBounds(p.X, p.Y);
    public bool InBounds(int x, int y) => x >= 0 && x < Width && y >= 0 && y < Height;

    /// <summary>The value at <paramref name="p"/>, or <paramref name="fallback"/> when outside the grid.</summary>
    public T GetOrDefault(Point p, T fallback = default!) => InBounds(p) ? this[p] : fallback;

    public bool TryGet(Point p, out T value)
    {
        var ok = InBounds(p);
        value = ok ? this[p] : default!;
        return ok;
    }

    /// <summary>Every position, row by row.</summary>
    public IEnumerable<Point> Positions
    {
        get
        {
            for (var y = 0; y < Height; y++)
            for (var x = 0; x < Width; x++)
                yield return new Point(x, y);
        }
    }

    /// <summary>Every (position, value) pair, row by row.</summary>
    public IEnumerable<(Point Pos, T Value)> Cells => Positions.Select(p => (p, this[p]));

    public Point Find(T value) =>
        FindAll(value).Select(p => (Point?)p).FirstOrDefault()
        ?? throw new InvalidOperationException($"'{value}' not found in grid.");

    public IEnumerable<Point> FindAll(T value) =>
        Positions.Where(p => EqualityComparer<T>.Default.Equals(this[p], value));

    public IEnumerable<Point> FindAll(Func<T, bool> predicate) => Positions.Where(p => predicate(this[p]));

    /// <summary>The up-to-4 orthogonal neighbours that lie inside the grid.</summary>
    public IEnumerable<Point> Neighbors4(Point p) => p.Neighbors4().Where(InBounds);

    /// <summary>The up-to-8 neighbours (including diagonals) that lie inside the grid.</summary>
    public IEnumerable<Point> Neighbors8(Point p) => p.Neighbors8().Where(InBounds);

    public IEnumerable<T> Row(int y) => Enumerable.Range(0, Width).Select(x => this[x, y]);
    public IEnumerable<T> Column(int x) => Enumerable.Range(0, Height).Select(y => this[x, y]);

    public Grid<TOut> Select<TOut>(Func<T, TOut> map) => new(Width, Height, Array.ConvertAll(_cells, c => map(c)));

    public Grid<T> Clone() => new(Width, Height, (T[])_cells.Clone());

    public override string ToString()
    {
        var sb = new StringBuilder();
        for (var y = 0; y < Height; y++)
        {
            foreach (var cell in Row(y))
                sb.Append(cell);
            sb.Append('\n');
        }
        return sb.ToString();
    }

    private int Index(int x, int y)
    {
        if (!InBounds(x, y))
            throw new IndexOutOfRangeException($"({x},{y}) is outside the {Width}x{Height} grid.");
        return (y * Width) + x;
    }

    internal static Grid<T> FromLines(IReadOnlyList<string> lines, Func<char, T> map)
    {
        var height = lines.Count;
        var width = height == 0 ? 0 : lines.Max(l => l.Length);
        var grid = new Grid<T>(width, height);
        for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++)
            grid[x, y] = map(x < lines[y].Length ? lines[y][x] : ' ');
        return grid;
    }
}
