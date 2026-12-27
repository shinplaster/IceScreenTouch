// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using System.Globalization;
using System.Xml.Linq;
using IceScreenTouch.App.Logging;
using IceScreenTouch.App.Resources;
using IceScreenTouch.App.Settings;
using IceScreenTouch.App.ViewModels;
using IceScreenTouch.Translations;

namespace IceScreenTouch.App.Tests;

/// <summary>
/// The rules every translation follows (docs/translation/README.md), for each language of <see cref="AppLanguage.Supported"/>.
/// What a language does differently on purpose is listed in docs/translation/glossary.json; an entry that is no longer needed
/// fails too, so that the list stays true.
/// </summary>
public sealed class TranslationTests
{
    [Fact]
    public void EveryTranslationFollowsTheEnglishTextOfToday()
    {
        var record = TranslationLock.Parse(File.ReadAllText(TranslationSources.LockPath(TranslationFiles.Root)));
        var app = TranslationFiles.Resources("en");
        var guide = TranslationSources.Chapters(File.ReadAllText(TranslationSources.GuidePath(TranslationFiles.Root, "en")));
        var problems = TranslationFiles.Translations
            .SelectMany(l => record.Check(TranslationSources.App, l, app).Concat(record.Check(TranslationSources.Guide, l, guide)))
            .Select(p => p.ToString()).ToList();

        Assert.True(problems.Count == 0, $"""

            {string.Join(Environment.NewLine, problems)}
            Look at these translations, change them where needed, then record them:
              dotnet run --project tools/IceScreenTouch.Translations -- accept <app|guide> <language> <name>...
            """);
    }

    [Fact]
    public void LineBreaksAndOuterSpacesAreThoseOfEnglish()
    {
        // Some texts are put after another one (" A key takes..."): a lost space glues them together.
        var en = TranslationFiles.Resources("en");
        TranslationFiles.AssertNone(TranslationFiles.Translations.SelectMany(language =>
        {
            var different = TranslationFiles.Resources(language).Where(t => Shape(t.Value) != Shape(en[t.Key])).Select(t => t.Key);
            return Unexpected(language, "line breaks or outer spaces differ from English", different, Glossary.Load().Exceptions(language).Spacing);
        }));

        static (int Lines, string Start, string End) Shape(string text) =>
            (text.Count(c => c == '\n'), text[..(text.Length - text.TrimStart(' ', ',', '\u3000', '、').Length)], text[text.TrimEnd().Length..]);
    }

    [Fact]
    public void NoTextIsLeftInEnglish()
    {
        var en = TranslationFiles.Resources("en");
        TranslationFiles.AssertNone(TranslationFiles.Translations.SelectMany(language =>
        {
            var same = TranslationFiles.Resources(language).Where(t => t.Value == en[t.Key]).Select(t => t.Key);
            return Unexpected(language, "is the English text", same, Glossary.Load().Exceptions(language).SameAsEnglish);
        }));
    }

    [Fact]
    public void NamesAndSystemTermsAreThoseOfTheGlossary()
    {
        var glossary = Glossary.Load();
        var en = TranslationFiles.Resources("en");
        var enGuide = TranslationFiles.Guide("en");
        TranslationFiles.AssertNone(TranslationFiles.Translations.SelectMany(language =>
        {
            // The chapters of a translated guide are in the order of the English ones (GuideTranslationTests).
            var texts = TranslationFiles.Resources(language).Select(t => (Name: t.Key, English: en[t.Key], Translation: t.Value))
                .Concat(enGuide.Chapters.Zip(TranslationFiles.Guide(language).Chapters, (e, t) => (Name: "guide/" + e.Anchor, English: e.Text, Translation: t.Text)));
            var missing = texts.SelectMany(t => glossary.Terms.Where(term => term.IsMissing(t.English, language, t.Translation, glossary.Terms)).Select(term => $"{t.Name}: {term.English}"));
            return Unexpected(
                language,
                "is not in the translation (or not as glossary.json has it)",
                missing,
                glossary.Exceptions(language).Terms.SelectMany(t => t.Value.Select(term => $"{t.Key}: {term}")).ToHashSet(StringComparer.Ordinal));
        }));
    }

