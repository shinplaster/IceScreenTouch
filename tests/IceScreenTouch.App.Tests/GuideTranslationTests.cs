// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;
using IceScreenTouch.App.Resources;
using IceScreenTouch.Translations;

namespace IceScreenTouch.App.Tests;

/// <summary>
/// A translated user guide has the parts of the English one: chapters, links, code and the receivers in the same (name)
/// order. For each language of <see cref="AppLanguage.Supported"/>; the guide of another language is not looked at.
/// </summary>
public sealed partial class GuideTranslationTests
{
    private const string ReceiverChapter = "installing-an-airplay-receiver";

    [GeneratedRegex(@"^(USER-GUIDE|BUILD-UXPLAY|PRIVACY)\.[A-Za-z-]+\.md|(?<=/docs/API)\.[A-Za-z-]+\.md")]
    private static partial Regex TranslatedDocument();

    [GeneratedRegex(@"^\| \[([^\]]+)\]\(", RegexOptions.Multiline)]
    private static partial Regex LinkedTableRow();

    [Fact]
    public void EveryGuideHasThePartsOfTheEnglishOne()
    {
        var en = TranslationFiles.Guide("en");
        TranslationFiles.AssertNone(TranslationFiles.Translations.SelectMany(language =>
            Differences(en, TranslationFiles.Guide(language), headingAnchors: language == "ja").Select(d => $"{language}: {d}")));
    }

    [Fact]
    public void EveryLinkInsideAGuideLeadsToAPartOfIt()
    {
        TranslationFiles.AssertNone(AppLanguage.Supported.SelectMany(language => BrokenLinks(TranslationFiles.Guide(language)).Select(l => $"{language}: {l}")));
    }

    [Fact]
    public void EveryGuideBeginsWithLinksToTheOtherLanguages()
    {
        TranslationFiles.AssertNone(AppLanguage.Supported.SelectMany(language =>
        {
            var links = GuideDocument.Links(TranslationFiles.Guide(language).Chapters[0].Text);
            return AppLanguage.Supported.Where(l => l != language)
                .Select(l => Path.GetFileName(TranslationSources.GuidePath(TranslationFiles.Root, l)))
                .Where(file => !links.Contains(file))
                .Select(file => $"{language}: no link to {file} before the first chapter");
        }));
    }

    [Fact]
    public void TheComparisonFindsWhatATranslationLost()
    {
        const string English = """
            # Guide
            [German](USER-GUIDE.de.md)
            ## Installing an AirPlay receiver
            | [Alpha](https://a.example/) | x |
            | [Beta](https://b.example/) | x |
            ### Alpha
            Run `a.exe`, see [the end](#the-end).
            ### Beta (for some)
            ## The end
            <https://c.example/>
            """;
        const string German = $"""
            # Anleitung
            [English](USER-GUIDE.md)
            Von einer KI übersetzt, [Fehler melden]({AppInfo.IssuesUrl}).
            <a id="installing-an-airplay-receiver"></a>
            ## Einen Empfänger installieren
            | [Alpha](https://a.example/) | x |
            | [Beta](https://b.example/) | x |
            ### Alpha
            `a.exe` starten, siehe [Ende](#the-end).
            ### Beta (für manche)
            <a id="the-end"></a>
            ## Ende
            <https://c.example/>
            """;
        // The line ends of the literals are those of the checkout.
        string[] Find(string from, string to) =>
            [.. Differences(GuideDocument.Parse(English), GuideDocument.Parse(German.ReplaceLineEndings("\n").Replace(from, to, StringComparison.Ordinal)), headingAnchors: false)];

        Assert.Empty(Find("-", "-"));
        Assert.Empty(BrokenLinks(GuideDocument.Parse(German)));
        Assert.Contains(Find("## Ende", "Ende"), d => d.StartsWith("headings", StringComparison.Ordinal));
        Assert.Contains(Find("`a.exe`", "a.exe"), d => d.Contains("code", StringComparison.Ordinal));
        Assert.Contains(Find("https://c.example/", "https://d.example/"), d => d.Contains("links", StringComparison.Ordinal));
        Assert.Contains(Find("<https://c.example/>", $"<https://c.example/> <{AppInfo.IssuesUrl}>"), d => d.Contains("links", StringComparison.Ordinal));
        Assert.Contains(Find("(#the-end)", "(#ende)"), d => d.Contains("links", StringComparison.Ordinal));
        Assert.Contains(Find("### Alpha", "### Beta"), d => d.StartsWith("receivers", StringComparison.Ordinal));
        Assert.Contains(Find("| [Alpha](https://a.example/) | x |\n| [Beta](https://b.example/) | x |", "| [Beta](https://b.example/) | x |\n| [Alpha](https://a.example/) | x |"), d => d.StartsWith("receivers", StringComparison.Ordinal));
        Assert.Contains(Find("<a id=\"the-end\"></a>\n## Ende\n", "## Ende\n<a id=\"the-end\"></a>\n"), d => d.StartsWith("anchors", StringComparison.Ordinal));
        Assert.Contains(Find("<a id=\"the-end\"></a>", "<a id=\"the-end\"></a>\nText"), d => d.StartsWith("anchors", StringComparison.Ordinal));
        Assert.Contains(Find("### Alpha", "<a id=\"the-end\"></a>\n### Alpha"), d => d.StartsWith("anchors", StringComparison.Ordinal));
        Assert.Empty(Find("<a id=\"the-end\"></a>", "<a id=\"other\"></a>\n<a id=\"the-end\"></a>\n"));
        Assert.Contains(BrokenLinks(GuideDocument.Parse(German.Replace("<a id=\"the-end\"></a>", string.Empty, StringComparison.Ordinal))), l => l == "#the-end");
    }

