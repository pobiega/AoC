using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Common.Aoc;

/// <summary>Parses the puzzle page: the description articles, Markdown rendering and example blocks.</summary>
public sealed partial class PuzzleDescription
{
    private PuzzleDescription(IReadOnlyList<string> articles) => Articles = articles;

    /// <summary>Inner HTML of each &lt;article class="day-desc"&gt; (one per unlocked part).</summary>
    public IReadOnlyList<string> Articles { get; }

    public int PartCount => Articles.Count;

    /// <summary>"Day 1: Secret Entrance", or null if there is no description.</summary>
    public string? Title =>
        Articles.Count == 0 ? null
        : Regex.Match(Articles[0], @"<h2[^>]*>---\s*(.*?)\s*---</h2>") is { Success: true } m
            ? WebUtility.HtmlDecode(m.Groups[1].Value)
            : null;

    /// <summary>Parses either a full puzzle page or the cached articles file.</summary>
    public static PuzzleDescription Parse(string html) =>
        new(ArticleRegex().Matches(html).Select(m => m.Groups["body"].Value).ToList());

    /// <summary>The articles wrapped in &lt;article&gt; tags, suitable for caching and re-parsing.</summary>
    public string ToHtml() =>
        string.Join("\n", Articles.Select(a => $"<article class=\"day-desc\">{a}</article>")) + "\n";

    /// <summary>
    /// Every &lt;pre&gt;&lt;code&gt; block in document order, as plain text with a trailing newline.
    /// Duplicates (e.g. part 2 reusing part 1's example) are dropped.
    /// </summary>
    public IReadOnlyList<string> Samples() =>
        Articles
            .SelectMany(a => PreRegex().Matches(a))
            .Select(BlockText)
            .Distinct()
            .ToList();

    /// <summary>
    /// Best guess at each part's example answer: the last bold code (<c>&lt;code&gt;&lt;em&gt;</c>) in that part's text.
    /// It belongs to the part's first code block, or to sample 1 when the part has none ("using the same example").
    /// <c>Sample</c> is an index into <see cref="Samples"/>. Parts without a guess are left out.
    /// </summary>
    public IReadOnlyList<(int Part, int Sample, string Answer)> ExampleAnswers()
    {
        var samples = Samples().ToList();
        var guesses = new List<(int, int, string)>();
        if (samples.Count == 0)
            return guesses;

        for (var part = 1; part <= Articles.Count; part++)
        {
            var article = Articles[part - 1];
            var answer = AnswerRegex().Matches(article).LastOrDefault();
            if (answer is null)
                continue;

            var firstBlock = PreRegex().Match(article);
            var sample = firstBlock.Success ? Math.Max(0, samples.IndexOf(BlockText(firstBlock))) : 0;
            var text = ToPlainText(answer.Groups["a"].Success ? answer.Groups["a"].Value : answer.Groups["b"].Value).Trim();
            guesses.Add((part, sample, text));
        }

        return guesses;
    }

    private static string BlockText(Match pre) => ToPlainText(pre.Groups["body"].Value).TrimEnd('\n') + "\n";

    public string ToMarkdown()
    {
        var sb = new StringBuilder();
        foreach (var article in Articles)
        {
            sb.Append(ArticleToMarkdown(article).Trim()).Append("\n\n");
        }
        return sb.ToString().TrimEnd() + "\n";
    }

    private static string ArticleToMarkdown(string html)
    {
        // Pull code blocks out first so inline rules don't touch them.
        var blocks = new List<string>();
        html = PreRegex().Replace(html, m =>
        {
            blocks.Add("```\n" + ToPlainText(m.Groups["body"].Value).TrimEnd('\n') + "\n```");
            return $"\n\n\u0000{blocks.Count - 1}\u0000\n\n";
        });

        html = Regex.Replace(html, @"<h2[^>]*>(.*?)</h2>", "\n\n## $1\n\n", RegexOptions.Singleline);
        html = Regex.Replace(html, @"<code>\s*<em>(.*?)</em>\s*</code>", "**`$1`**", RegexOptions.Singleline);
        html = Regex.Replace(html, @"<em>\s*<code>(.*?)</code>\s*</em>", "**`$1`**", RegexOptions.Singleline);
        html = Regex.Replace(html, @"<em[^>]*>(.*?)</em>", "**$1**", RegexOptions.Singleline);
        html = Regex.Replace(html, @"<code>(.*?)</code>", "`$1`", RegexOptions.Singleline);
        html = Regex.Replace(html, @"<a [^>]*href=""([^""]*)""[^>]*>(.*?)</a>",
            m => $"[{m.Groups[2].Value}]({AbsoluteUrl(m.Groups[1].Value)})", RegexOptions.Singleline);
        html = Regex.Replace(html, @"<li>", "\n- ");
        html = Regex.Replace(html, @"</?(ul|ol)>", "\n\n");
        html = Regex.Replace(html, @"</?p>", "\n\n");
        html = Regex.Replace(html, @"<[^>]+>", "");
        html = WebUtility.HtmlDecode(html);

        html = Regex.Replace(html, @"[ \t]+\n", "\n");
        html = Regex.Replace(html, @"\n{3,}", "\n\n");
        return Regex.Replace(html, "\u0000(\\d+)\u0000", m => blocks[int.Parse(m.Groups[1].Value)]);
    }

    private static string AbsoluteUrl(string href) =>
        Uri.TryCreate(new Uri("https://adventofcode.com/"), href, out var uri) ? uri.ToString() : href;

    private static string ToPlainText(string html) =>
        WebUtility.HtmlDecode(Regex.Replace(html, "<[^>]+>", "")).Replace("\r\n", "\n");

    [GeneratedRegex(@"<article class=""day-desc"">(?<body>.*?)</article>", RegexOptions.Singleline)]
    private static partial Regex ArticleRegex();

    [GeneratedRegex(@"<code><em>(?<a>[^<]*)</em></code>|<em><code>(?<b>[^<]*)</code></em>")]
    private static partial Regex AnswerRegex();

    [GeneratedRegex(@"<pre><code>(?<body>.*?)</code></pre>", RegexOptions.Singleline)]
    private static partial Regex PreRegex();
}
