namespace AdventOfCode.Common.Aoc;

/// <summary>
/// One day's puzzle, backed by files in data/{year}/{day:00}/:
/// <list type="bullet">
/// <item><c>puzzle.html</c> – the description articles as served</item>
/// <item><c>puzzle.md</c> – the same, rendered as Markdown for reading</item>
/// <item><c>input.txt</c> – your personal input</item>
/// <item><c>sample1.txt</c>, <c>sample2.txt</c>, … – every code block from the description</item>
/// <item><c>sampleN.answers.txt</c> – expected answers (line 1 = part 1, line 2 = part 2). Created next to each
/// sample and pre-filled with a guess from the description whenever it is downloaded; empty lines are never checked.</item>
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
        Input = new PuzzleInput(rawInput);
        Samples = LoadSamples(directory);
    }

    public int Year { get; }
    public int Day { get; }
    public string Directory { get; }
    public PuzzleDescription Description { get; }

    /// <summary>Your personal input.</summary>
    public PuzzleInput Input { get; }

    /// <summary>sample1.txt, sample2.txt, … (index 0 is sample1).</summary>
    public IReadOnlyList<PuzzleInput> Samples { get; }

    /// <summary>
    /// The expected answer for <paramref name="part"/> from <c>{sample}.answers.txt</c>
    /// (line 1 = part 1, line 2 = part 2), or null if missing or empty.
    /// </summary>
    public string? ExpectedAnswer(PuzzleInput sample, int part)
    {
        var path = Path.Combine(Directory, $"{sample.Name}.answers.txt");
        if (!File.Exists(path))
            return null;
        var lines = File.ReadAllLines(path);
        var answer = lines.Length >= part ? lines[part - 1].Trim() : "";
        return answer.Length == 0 ? null : answer;
    }

    /// <summary>
    /// Whether <paramref name="sample"/> is used for <paramref name="part"/>: a sample belongs to the parts its
    /// answers file has answers for. With no answers at all it is used for both parts (unchecked).
    /// </summary>
    public bool IsSampleFor(PuzzleInput sample, int part) =>
        ExpectedAnswer(sample, part) is not null
        || (ExpectedAnswer(sample, 1) is null && ExpectedAnswer(sample, 2) is null);

    /// <summary>The samples used for <paramref name="part"/> (see <see cref="IsSampleFor"/>).</summary>
    public IEnumerable<PuzzleInput> SamplesFor(int part) => Samples.Where(s => IsSampleFor(s, part));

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
        var downloaded = false;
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
            downloaded = true;
        }

        var markdownPath = Path.Combine(dir, MarkdownFile);
        if (!File.Exists(markdownPath))
            await File.WriteAllTextAsync(markdownPath, description.ToMarkdown(), ct);

        await WriteMissingSamplesAsync(dir, description, ct);
        if (downloaded)
            await FillGuessedAnswersAsync(dir, description, ct);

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
            if (File.Exists(path))
                continue;
            await File.WriteAllTextAsync(path, samples[i], ct);

            var answersPath = AnswersPath(dir, i + 1);
            if (!File.Exists(answersPath))
                await File.WriteAllTextAsync(answersPath, "", ct);
        }
    }

    /// <summary>Puts each guessed example answer into its sample's answers file, unless that line is already filled in.</summary>
    private static async Task FillGuessedAnswersAsync(string dir, PuzzleDescription description, CancellationToken ct)
    {
        foreach (var (part, sample, answer) in description.ExampleAnswers())
        {
            var path = AnswersPath(dir, sample + 1);
            var lines = File.Exists(path) ? (await File.ReadAllLinesAsync(path, ct)).ToList() : [];
            while (lines.Count < 2)
                lines.Add("");
            if (lines[part - 1].Trim().Length > 0)
                continue;

            lines[part - 1] = answer;
            await File.WriteAllTextAsync(path, string.Join("\n", lines).TrimEnd('\n') + "\n", ct);
        }
    }

    private static string AnswersPath(string dir, int sampleNumber) => Path.Combine(dir, $"sample{sampleNumber}.answers.txt");

    private static List<PuzzleInput> LoadSamples(string dir)
    {
        var samples = new List<PuzzleInput>();
        for (var i = 1; ; i++)
        {
            var name = $"sample{i}";
            var path = Path.Combine(dir, $"{name}.txt");
            if (!File.Exists(path))
                return samples;
            samples.Add(new PuzzleInput(File.ReadAllText(path), name, isSample: true));
        }
    }
}