    [Fact]
    public void HeadingsGetTheAnchorsOfGitHub()
    {
        Assert.Equal("checking-your-pcs-bluetooth", GuideDocument.AnchorOf("Checking your PC's Bluetooth"));
        Assert.Equal("pc-の-bluetooth-を確かめる", GuideDocument.AnchorOf("PC の Bluetooth を確かめる"));
        Assert.Equal("uxplay自分でビルドできる人向け", GuideDocument.AnchorOf("UxPlay（自分でビルドできる人向け）"));
        Assert.Equal("über-die-größe", GuideDocument.AnchorOf("Über die Größe?"));

        var guide = GuideDocument.Parse("top\n## A\n```\n## not a chapter\n```\n## A\n<a id=\"own\"></a>\n### B\r\n");
        Assert.Equal([GuideDocument.Top, "a", "a-1"], guide.Chapters.Select(c => c.Anchor));
        Assert.Equal(["a", "a-1", "b"], guide.Headings.Select(h => h.Anchor));
        Assert.True(guide.HasAnchor("own"));
        Assert.False(guide.HasAnchor("not-a-chapter"));
    }

    // headingAnchors: the guide's own headings make its anchors (Japanese), so they are not compared with the English ones.
    private static IEnumerable<string> Differences(GuideDocument en, GuideDocument other, bool headingAnchors)
    {
        if (!en.Headings.Select(h => h.Level).SequenceEqual(other.Headings.Select(h => h.Level)))
        {
            yield return $"headings: {Levels(en)} in English, {Levels(other)} here";
            yield break;
        }

        foreach (var (e, o) in en.Chapters.Zip(other.Chapters))
        {
            // The first part links to the guides of the other languages (every guide to other ones), and that of an AI
            // translation to the page for reporting mistakes (TranslationTests.OnlyAnAiTranslationSaysSo).
            string[] Links(string text) => [.. GuideDocument.Links(text)
                .Where(l => e.Anchor != GuideDocument.Top || !(l.StartsWith("USER-GUIDE", StringComparison.Ordinal) || l == AppInfo.IssuesUrl))
                .Select(l => l.StartsWith('#') && headingAnchors ? "#" : TranslatedDocument().Replace(l, "$1.md"))
                .Order(StringComparer.Ordinal)];
            if (OnlyInOne(Links(e.Text), Links(o.Text)) is { Length: > 0 } links)
            {
                yield return $"{e.Anchor}: links differ: {links}";
            }

            if (OnlyInOne(GuideDocument.CodeSpans(e.Text), GuideDocument.CodeSpans(o.Text)) is { Length: > 0 } code)
            {
                yield return $"{e.Anchor}: code differs: {code}";
            }

            if (e.Anchor == ReceiverChapter)
            {
                var expected = Receivers(e);
                var actual = Receivers(o);
                if (!expected.SequenceEqual(actual))
                {
                    yield return $"receivers: {string.Join(", ", expected)} in English, {string.Join(", ", actual)} here";
                }
            }
        }

        // An <a id> with the anchor of an English heading is at the same heading: links and released builds open it.
        foreach (var (heading, index) in en.Headings.Select((h, i) => (h, i)))
        {
            var ids = other.ExplicitAnchors.Count(a => a == heading.Anchor);
            if (ids > 1 || (ids == 1 && other.AnchoredHeadings.GetValueOrDefault(heading.Anchor, -1) != index))
            {
                yield return $"anchors: <a id=\"{heading.Anchor}\"> has to be once, just before the heading of \"{heading.Text}\"";
            }
        }
    }

    private static IEnumerable<string> BrokenLinks(GuideDocument guide) =>
        guide.Chapters.SelectMany(c => GuideDocument.Links(c.Text)).Where(l => l.StartsWith('#') && !guide.HasAnchor(l[1..]));

    private static string Levels(GuideDocument guide) => string.Concat(guide.Headings.Select(h => h.Level));

    // The receivers in the order of the table, then of the sections ("UxPlay (for those ...)" without the remark).
    private static List<string> Receivers(GuideChapter chapter) =>
        [.. LinkedTableRow().Matches(chapter.Text).Select(m => m.Groups[1].Value), .. chapter.Headings.Skip(1).Select(h => h.Text.Split('(', '（')[0].Trim())];

    // The items one list has more often than the other.
    private static string OnlyInOne(IEnumerable<string> english, IEnumerable<string> other)
    {
        var left = english.ToList();
        var extra = other.Where(o => !left.Remove(o)).ToList();
        return string.Join("; ", left.Select(l => $"missing {l}").Concat(extra.Select(l => $"extra {l}")));
    }
}
