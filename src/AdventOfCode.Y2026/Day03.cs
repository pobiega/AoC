namespace AdventOfCode.Y2026;

public sealed class Day03 : Solution
{
    public override object? Part1(PuzzleInput input)
    {
        var grid = input.ToGrid();

        var squares = new List<Square>();

        var allTrees = grid.FindAll('#');

        foreach (var tree in allTrees)
        {
            var potentialTrees =
                allTrees.Where(c => (c.X == tree.X && c.Y != tree.Y) || (c.X != tree.X && c.Y == tree.Y));
            var maxDist = potentialTrees.Max(c => Math.Max(Math.Abs(c.X - tree.X), Math.Abs(c.Y - tree.Y)));

            for (var i = 1; i <= maxDist; i++)
            {
                var topLeft = new Point(tree.X, tree.Y);
                var topRight = new Point(tree.X + i, tree.Y);
                var bottomLeft = new Point(tree.X, tree.Y + i);
                var bottomRight = new Point(tree.X + i, tree.Y + i);

                if (grid.InBounds(topRight) && grid.InBounds(bottomLeft) && grid.InBounds(bottomRight))
                {
                    if (grid[topRight] == '#' && grid[bottomLeft] == '#' && grid[bottomRight] == '#')
                    {
                        squares.Add(new Square(topLeft, topRight, bottomLeft, bottomRight));
                    }
                }
            }
        }

        squares = squares.Distinct().ToList();

        return squares.Count;
    }

    public override object? Part2(PuzzleInput input)
    {
        return null;
    }

    private record struct Square(Point TopLeft, Point TopRight, Point BottomLeft, Point BottomRight);
}
