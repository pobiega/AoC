using AdventOfCode.Common.Aoc;

// Usage: dotnet run --project src/AdventOfCode.Y2026 -- [day] [--refresh]
//   day        defaults to today's day during December 2026
//   --refresh  re-download the description (to get part 2 after solving part 1)

const int Year = 2026;

var refresh = args.Contains("--refresh");
var dayArg = args.FirstOrDefault(a => !a.StartsWith("--"));
var today = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(-5));
var day = dayArg is not null ? int.Parse(dayArg)
    : today is { Year: Year, Month: 12 } ? today.Day
    : throw new ArgumentException("Pass the day number, e.g. `dotnet run -- 1`.");

var puzzle = await Puzzle.LoadAsync(Year, day, refresh);

Console.WriteLine($"{Year} day {day}: {puzzle.Description.PartCount} part(s), {puzzle.Lines.Length} input lines, {puzzle.Samples.Count} sample(s)");
Console.WriteLine($"  {puzzle.DescriptionPath}");
