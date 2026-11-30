namespace AdventOfCode.Common.Tests;

/// <summary>Path finding and flood fill directly on a grid.</summary>
public class GridSearchTests
{
    private static readonly Grid<char> Maze = new PuzzleInput("""
        #######
        #S..#.#
        #.#.#.#
        #.#...#
        #...#E#
        #######
        """).ToGrid();

    private static bool Open(char c) => c != '#';

    [Fact]
    public void Bfs_shortest_path_through_a_maze()
    {
        var result = Maze.Bfs(Maze.Find('S'), Maze.Find('E'), Open);

        Assert.Equal(7, result!.Cost);
        Assert.Equal(8, result.Path.Count); // start and end included
    }

    [Fact]
    public void Bfs_with_diagonal_moves()
    {
        var open = new Grid<char>(5, 5, '.');

        Assert.Equal(4, open.Bfs(Point.Zero, new Point(4, 4), Open, diagonal: true)!.Cost);
        Assert.Equal(8, open.Bfs(Point.Zero, new Point(4, 4), Open)!.Cost);
    }

    [Fact]
    public void Bfs_returns_null_when_blocked()
    {
        Assert.Null(Maze.Bfs(Maze.Find('S'), new Point(4, 1), Open));
    }

    [Fact]
    public void BfsDistances_to_every_open_cell()
    {
        var dist = Maze.BfsDistances(Maze.Find('S'), Open);

        Assert.Equal(7, dist[Maze.Find('E')]);
        Assert.Equal(15, dist.Count);
    }

    // Lowest total risk sample: entering a cell costs its digit.
    private static readonly Grid<int> Risk = new PuzzleInput("""
        1163751742
        1381373672
        2136511328
        3694931569
        7463417111
        1319128137
        1359912421
        3125421639
        1293138521
        2311944581
        """).ToGrid(c => c - '0');

    private static readonly Point BottomRight = new(9, 9);

    [Fact]
    public void AStar_with_cell_costs()
    {
        Assert.Equal(40, Risk.AStar(Point.Zero, BottomRight, v => v)!.Cost);
    }

    [Fact]
    public void Dijkstra_with_cell_costs()
    {
        Assert.Equal(40, Risk.Dijkstra(Point.Zero, BottomRight, v => v)!.Cost);
        Assert.Equal(40, Risk.DijkstraDistances(Point.Zero, v => v)[BottomRight]);
    }

    [Fact]
    public void Weighted_search_treats_null_cost_as_a_wall()
    {
        var result = Maze.AStar(Maze.Find('S'), Maze.Find('E'), c => c == '#' ? null : 1);

        Assert.Equal(7, result!.Cost);
    }

    [Fact]
    public void AStar_rejects_zero_costs()
    {
        var grid = new Grid<int>(2, 1);

        Assert.Throws<InvalidOperationException>(() => grid.AStar(Point.Zero, new Point(1, 0), v => v));
        Assert.Equal(0, grid.Dijkstra(Point.Zero, new Point(1, 0), v => v)!.Cost);
    }

    [Fact]
    public void FloodFill_by_condition()
    {
        var region = Maze.FloodFill(Maze.Find('S'), Open);

        Assert.Equal(15, region.Count);
        Assert.Contains(Maze.Find('E'), region);
    }

    [Fact]
    public void FloodFill_same_value_as_start()
    {
        var garden = new PuzzleInput("AAAA\nBBCD\nBBCC\nEEEC").ToGrid();

        Assert.Equal(4, garden.FloodFill(new Point(2, 1)).Count); // the C region
    }

    [Fact]
    public void Regions_with_area_and_perimeter()
    {
        var garden = new PuzzleInput("AAAA\nBBCD\nBBCC\nEEEC").ToGrid();

        var regions = garden.Regions();
        var price = regions.Sum(r =>
            r.Cells.Count * r.Cells.Sum(p => p.Neighbors4().Count(n => !r.Cells.Contains(n))));

        Assert.Equal(5, regions.Count);
        Assert.Equal(140, price);
    }

    [Fact]
    public void Moves_plugs_a_grid_into_the_generic_searches()
    {
        var moves = Maze.Moves(Open);

        var visited = Search.Dfs(Maze.Find('S'), moves).Count();

        Assert.Equal(15, visited);
    }
}
