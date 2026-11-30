namespace AdventOfCode.Common;

/// <summary>
/// Path finding and flood fill on a <see cref="Grid{T}"/>, moving between orthogonal neighbours
/// (or all eight with <c>diagonal: true</c>). For searches whose state is more than a position
/// (direction, keys held, …) use <see cref="Search"/> directly with <see cref="Grid{T}.Neighbors4"/>.
/// </summary>
public static class GridSearch
{
    /// <summary>Shortest path through cells where <paramref name="passable"/> is true, or null.</summary>
    /// <example><c>grid.Bfs(start, end, c =&gt; c != '#')?.Cost</c></example>
    public static SearchResult<Point>? Bfs<T>(this Grid<T> grid, Point start, Point goal, Func<T, bool> passable,
        bool diagonal = false) =>
        Search.Bfs(start, Moves(grid, passable, diagonal), p => p == goal);

    /// <summary>Steps from <paramref name="start"/> to every reachable passable cell.</summary>
    public static Dictionary<Point, int> BfsDistances<T>(this Grid<T> grid, Point start, Func<T, bool> passable,
        bool diagonal = false) =>
        Search.BfsDistances(start, Moves(grid, passable, diagonal));

    /// <summary>
    /// Cheapest path where entering a cell costs <paramref name="enterCost"/> of its value (null = wall), or null.
    /// Uses A* with a Manhattan heuristic, so every cost must be at least 1.
    /// </summary>
    /// <example><c>grid.AStar(Point.Zero, end, c =&gt; c - '0')</c></example>
    public static SearchResult<Point>? AStar<T>(this Grid<T> grid, Point start, Point goal, Func<T, int?> enterCost)
    {
        return Search.AStar(start, Neighbors, p => p == goal, p => p.ManhattanDistance(goal));

        IEnumerable<(Point, int)> Neighbors(Point p)
        {
            foreach (var n in grid.Neighbors4(p))
            {
                if (enterCost(grid[n]) is not { } c)
                    continue;
                if (c < 1)
                    throw new InvalidOperationException(
                        $"Cost {c} at {n}: grid A* needs costs >= 1. Use Search.Dijkstra for zero costs.");
                yield return (n, c);
            }
        }
    }

    /// <summary>Cheapest path where entering a cell costs <paramref name="enterCost"/> (null = wall); costs may be 0.</summary>
    public static SearchResult<Point>? Dijkstra<T>(this Grid<T> grid, Point start, Point goal, Func<T, int?> enterCost,
        bool diagonal = false) =>
        Search.Dijkstra(start, WeightedMoves(grid, enterCost, diagonal), p => p == goal);

    /// <summary>Cheapest cost from <paramref name="start"/> to every reachable cell (null = wall).</summary>
    public static Dictionary<Point, int> DijkstraDistances<T>(this Grid<T> grid, Point start, Func<T, int?> enterCost,
        bool diagonal = false) =>
        Search.DijkstraDistances(start, WeightedMoves(grid, enterCost, diagonal));

    /// <summary>The connected region around <paramref name="start"/> of cells where <paramref name="include"/> is true.</summary>
    public static HashSet<Point> FloodFill<T>(this Grid<T> grid, Point start, Func<T, bool> include, bool diagonal = false) =>
        include(grid[start]) ? Search.Reachable(start, Moves(grid, include, diagonal)) : [];

    /// <summary>The connected region of cells with the same value as <paramref name="start"/>.</summary>
    public static HashSet<Point> FloodFill<T>(this Grid<T> grid, Point start, bool diagonal = false)
    {
        var value = grid[start];
        return grid.FloodFill(start, v => EqualityComparer<T>.Default.Equals(v, value), diagonal);
    }

    /// <summary>Splits the grid into connected regions of equal values (e.g. garden plots).</summary>
    public static List<(T Value, HashSet<Point> Cells)> Regions<T>(this Grid<T> grid, bool diagonal = false)
    {
        var regions = new List<(T, HashSet<Point>)>();
        var seen = new HashSet<Point>();
        foreach (var p in grid.Positions)
        {
            if (seen.Contains(p))
                continue;
            var region = grid.FloodFill(p, diagonal);
            seen.UnionWith(region);
            regions.Add((grid[p], region));
        }
        return regions;
    }

    /// <summary>Neighbour function for <see cref="Search"/>: in-bounds neighbours whose value is passable.</summary>
    public static Func<Point, IEnumerable<Point>> Moves<T>(this Grid<T> grid, Func<T, bool> passable, bool diagonal = false) =>
        p => (diagonal ? grid.Neighbors8(p) : grid.Neighbors4(p)).Where(n => passable(grid[n]));

    private static Func<Point, IEnumerable<(Point, int)>> WeightedMoves<T>(Grid<T> grid, Func<T, int?> enterCost, bool diagonal) =>
        p => (diagonal ? grid.Neighbors8(p) : grid.Neighbors4(p))
            .Select(n => (n, enterCost(grid[n])))
            .Where(x => x.Item2.HasValue)
            .Select(x => (x.n, x.Item2!.Value));
}
