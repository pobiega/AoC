namespace AdventOfCode.Common.Aoc;

/// <summary>
/// One day's puzzle, backed by files in data/{year}/{day:00}/:
/// <list type="bullet">
/// <item><c>puzzle.html</c> – the description articles as served</item>
/// <item><c>puzzle.md</c> – the same, rendered as Markdown for reading</item>
/// <item><c>input.txt</c> – your personal input</item>
/// <item><c>sample1.txt</c>, <c>sample2.txt</c>, … – every code block from the description</item>
/// </list>
/// Missing files are downloaded; existing files are never overwritten.
/// </summary>
public sealed class Puzzle
{
    private const string HtmlFile = "puzzle.html";
    private const string MarkdownFile = "puzzle.md";
    private const string InputFile = "input.txt";

    private Puzzle(int year, int day, string directory, PuzzleDescription description, string rawInput)
    {
        Year = year;
        Day = day;
        Directory = directory;
        Description = description;
        RawInput = rawInput;
        Samples = SampleFiles(directory).Select(File.ReadAllText).ToList();
    }

    public int Year { get; }
    public int Day { get; }
    public string Directory { get; }
    public PuzzleDescription Description { get; }

    /// <summary>The input exactly as downloaded.</summary>
    public string RawInput { get; }

    /// <summary>The input with the trailing newline removed.</summary>
    public string Input => RawInput.TrimEnd('\r', '\n');

    public string[] Lines => Input.Split('\n');

    /// <summary>Contents of sample1.txt, sample2.txt, … (index 0 is sample1).</summary>
    public IReadOnlyList<string> Samples { get; }

    public string InputPath => Path.Combine(Directory, InputFile);
    public string DescriptionPath => Path.Combine(Directory, MarkdownFile);

    /// <summary>Loads the puzzle, downloading whatever is missing.</summary>
    /// <param name="refreshDescription">
    /// Re-download the description even if cached – use after solving part 1 to get part 2.
    /// New samples are added; existing sample files are left alone.
    /// </param>
    public static async Task<Puzzle> LoadAsync(
        int year,
        int day,
        bool refreshDescription = false,
        CancellationToken ct = default)
    {
        var dir = AocPaths.PuzzleDirectory(year, day);
        var htmlPath = Path.Combine(dir, HtmlFile);
        var inputPath = Path.Combine(dir, InputFile);

        AocClient? client = null;
        AocClient Client() => client ??= new AocClient();
        try
        {
            return await LoadCoreAsync(year, day, dir, htmlPath, inputPath, refreshDescription, Client, ct);
        }
        finally
        {
            client?.Dispose();
        }
    }

    private static async Task<Puzzle> LoadCoreAsync(int year, int day, string dir, string htmlPath, string inputPath,
        bool refreshDescription, Func<AocClient> client, CancellationToken ct)
    {
        PuzzleDescription description;
        if (!refreshDescription && File.Exists(htmlPath))
        {
            description = PuzzleDescription.Parse(await File.ReadAllTextAsync(htmlPath, ct));
        }
        else
        {
            var page = await client().GetPuzzlePageAsync(year, day, ct);
            description = PuzzleDescription.Parse(page);
            if (description.PartCount == 0)
                throw new InvalidOperationException($"No puzzle description found on the {year} day {day} page.");

            await File.WriteAllTextAsync(htmlPath, description.ToHtml(), ct);
            await File.WriteAllTextAsync(Path.Combine(dir, MarkdownFile), description.ToMarkdown(), ct);
        }

        var markdownPath = Path.Combine(dir, MarkdownFile);
        if (!File.Exists(markdownPath))
            await File.WriteAllTextAsync(markdownPath, description.ToMarkdown(), ct);

        await WriteMissingSamplesAsync(dir, description, ct);

        if (!File.Exists(inputPath))
        {
            var input = await client().GetInputAsync(year, day, ct);
            await File.WriteAllTextAsync(inputPath, input, ct);
        }

        return new Puzzle(year, day, dir, description, await File.ReadAllTextAsync(inputPath, ct));
    }

    private static async Task WriteMissingSamplesAsync(string dir, PuzzleDescription description, CancellationToken ct)
    {
        var samples = description.Samples();
        for (var i = 0; i < samples.Count; i++)
        {
            var path = Path.Combine(dir, $"sample{i + 1}.txt");
            if (!File.Exists(path))
                await File.WriteAllTextAsync(path, samples[i], ct);
        }
    }

    private static IEnumerable<string> SampleFiles(string dir)
    {
        for (var i = 1;; i++)
        {
            var path = Path.Combine(dir, $"sample{i}.txt");
            if (!File.Exists(path))
                yield break;
            yield return path;
        }
    }
}