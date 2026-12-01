using AdventOfCode.Common.Aoc;

namespace AdventOfCode.Common.Tests;

/// <summary>Parsing a puzzle page (no network – the HTML is inline).</summary>
public class PuzzleDescriptionTests
{
    private const string Page = """
        <html><body><main>
        <article class="day-desc"><h2>--- Day 3: Test &amp; Toast ---</h2>
        <p>Read the <a href="/2026/about">rules</a>. For example:</p>
        <pre><code>1 2
        <em>3</em> 4
        </code></pre>
        <p>The answer is <code><em>10</em></code>.</p>
        </article>
        <p>Your puzzle answer was <code>42</code>.</p>
        <article class="day-desc"><h2 id="part2">--- Part Two ---</h2>
        <p>Same example, plus another:</p>
        <pre><code>1 2
        3 4
        </code></pre>
        <pre><code>5 &lt; 6
        </code></pre>
        </article>
        </main></body></html>
        """;

    [Fact]
    public void Finds_both_parts_and_the_title()
    {
        var description = PuzzleDescription.Parse(Page);

        Assert.Equal(2, description.PartCount);
        Assert.Equal("Day 3: Test & Toast", description.Title);
    }

    [Fact]
    public void Samples_are_the_code_blocks_as_plain_text_without_duplicates()
    {
        var samples = PuzzleDescription.Parse(Page).Samples();

        Assert.Equal(["1 2\n3 4\n", "5 < 6\n"], samples);
    }

    [Fact]
    public void Markdown_keeps_headings_code_emphasis_and_absolute_links()
    {
        var markdown = PuzzleDescription.Parse(Page).ToMarkdown();

        Assert.Contains("## --- Day 3: Test & Toast ---", markdown);
        Assert.Contains("[rules](https://adventofcode.com/2026/about)", markdown);
        Assert.Contains("**`10`**", markdown);
        Assert.Contains("```\n1 2\n3 4\n```", markdown);
        Assert.DoesNotContain("42", markdown); // text outside the articles is dropped
    }

    [Fact]
    public void Example_answer_is_the_last_bold_code_and_belongs_to_the_parts_first_block()
    {
        var answers = PuzzleDescription.Parse(Page).ExampleAnswers();

        // Part 1 says "The answer is 10" for sample 1; part 2 has no bold code, so no guess.
        Assert.Equal([(1, 0, "10")], answers);
    }

    [Fact]
    public void Part_two_without_its_own_example_answers_for_sample_one()
    {
        const string page = """
            <article class="day-desc"><h2>--- Day 1: X ---</h2>
            <pre><code>L68
            R48
            </code></pre>
            <pre><code><em>step</em> diagram
            </code></pre>
            <p>Here, it points at zero <code><em>3</em></code> times.</p></article>
            <article class="day-desc"><h2>--- Part Two ---</h2>
            <p>Using the same example, the answer is <em><code>6</code></em>.</p></article>
            """;

        var answers = PuzzleDescription.Parse(page).ExampleAnswers();

        Assert.Equal([(1, 0, "3"), (2, 0, "6")], answers);
    }

    [Fact]
    public void Part_two_with_a_new_example_answers_for_that_sample()
    {
        const string page = """
            <article class="day-desc"><h2>--- Day 2: Y ---</h2>
            <pre><code>abc
            </code></pre><p>Total: <code><em>161</em></code>.</p></article>
            <article class="day-desc"><h2>--- Part Two ---</h2>
            <pre><code>xyz
            </code></pre><p>Now it is <code><em>48</em></code>.</p></article>
            """;

        var answers = PuzzleDescription.Parse(page).ExampleAnswers();

        Assert.Equal([(1, 0, "161"), (2, 1, "48")], answers);
    }

    [Fact]
    public void Cached_html_round_trips()
    {
        var original = PuzzleDescription.Parse(Page);

        var reparsed = PuzzleDescription.Parse(original.ToHtml());

        Assert.Equal(original.Articles, reparsed.Articles);
    }
}
