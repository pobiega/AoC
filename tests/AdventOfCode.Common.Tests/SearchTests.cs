namespace AdventOfCode.Common.Tests;

/// <summary>Generic searches: nodes can be anything hashable, neighbours come from a function.</summary>
public class SearchTests
{
    // A small directed graph: a → b → d, a → c → d, d → e
    private static readonly Dictionary<string, string[]> Graph = new()
    {
        ["a"] = ["b", "c"],
        ["b"] = ["d"],
        ["c"] = ["d"],
        ["d"] = ["e"],
        ["e"] = [],
    };

    private static IEnumerable<string> Next(string node) => Graph[node];

    [Fact]
    public void Bfs_finds_the_shortest_path()
    {
        var result = Search.Bfs("a", Next, n => n == "e");

        Assert.NotNull(result);
        Assert.Equal(3, result.Cost);
        Assert.Equal(["a", "b", "d", "e"], result.Path);
        Assert.Equal("e", result.End);
    }

    [Fact]
    public void Bfs_returns_null_when_the_goal_is_unreachable()
    {
        Assert.Null(Search.Bfs("e", Next, n => n == "a"));
    }

    [Fact]
    public void Bfs_from_several_starts_uses_the_closest()
    {
        var result = Search.Bfs(["a", "d"], Next, n => n == "e");

        Assert.Equal(1, result!.Cost);
        Assert.Equal("d", result.Path[0]);
    }

    [Fact]
    public void BfsDistances_gives_steps_to_every_reachable_node()
    {
        var dist = Search.BfsDistances("a", Next);

        Assert.Equal(0, dist["a"]);
        Assert.Equal(2, dist["d"]);
        Assert.Equal(3, dist["e"]);
    }

    [Fact]
    public void Reachable_is_a_generic_flood_fill()
    {
        Assert.Equal(["c", "d", "e"], Search.Reachable("c", Next).Order());
    }

    [Fact]
    public void Dfs_visits_each_node_once_depth_first()
    {
        Assert.Equal(["a", "b", "d", "e", "c"], Search.Dfs("a", Next));
    }

    [Fact]
    public void AllPaths_enumerates_every_simple_path()
    {
        var paths = Search.AllPaths("a", Next, n => n == "e").ToList();

        Assert.Equal(2, paths.Count);
        Assert.Contains(paths, p => p.SequenceEqual(["a", "c", "d", "e"]));
    }

    [Fact]
    public void AllPaths_never_revisits_a_node()
    {
        // Every self-avoiding path from corner to corner of an open 3x3 grid.
        var grid = new Grid<char>(3, 3, '.');

        var count = Search.AllPaths(Point.Zero, grid.Moves(_ => true), p => p == new Point(2, 2)).Count();

        Assert.Equal(12, count);
    }

    [Fact]
    public void AllPaths_longest_path()
    {
        var longest = Search.AllPaths("a", Next, n => n == "e").Max(p => p.Count - 1);

        Assert.Equal(3, longest);
    }

    // Weighted graph: neighbours are (node, cost) pairs.
    private static readonly Dictionary<char, (char, int)[]> Roads = new()
    {
        ['A'] = [('B', 7), ('C', 2)],
        ['B'] = [('D', 1)],
        ['C'] = [('B', 3), ('D', 8)],
        ['D'] = [],
    };

    [Fact]
    public void Dijkstra_finds_the_cheapest_path()
    {
        var result = Search.Dijkstra('A', n => Roads[n], n => n == 'D');

        Assert.Equal(6, result!.Cost);
        Assert.Equal(['A', 'C', 'B', 'D'], result.Path);
    }

    [Fact]
    public void DijkstraDistances_gives_the_cheapest_cost_to_every_node()
    {
        var dist = Search.DijkstraDistances('A', n => Roads[n]);

        Assert.Equal(5, dist['B']);
        Assert.Equal(6, dist['D']);
    }

    [Fact]
    public void AStar_with_a_heuristic_finds_the_same_optimum()
    {
        // Heuristic: straight-line steps left to the goal, never more than the real cost.
        var goal = new Point(5, 5);

        var result = Search.AStar(
            Point.Zero,
            p => p.Neighbors4().Select(n => (n, 1)),
            p => p == goal,
            p => p.ManhattanDistance(goal));

        Assert.Equal(10, result!.Cost);
    }

    [Fact]
    public void Searching_over_a_state_record()
    {
        // State = position + facing. Moving forward costs 1, turning costs 1000.
        var maze = new PuzzleInput("""
            #####
            #..E#
            #.#.#
            #S..#
            #####
            """).ToGrid();

        var result = Search.Dijkstra(
            new Reindeer(maze.Find('S'), Point.Right),
            r => new[]
                {
                    (r with { Pos = r.Pos + r.Dir }, 1),
                    (r with { Dir = r.Dir.TurnLeft() }, 1000),
                    (r with { Dir = r.Dir.TurnRight() }, 1000),
                }
                .Where(x => maze[x.Item1.Pos] != '#'),
            r => maze[r.Pos] == 'E');

        Assert.Equal(1004, result!.Cost);
    }

    private readonly record struct Reindeer(Point Pos, Point Dir);
}
