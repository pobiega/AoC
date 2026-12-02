using System.Diagnostics;
using System.Reflection;
using System.Text;

using AdventOfCode.Common.Aoc;

namespace AdventOfCode.Common;

/// <summary>
/// Command-line runner for a year project. Usage: <c>[day] [--refresh] [--samples | --input]</c>
/// <list type="bullet">
/// <item><c>day</c> – defaults to today during December, otherwise the highest <c>DayNN</c> class.</item>
/// <item><c>--refresh</c> – re-download the description (to get part 2 and its samples).</item>
/// <item><c>--samples</c> / <c>--input</c> – run only the samples / only the real input.</item>
/// </list>
/// If <c>DayNN.cs</c> doesn't exist yet it is created from a template.
/// Expected sample answers go in <c>sampleN.answers.txt</c> (line 1 = part 1, line 2 = part 2). A sample only runs
/// for the parts it has answers for; with no answers at all it runs for both, unchecked.
/// </summary>
public static class Runner
{
    public static async Task<int> RunAsync(int year, string[] args, Assembly? assembly = null)
    {
        Console.OutputEncoding = Encoding.UTF8;
        assembly ??= Assembly.GetEntryAssembly()!;

        var refresh = args.Contains("--refresh");
        var runSamples = !args.Contains("--input");
        var runInput = !args.Contains("--samples");
        var solutions = FindSolutions(assembly);

        var dayArg = args.FirstOrDefault(a => !a.StartsWith("--"));
        int day;
        if (dayArg is not null)
        {
            day = int.Parse(dayArg);
        }
        else if (TodayInAdvent(year) is { } today)
        {
            day = today;
        }
        else if (solutions.Count > 0)
        {
            day = solutions.Keys.Max();
        }
        else
        {
            Console.Error.WriteLine("Pass the day number, e.g. `dotnet run -- 1`.");
            return 1;
        }

        if (!solutions.TryGetValue(day, out var solutionType))
        {
            var file = Scaffold(year, day, assembly);
            Console.WriteLine($"Created {file} – implement it and run again.");
            await TryLoadAsync(year, day, refresh); // fetch description and input so they're ready
            return 0;
        }

        var puzzle = await TryLoadAsync(year, day, refresh);
        if (puzzle is null)
            return 1;

        var solution = (Solution)Activator.CreateInstance(solutionType)!;
        Console.WriteLine($"{year} {puzzle.Description.Title ?? $"Day {day}"}");
        Console.WriteLine($"  {puzzle.DescriptionPath}");

        var nameWidth = puzzle.Samples.Append(puzzle.Input).Max(i => i.Name.Length);
        var failed = false;
        foreach (var (part, func) in new (int, Func<PuzzleInput, object?>)[] { (1, solution.Part1), (2, solution.Part2) })
        {
            Console.WriteLine();
            Console.WriteLine($"Part {part}");

            var inputs = new List<PuzzleInput>();
            if (runSamples)
                inputs.AddRange(puzzle.SamplesFor(part));
            if (runInput)
                inputs.Add(puzzle.Input);

            foreach (var input in inputs)
            {
                var expected = input.IsSample ? puzzle.ExpectedAnswer(input, part) : null;
                failed |= !RunPart(func, input, expected, nameWidth, out var notImplemented);
                if (notImplemented)
                    break;
            }
        }

        return failed ? 1 : 0;
    }

    private static bool RunPart(Func<PuzzleInput, object?> func, PuzzleInput input, string? expected, int nameWidth,
        out bool notImplemented)
    {
        notImplemented = false;
        var label = $"  {input.Name.PadRight(nameWidth)}  ";
        var sw = Stopwatch.StartNew();
        object? answer;

        if (Debugger.IsAttached)
        {
            answer = func(input); // let the debugger stop on the exception
        }
        else
        {
            try
            {
                answer = func(input);
            }
            catch (Exception e)
            {
                Console.WriteLine($"{label}threw {e.GetType().Name}: {e.Message}");
                if (!input.IsSample)
                    Console.WriteLine(e.StackTrace);
                return false;
            }
        }

        sw.Stop();
        if (answer is null)
        {
            Console.WriteLine($"{label}(not implemented)");
            notImplemented = true;
            return true;
        }

        var text = answer.ToString()!;
        var check = expected is null ? "" : text == expected ? "  ✓" : $"  ✗ expected {expected}";
        Console.WriteLine($"{label}{text,-20} {FormatElapsed(sw.Elapsed),10}{check}");
        return expected is null || text == expected;
    }

    private static async Task<Puzzle?> TryLoadAsync(int year, int day, bool refresh)
    {
        try
        {
            return await Puzzle.LoadAsync(year, day, refresh);
        }
        catch (Exception e) when (e is HttpRequestException or InvalidOperationException or FileNotFoundException)
        {
            Console.Error.WriteLine(e.Message);
            return null;
        }
    }

    private static Dictionary<int, Type> FindSolutions(Assembly assembly) =>
        assembly.GetTypes()
            .Where(t => t is { IsAbstract: false } && t.IsSubclassOf(typeof(Solution)))
            .Select(t => (Type: t, Day: t.Name.StartsWith("Day") && int.TryParse(t.Name[3..], out var d) ? d : 0))
            .Where(x => x.Day > 0)
            .ToDictionary(x => x.Day, x => x.Type);

    private static int? TodayInAdvent(int year)
    {
        var now = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(-5)); // puzzles unlock at midnight US Eastern
        return now is { Month: 12, Day: <= 25 } && now.Year == year ? now.Day : null;
    }

    private static string Scaffold(int year, int day, Assembly assembly)
    {
        var projectName = assembly.GetName().Name!;
        var dir = Path.Combine(AocPaths.Root, "src", projectName);
        if (!Directory.Exists(dir))
            throw new DirectoryNotFoundException($"Expected the {year} project at {dir}.");

        var path = Path.Combine(dir, $"Day{day:00}.cs");
        File.WriteAllText(path, $$"""
            namespace {{projectName}};

            public sealed class Day{{day:00}} : Solution
            {
                public override object? Part1(PuzzleInput input)
                {
                    return null;
                }

                public override object? Part2(PuzzleInput input)
                {
                    return null;
                }
            }

            """.ReplaceLineEndings("\n"));
        return path;
    }

    private static string FormatElapsed(TimeSpan t) =>
        t.TotalMilliseconds < 1 ? $"{t.TotalMicroseconds:0} µs"
        : t.TotalSeconds < 1 ? $"{t.TotalMilliseconds:0.0} ms"
        : $"{t.TotalSeconds:0.00} s";
}
