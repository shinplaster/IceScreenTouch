// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using System.Text.Json;
using System.Text.RegularExpressions;
using IceScreenTouch.App.Resources;
using IceScreenTouch.Translations;

namespace IceScreenTouch.App.Tests;

/// <summary>The texts of the repository that the translation tests compare, read from the source files.</summary>
internal static class TranslationFiles
{
    public static string Root { get; } = TranslationSources.RepositoryRoot(AppContext.BaseDirectory);

    /// <summary>The translations: every supported language but English.</summary>
    public static IReadOnlyList<string> Translations { get; } = [.. AppLanguage.Supported.Where(l => l != "en")];

    public static IReadOnlyDictionary<string, string> Resources(string language) =>
        TranslationSources.Resources(File.ReadAllText(TranslationSources.ResourcePath(Root, language)));

    public static GuideDocument Guide(string language) => GuideDocument.Parse(File.ReadAllText(TranslationSources.GuidePath(Root, language)));

    /// <summary>One line per problem, so that a failure shows all of them at once.</summary>
    public static void AssertNone(IEnumerable<string> problems)
    {
        var list = problems.ToList();
        Assert.True(list.Count == 0, Environment.NewLine + string.Join(Environment.NewLine, list));
    }
}

/// <summary>A term of docs/translation/glossary.json: how it is found in English and what a translation must have.</summary>
internal sealed partial record GlossaryTerm(string English, Regex Pattern, Func<string, IReadOnlyList<string>> Accepted)
{
    /// <summary>Whole words only: "Alt" is not in "Although". A term that ends in a sign (⌘, &gt;) has no such end.</summary>
    public static Regex Words(string pattern, string term) => new(
        (char.IsLetterOrDigit(term[0]) ? @"(?<![\p{L}\p{N}])" : string.Empty)
        + $"(?:{pattern})"
        + (char.IsLetterOrDigit(term[^1]) ? @"(?![\p{L}\p{N}])" : string.Empty),
        RegexOptions.CultureInvariant);

    /// <summary>
    /// True when the English text uses the term and the translation does not have it. A longer term does not count for the
    /// one inside it: "Teclados y escritura" (Keyboards &amp; Typing) does not say "Teclados" (Keyboards).
    /// </summary>
    public bool IsMissing(string english, string language, string translation, IEnumerable<GlossaryTerm> terms)
    {
        if (!Pattern.IsMatch(english))
        {
            return false;
        }

        var others = terms.Where(t => !Pattern.IsMatch(t.English)).SelectMany(t => t.Accepted(language)).ToList();
        return !Accepted(language).Any(a => others.Where(o => o.Length > a.Length && o.Contains(a, StringComparison.Ordinal))
            .Aggregate(translation, (text, longer) => text.Replace(longer, "\n", StringComparison.Ordinal))
            .Contains(a, StringComparison.Ordinal));
    }
}

/// <summary>What a language is allowed to do differently, by text name.</summary>
internal sealed record TranslationExceptions(IReadOnlySet<string> SameAsEnglish, IReadOnlySet<string> Spacing, IReadOnlyDictionary<string, IReadOnlySet<string>> Terms);

/// <summary>docs/translation/glossary.json.</summary>
internal sealed class Glossary
{
    private readonly JsonElement _exceptions;

    private Glossary(JsonElement root)
    {
        _exceptions = root.GetProperty("exceptions");

        // Names stay as they are in every language.
        var names = Texts(root.GetProperty("names")).Select(n => new GlossaryTerm(n, GlossaryTerm.Words(Regex.Escape(n), n), _ => [n]));
        var terms = root.GetProperty("terms").EnumerateObject().SelectMany(g => g.Value.EnumerateArray()).Select(ReadTerm);
        Terms = [.. names, .. terms];
    }

    public IReadOnlyList<GlossaryTerm> Terms { get; }

    public static Glossary Load() => Parse(File.ReadAllText(Path.Combine(TranslationFiles.Root, "docs", "translation", "glossary.json")));

    public static Glossary Parse(string json) => new(JsonElement.Parse(json));

    public TranslationExceptions Exceptions(string language)
    {
        if (!_exceptions.TryGetProperty(language, out var own))
        {
            return new(new HashSet<string>(), new HashSet<string>(), new Dictionary<string, IReadOnlySet<string>>());
        }

        return new(
            Names("sameAsEnglish"),
            Names("spacing"),
            own.TryGetProperty("terms", out var terms)
                ? terms.EnumerateObject().ToDictionary(p => p.Name, p => (IReadOnlySet<string>)Texts(p.Value).ToHashSet(StringComparer.Ordinal), StringComparer.Ordinal)
                : new Dictionary<string, IReadOnlySet<string>>());

        // A language lists only the kinds it needs.
        HashSet<string> Names(string kind) => own.TryGetProperty(kind, out var names) ? Texts(names).ToHashSet(StringComparer.Ordinal) : [];
    }

    private static GlossaryTerm ReadTerm(JsonElement term)
    {
        var english = term.GetProperty("en").GetString()!;
        var pattern = term.TryGetProperty("match", out var match) ? match.GetString()! : Regex.Escape(english);
        return new(english, GlossaryTerm.Words(pattern, term.TryGetProperty("match", out _) ? "\"" : english), language =>
            !term.TryGetProperty(language, out var value)
                ? throw new InvalidDataException($"glossary.json: '{english}' has no '{language}'")
                : value.ValueKind switch
                {
                    // No official name was found: the English one stays.
                    JsonValueKind.Null => [english],
                    JsonValueKind.Array => [.. Texts(value)],
                    _ => [value.GetString()!],
                });
    }

    private static IEnumerable<string> Texts(JsonElement array) => array.EnumerateArray().Select(e => e.GetString()!);
}
