namespace AdventOfCode.Common;

/// <summary>The result of a successful path search.</summary>
/// <param name="Path">Every node from start to end, both included.</param>
/// <param name="Cost">Number of steps (BFS/DFS) or total edge cost (Dijkstra/A*).</param>
public sealed record SearchResult<T>(IReadOnlyList<T> Path, int Cost)
{
    public T End => Path[^1];
}

/// <summary>
/// Graph searches over any node type – a <see cref="Point"/>, or a record holding position + direction etc.
/// Neighbours are supplied as a function, so the graph never has to be built up front.
/// For grids, see <see cref="GridSearch"/>.
/// </summary>
public static class Search
{
    // ---- BFS (unweighted shortest paths) ----

    /// <summary>Shortest path (fewest steps) from <paramref name="start"/> to the first node matching <paramref name="isGoal"/>, or null.</summary>
    public static SearchResult<T>? Bfs<T>(T start, Func<T, IEnumerable<T>> neighbors, Func<T, bool> isGoal)
        where T : notnull =>
        Bfs([start], neighbors, isGoal);

    /// <summary>Multi-source BFS: shortest path from whichever start is closest to a goal, or null.</summary>
    public static SearchResult<T>? Bfs<T>(IEnumerable<T> starts, Func<T, IEnumerable<T>> neighbors, Func<T, bool> isGoal)
        where T : notnull
    {
        var cameFrom = new Dictionary<T, T>();
        var dist = new Dictionary<T, int>();
        var queue = new Queue<T>();
        foreach (var s in starts)
        {
            if (dist.TryAdd(s, 0))
                queue.Enqueue(s);
        }

        while (queue.TryDequeue(out var node))
        {
            if (isGoal(node))
                return new SearchResult<T>(BuildPath(cameFrom, node), dist[node]);

            foreach (var next in neighbors(node))
            {
                if (dist.TryAdd(next, dist[node] + 1))
                {
                    cameFrom[next] = node;
                    queue.Enqueue(next);
                }
            }
        }

        return null;
    }

    /// <summary>Steps from <paramref name="start"/> to every reachable node.</summary>
    public static Dictionary<T, int> BfsDistances<T>(T start, Func<T, IEnumerable<T>> neighbors) where T : notnull =>
        BfsDistances([start], neighbors);

    /// <summary>Steps from the nearest start to every reachable node.</summary>
    public static Dictionary<T, int> BfsDistances<T>(IEnumerable<T> starts, Func<T, IEnumerable<T>> neighbors)
        where T : notnull
    {
        var dist = new Dictionary<T, int>();
        var queue = new Queue<T>();
        foreach (var s in starts)
        {
            if (dist.TryAdd(s, 0))
                queue.Enqueue(s);
        }

        while (queue.TryDequeue(out var node))
        {
            foreach (var next in neighbors(node))
            {
                if (dist.TryAdd(next, dist[node] + 1))
                    queue.Enqueue(next);
            }
        }

        return dist;
    }

    /// <summary>Every node reachable from <paramref name="start"/>, including itself (a flood fill).</summary>
    public static HashSet<T> Reachable<T>(T start, Func<T, IEnumerable<T>> neighbors) where T : notnull
    {
        var seen = new HashSet<T> { start };
        var queue = new Queue<T>();
        queue.Enqueue(start);
        while (queue.TryDequeue(out var node))
        {
            foreach (var next in neighbors(node))
            {
                if (seen.Add(next))
                    queue.Enqueue(next);
            }
        }
        return seen;
    }

    // ---- DFS ----

    /// <summary>Visits every reachable node depth-first (pre-order), each once. Iterative, so deep graphs are fine.</summary>
    public static IEnumerable<T> Dfs<T>(T start, Func<T, IEnumerable<T>> neighbors) where T : notnull
    {
        var seen = new HashSet<T>();
        var stack = new Stack<T>();
        stack.Push(start);
        while (stack.TryPop(out var node))
        {
            if (!seen.Add(node))
                continue;
            yield return node;
            foreach (var next in neighbors(node).Reverse())
            {
                if (!seen.Contains(next))
                    stack.Push(next);
            }
        }
    }

