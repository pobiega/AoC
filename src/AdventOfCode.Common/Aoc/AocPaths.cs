namespace AdventOfCode.Common.Aoc;

/// <summary>Locates the repository root and the per-puzzle data folders.</summary>
public static class AocPaths
{
    public const string SessionFileName = ".aoc-session";
    public const string ContactFileName = ".aoc-contact";
    private const string SolutionFileName = "AdventOfCode.slnx";

    private static readonly Lazy<string> LazyRoot = new(FindRoot);

    /// <summary>The folder that holds AdventOfCode.slnx.</summary>
    public static string Root => LazyRoot.Value;

    public static string SessionFile => Path.Combine(Root, SessionFileName);
    public static string ContactFile => Path.Combine(Root, ContactFileName);

    /// <summary>data/{year}/{day:00}, created on demand.</summary>
    public static string PuzzleDirectory(int year, int day)
    {
        var dir = Path.Combine(Root, "data", year.ToString(), day.ToString("00"));
        Directory.CreateDirectory(dir);
        return dir;
    }

    private static string FindRoot()
    {
        foreach (var start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            for (var dir = new DirectoryInfo(start); dir is not null; dir = dir.Parent)
            {
                if (File.Exists(Path.Combine(dir.FullName, SolutionFileName)))
                    return dir.FullName;
            }
        }

        throw new DirectoryNotFoundException(
            $"Could not find {SolutionFileName} above '{Directory.GetCurrentDirectory()}' or '{AppContext.BaseDirectory}'.");
    }
}
