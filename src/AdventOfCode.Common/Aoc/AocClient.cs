using System.Net;

namespace AdventOfCode.Common.Aoc;

/// <summary>
/// Thin HTTP client for adventofcode.com. Uses the session cookie stored in
/// <see cref="AocPaths.SessionFile"/> (never committed).
/// </summary>
public sealed class AocClient : IDisposable
{
    private static readonly Uri BaseUri = new("https://adventofcode.com/");

    // Puzzles unlock at midnight US Eastern (UTC-5 in December).
    private static readonly TimeSpan UnlockOffset = TimeSpan.FromHours(-5);

    private readonly HttpClient _http;
    private readonly bool _hasSession;

    public AocClient()
    {
        var session = ReadSession();
        _hasSession = session is not null;

        var handler = new HttpClientHandler { UseCookies = false, AllowAutoRedirect = false };
        _http = new HttpClient(handler) { BaseAddress = BaseUri, Timeout = TimeSpan.FromSeconds(30) };
        _http.DefaultRequestHeaders.UserAgent.ParseAdd(BuildUserAgent());
        if (session is not null)
            _http.DefaultRequestHeaders.Add("Cookie", $"session={session}");
    }

    public static DateTimeOffset UnlockTime(int year, int day) =>
        new(year, 12, day, 0, 0, 0, UnlockOffset);

    /// <summary>Returns the raw HTML of the puzzle page (part 2 is only included when logged in and part 1 is solved).</summary>
    public Task<string> GetPuzzlePageAsync(int year, int day, CancellationToken ct = default) =>
        GetAsync(year, day, $"{year}/day/{day}", requiresSession: false, ct);

    /// <summary>Returns the personal puzzle input, exactly as served.</summary>
    public Task<string> GetInputAsync(int year, int day, CancellationToken ct = default) =>
        GetAsync(year, day, $"{year}/day/{day}/input", requiresSession: true, ct);

    private async Task<string> GetAsync(int year, int day, string path, bool requiresSession, CancellationToken ct)
    {
        if (day is < 1 or > 25)
            throw new ArgumentOutOfRangeException(nameof(day), day, "Day must be between 1 and 25.");

        var unlock = UnlockTime(year, day);
        if (DateTimeOffset.UtcNow < unlock)
            throw new InvalidOperationException(
                $"{year} day {day} unlocks at {unlock.ToLocalTime():yyyy-MM-dd HH:mm} local time. Not fetching yet.");

        if (requiresSession && !_hasSession)
            throw new FileNotFoundException(MissingSessionMessage, AocPaths.SessionFile);

        using var response = await _http.GetAsync(path, ct);
        var body = await response.Content.ReadAsStringAsync(ct);

        if (response.IsSuccessStatusCode)
            return body;

        var hint = response.StatusCode switch
        {
            HttpStatusCode.BadRequest or HttpStatusCode.Found or HttpStatusCode.Unauthorized =>
                $" Your session cookie is probably missing or expired; update {AocPaths.SessionFileName}.",
            HttpStatusCode.NotFound => " The puzzle may not exist or may not be unlocked yet.",
            _ => "",
        };
        throw new HttpRequestException(
            $"GET {BaseUri}{path} returned {(int)response.StatusCode} {response.StatusCode}.{hint}",
            null, response.StatusCode);
    }

    private static string? ReadSession()
    {
        var file = AocPaths.SessionFile;
        if (!File.Exists(file))
            return null;

        var value = File.ReadAllText(file).Trim();
        if (value.StartsWith("session=", StringComparison.OrdinalIgnoreCase))
            value = value["session=".Length..];
        return value.Length == 0 ? null : value;
    }

    private static string BuildUserAgent()
    {
        // Advent of Code asks automated tools to identify themselves; put a URL or e-mail in .aoc-contact.
        var ua = $"AdventOfCode.Common/1.0 (.NET {Environment.Version})";
        var file = AocPaths.ContactFile;
        if (File.Exists(file))
        {
            var contact = File.ReadAllText(file).Trim();
            if (contact.Length > 0)
                ua += $" (+{contact})";
        }
        return ua;
    }

    private static string MissingSessionMessage =>
        $"""
        No Advent of Code session cookie found at {AocPaths.SessionFile}.
        Log in at https://adventofcode.com, open the browser dev tools, copy the value of the
        'session' cookie and save it in that file (it is git-ignored).
        """;

    public void Dispose() => _http.Dispose();
}