    /// <summary>
    /// Every simple path (no node repeated) from <paramref name="start"/> to a goal node; the search doesn't
    /// continue past a goal. Exponential in general – meant for "count/longest path" puzzles on small or
    /// compressed graphs. Each yielded path is a fresh list.
    /// </summary>
    public static IEnumerable<IReadOnlyList<T>> AllPaths<T>(T start, Func<T, IEnumerable<T>> neighbors, Func<T, bool> isGoal)
        where T : notnull
    {
        if (isGoal(start))
        {
            yield return [start];
            yield break;
        }

        var path = new List<T> { start };
        var onPath = new HashSet<T> { start };
        var stack = new Stack<IEnumerator<T>>();
        stack.Push(neighbors(start).GetEnumerator());

        while (stack.Count > 0)
        {
            var e = stack.Peek();
            if (!e.MoveNext())
            {
                e.Dispose();
                stack.Pop();
                onPath.Remove(path[^1]);
                path.RemoveAt(path.Count - 1);
                continue;
            }

            var next = e.Current;
            if (!onPath.Add(next))
                continue;
            path.Add(next);

            if (isGoal(next))
            {
                yield return path.ToList();
                onPath.Remove(next);
                path.RemoveAt(path.Count - 1);
                continue;
            }

            stack.Push(neighbors(next).GetEnumerator());
        }
    }

    // ---- Weighted: Dijkstra and A* ----

    /// <summary>Cheapest path to the first goal node, or null. Edge costs must be non-negative.</summary>
    public static SearchResult<T>? Dijkstra<T>(T start, Func<T, IEnumerable<(T Node, int Cost)>> neighbors, Func<T, bool> isGoal)
        where T : notnull =>
        AStar(start, neighbors, isGoal, _ => 0);

    /// <summary>Cheapest cost from <paramref name="start"/> to every reachable node. Edge costs must be non-negative.</summary>
    public static Dictionary<T, int> DijkstraDistances<T>(T start, Func<T, IEnumerable<(T Node, int Cost)>> neighbors)
        where T : notnull
    {
        var dist = new Dictionary<T, int> { [start] = 0 };
        var queue = new PriorityQueue<T, int>();
        queue.Enqueue(start, 0);

        while (queue.TryDequeue(out var node, out var cost))
        {
            if (cost > dist[node])
                continue; // stale entry

            foreach (var (next, edge) in neighbors(node))
            {
                var newCost = cost + edge;
                if (!dist.TryGetValue(next, out var old) || newCost < old)
                {
                    dist[next] = newCost;
                    queue.Enqueue(next, newCost);
                }
            }
        }

        return dist;
    }

    /// <summary>
    /// A*: cheapest path to the first goal node, or null. <paramref name="heuristic"/> estimates the remaining
    /// cost and must never overestimate it (e.g. Manhattan distance when every step costs at least 1),
    /// otherwise the result may not be optimal. Edge costs must be non-negative.
    /// </summary>
    public static SearchResult<T>? AStar<T>(T start, Func<T, IEnumerable<(T Node, int Cost)>> neighbors, Func<T, bool> isGoal,
        Func<T, int> heuristic)
        where T : notnull
    {
        var cost = new Dictionary<T, int> { [start] = 0 };
        var cameFrom = new Dictionary<T, T>();
        var closed = new HashSet<T>();
        var queue = new PriorityQueue<T, int>();
        queue.Enqueue(start, heuristic(start));

        while (queue.TryDequeue(out var node, out _))
        {
            if (!closed.Add(node))
                continue; // already expanded via a cheaper route

            if (isGoal(node))
                return new SearchResult<T>(BuildPath(cameFrom, node), cost[node]);

            foreach (var (next, edge) in neighbors(node))
            {
                if (edge < 0)
                    throw new InvalidOperationException($"Negative edge cost {edge} from {node} to {next}.");

                var newCost = cost[node] + edge;
                if (!cost.TryGetValue(next, out var old) || newCost < old)
                {
                    cost[next] = newCost;
                    cameFrom[next] = node;
                    queue.Enqueue(next, newCost + heuristic(next));
                }
            }
        }

        return null;
    }

    private static List<T> BuildPath<T>(Dictionary<T, T> cameFrom, T end) where T : notnull
    {
        var path = new List<T> { end };
        while (cameFrom.TryGetValue(path[^1], out var prev))
            path.Add(prev);
        path.Reverse();
        return path;
    }
}