    [Fact]
    public void AGlossaryTermIsFoundAsAWholeWordAndMayHaveSeveralTranslations()
    {
        var glossary = Glossary.Parse("""
            { "names": ["⌘", "Alt"],
              "terms": { "x": [ { "en": "Settings", "match": "Settings >", "de": ["A", "B"] }, { "en": "More info", "de": null },
                { "en": "Keys", "match": "Keys(?! & Typing)", "de": "Tasten" }, { "en": "Keys & Typing", "de": "Tasten & Text" } ] },
              "exceptions": {} }
            """);
        string[] Missing(string english, string german) => [.. glossary.Terms.Where(t => t.IsMissing(english, "de", german, glossary.Terms)).Select(t => t.English)];

        Assert.Equal(["⌘"], Missing("⌘A selects all", "alles"));
        Assert.Equal(["Alt"], Missing("Hold Alt.", "Halten"));
        Assert.Empty(Missing("Although the Settings tab", "-"));
        Assert.Equal(["Settings"], Missing("Settings > Bluetooth", "C"));
        Assert.Empty(Missing("Settings > Bluetooth", "B"));

        // Without an official translation the English name has to stay.
        Assert.Equal(["More info"], Missing("Click \"More info\"", "Klicken"));
        Assert.Empty(Missing("Click \"More info\"", "Weitere (More info)"));

        // The longer name does not count for the one inside it.
        Assert.Equal(["Keys"], Missing("Keys & Typing, or Keys", "Tasten & Text"));
        Assert.Empty(Missing("Keys & Typing, or Keys", "Tasten & Text oder Tasten"));
    }

    [Fact]
    public void ManifestResourcesAndGuidesHaveTheSupportedLanguages()
    {
        // The package names regions (en-US); the app's languages are their parents.
        var manifest = XDocument.Load(Path.Combine(TranslationFiles.Root, "packaging", "msix", "Package.appxmanifest"));
        var packaged = manifest.Descendants().Where(e => e.Name.LocalName == "Resource").Select(e => AppLanguageOf((string)e.Attribute("Language")!));
        Assert.Equal(AppLanguage.Supported.Order(StringComparer.Ordinal), packaged.Order(StringComparer.Ordinal));

        // A guide of a language that is not supported yet is fine: it may be on main before the release that opens it.
        Assert.All(AppLanguage.Supported, l => Assert.True(File.Exists(TranslationSources.GuidePath(TranslationFiles.Root, l)), $"no user guide for '{l}'"));
        Assert.All(AppLanguage.Supported, l => Assert.True(File.Exists(TranslationSources.ResourcePath(TranslationFiles.Root, l)), $"no resources for '{l}'"));

        // The tag itself when the app does not have the language, so that the difference shows.
        static string AppLanguageOf(string tag) => AppLanguage.Supported.FirstOrDefault(l => TranslationSources.IsLanguage(tag, l)) ?? tag;
    }

    [Fact]
    public void OnlyAnAiTranslationSaysSo()
    {
        Assert.False(AppLanguage.IsAiTranslated("en"));
        Assert.False(AppLanguage.IsAiTranslated("ja"));

        // A new language counts as translated by AI until a person has checked it.
        Assert.True(AppLanguage.IsAiTranslated("fr"));

        foreach (var language in AppLanguage.Supported)
        {
            using var _ = new UiCulture(language);
            using var dir = new TempFolder();
            using var log = new AppLog(null);
            var vm = new MainViewModel(new FakeMirror(), new SettingsStore(dir.File("settings.json")), log, new AppSettings(), a => a());
            Assert.Equal(AppLanguage.IsAiTranslated(language), vm.ShowAiTranslationNote);

            // The guide's note is before its first chapter and has the page for reporting mistakes.
            var top = TranslationFiles.Guide(language).Chapters[0].Text;
            Assert.Equal(AppLanguage.IsAiTranslated(language), top.Contains($"({AppInfo.IssuesUrl})", StringComparison.Ordinal));
        }
    }

    // What was found but is not allowed, and what is allowed but was not found.
    private static IEnumerable<string> Unexpected(string language, string problem, IEnumerable<string> found, IReadOnlySet<string> allowed)
    {
        var names = found.ToHashSet(StringComparer.Ordinal);
        return names.Except(allowed).Select(n => $"{language} {n} {problem}")
            .Concat(allowed.Except(names).Select(n => $"{language} {n}: this exception in glossary.json is not needed any more"));
    }
}
