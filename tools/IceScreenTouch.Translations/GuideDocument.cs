// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;

namespace IceScreenTouch.Translations;

/// <summary>A heading of a guide.</summary>
/// <param name="Level">1 for <c>#</c>, 2 for <c>##</c>...</param>
/// <param name="Text">The text after the marks.</param>
/// <param name="Anchor">The anchor GitHub gives it.</param>
public sealed record GuideHeading(int Level, string Text, string Anchor);

/// <summary>A part of a guide: a <c>##</c> chapter, or what comes before the first one.</summary>
/// <param name="Anchor">The chapter's anchor, or <see cref="GuideDocument.Top"/>.</param>
/// <param name="Headings">The headings in it (its own first).</param>
/// <param name="Text">The Markdown text.</param>
public sealed record GuideChapter(string Anchor, IReadOnlyList<GuideHeading> Headings, string Text);

/// <summary>What the translation checks need to know of a user guide (Markdown).</summary>
public sealed partial class GuideDocument
{
    /// <summary>The name of the part before the first chapter (no anchor can have parentheses).</summary>
    public const string Top = "(top)";

    private GuideDocument(IReadOnlyList<GuideChapter> chapters, IReadOnlyDictionary<string, int> anchoredHeadings, string text)
    {
        Chapters = chapters;
        AnchoredHeadings = anchoredHeadings;
        ExplicitAnchors = [.. IdPattern().Matches(text).Select(m => m.Groups[1].Value)];
    }

    /// <summary>The part before the first chapter, then the chapters.</summary>
    public IReadOnlyList<GuideChapter> Chapters { get; }

    /// <summary>The anchors set with <c>&lt;a id="..."&gt;</c>, in order.</summary>
    public IReadOnlyList<string> ExplicitAnchors { get; }

    /// <summary>
    /// The index in <see cref="Headings"/> of the heading below each <c>&lt;a id&gt;</c>, with nothing but empty lines and other
    /// anchors in between. An anchor that is somewhere else is not here.
    /// </summary>
    public IReadOnlyDictionary<string, int> AnchoredHeadings { get; }

    /// <summary>All headings.</summary>
    public IEnumerable<GuideHeading> Headings => Chapters.SelectMany(c => c.Headings);

    /// <summary>True when a link to <c>#anchor</c> leads somewhere.</summary>
    public bool HasAnchor(string anchor) => ExplicitAnchors.Contains(anchor) || Headings.Any(h => h.Anchor == anchor);

    /// <summary>Reads a guide.</summary>
    public static GuideDocument Parse(string markdown)
    {
        ArgumentNullException.ThrowIfNull(markdown);
        var chapters = new List<GuideChapter>();
        var used = new Dictionary<string, int>(StringComparer.Ordinal);
        var anchor = Top;
        var headings = new List<GuideHeading>();
        var lines = new List<string>();
        var anchored = new Dictionary<string, int>(StringComparer.Ordinal);
        var waiting = new List<string>();
        var count = 0;
        var fenced = false;
        foreach (var line in markdown.ReplaceLineEndings("\n").Split('\n'))
        {
            if (line.StartsWith("```", StringComparison.Ordinal))
            {
                fenced = !fenced;
            }

            // A "#" line inside a code block is not a heading.
            if (!fenced && HeadingPattern().Match(line) is { Success: true } match)
            {
                var heading = new GuideHeading(match.Groups[1].Length, match.Groups[2].Value, Unique(AnchorOf(match.Groups[2].Value), used));
                if (heading.Level == 2)
                {
                    chapters.Add(new(anchor, headings, Join(lines)));
                    (anchor, headings, lines) = (heading.Anchor, [], []);
                }

                headings.Add(heading);
                waiting.ForEach(id => anchored.TryAdd(id, count));
                waiting.Clear();
                count++;
            }
            else if (!fenced && AnchorLine().IsMatch(line))
            {
                waiting.AddRange(IdPattern().Matches(line).Select(m => m.Groups[1].Value));
            }
            else if (line.Trim().Length > 0)
            {
                waiting.Clear();
            }

            lines.Add(line);
        }

        chapters.Add(new(anchor, headings, Join(lines)));
        return new(chapters, anchored, markdown);
    }

    /// <summary>
    /// GitHub's anchor of a heading: lower case, spaces as hyphens, everything but letters, digits, hyphens and underscores
    /// dropped.
    /// </summary>
    public static string AnchorOf(string heading)
    {
        ArgumentNullException.ThrowIfNull(heading);
        return NotInAnchor().Replace(heading.Trim().ToLowerInvariant(), string.Empty).Replace(' ', '-');
    }

    /// <summary>The targets of the links in a text, in order: <c>[text](target)</c> and <c>&lt;https://...&gt;</c>.</summary>
    public static IReadOnlyList<string> Links(string text) =>
        [.. LinkPattern().Matches(text).Select(m => m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value)];

    /// <summary>The <c>`code`</c> parts of a text, in order.</summary>
    public static IReadOnlyList<string> CodeSpans(string text) => [.. CodePattern().Matches(text).Select(m => m.Groups[1].Value)];

    private static string Join(List<string> lines) => string.Join('\n', lines).Trim('\n');

    // A second heading with the same text gets "-1", a third "-2".
    private static string Unique(string anchor, Dictionary<string, int> used)
    {
        var count = used.GetValueOrDefault(anchor);
        used[anchor] = count + 1;
        return count == 0 ? anchor : $"{anchor}-{count}";
    }

    [GeneratedRegex(@"^(#{1,6}) +(.*?) *$")]
    private static partial Regex HeadingPattern();

    [GeneratedRegex(@"[^\p{L}\p{M}\p{N}\p{Pc} -]")]
    private static partial Regex NotInAnchor();

    [GeneratedRegex(@"<a id=""([^""]+)"">")]
    private static partial Regex IdPattern();

    [GeneratedRegex(@"^\s*(<a id=""[^""]+""></a>\s*)+$")]
    private static partial Regex AnchorLine();

    [GeneratedRegex(@"\]\(([^)\s]+)\)|<(https?://[^>\s]+)>")]
    private static partial Regex LinkPattern();

    [GeneratedRegex(@"`([^`\n]+)`")]
    private static partial Regex CodePattern();
}
