// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using System.Globalization;

namespace IceScreenTouch.App.Resources;

/// <summary>Formatting of the localized text in <see cref="Strings"/>.</summary>
public static class Loc
{
    /// <summary>Fills a "Format..." string with the user's number format.</summary>
    public static string Format(string format, params object?[] args) =>
        string.Format(CultureInfo.CurrentCulture, format, args);
}

/// <summary>A language the user can pick in the settings.</summary>
/// <param name="Code">Stored in settings.json; null = the OS display language.</param>
/// <param name="Name">Shown in the settings form (each language in its own words).</param>
public sealed record LanguageChoice(string? Code, string Name)
{
    /// <summary>The combo box shows this.</summary>
    public override string ToString() => Name;
}

/// <summary>
/// The language of the user interface. The OS display language by default; the settings can name one. Applied
/// once at start-up, before the first window: the views read their text when they are created.
/// </summary>
public static class AppLanguage
{
    /// <summary>
    /// The languages the app has text for (English is the neutral resources). The tests, the self-check and tools/publish.ps1
    /// (which reads this line) go through this list; docs/translation/README.md says what else a new language needs.
    /// </summary>
    public static IReadOnlyList<string> Supported { get; } = ["en", "ja", "de", "es", "ko"];

    // The languages whose text a person wrote or checked. Every other language is an AI translation and says so.
    private static readonly string[] CheckedByAPerson = ["en", "ja"];

    /// <summary>The choices of the settings form, "automatic" first.</summary>
    public static IReadOnlyList<LanguageChoice> Choices =>
    [
        new(null, Strings.LanguageAuto),
        new("en", "English"),
        new("ja", "日本語"),
        new("de", "Deutsch"),
        new("es", "Español"),
        new("ko", "한국어"),
    ];

    /// <summary>A supported code, or null (automatic) for anything else.</summary>
    public static string? Normalize(string? code)
    {
        var trimmed = code?.Trim();
        return Supported.FirstOrDefault(s => string.Equals(s, trimmed, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// The supported language whose text <paramref name="uiCulture"/> gets: itself or the nearest parent (<c>ja</c> for
    /// <c>ja-JP</c>), English for the rest. The same steps as the resource lookup.
    /// </summary>
    public static string Of(CultureInfo uiCulture) => Find(uiCulture) ?? "en";

    /// <summary>
    /// The culture for the dates in the text that <paramref name="uiCulture"/> gets: itself (with its region, so that <c>en-GB</c>
    /// keeps its own form), or English when the app has no text in that language and shows English.
    /// </summary>
    public static CultureInfo DatesOf(CultureInfo uiCulture) => Find(uiCulture) is null ? CultureInfo.GetCultureInfo("en") : uiCulture;

    private static string? Find(CultureInfo uiCulture)
    {
        ArgumentNullException.ThrowIfNull(uiCulture);
        for (var culture = uiCulture; culture.Name.Length > 0; culture = culture.Parent)
        {
            if (Normalize(culture.Name) is { } code)
            {
                return code;
            }
        }

        return null;
    }

    /// <summary>True when the text of the language <paramref name="code"/> was translated by AI: the settings tab then says so.</summary>
    public static bool IsAiTranslated(string code) => !CheckedByAPerson.Contains(code, StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Uses <paramref name="code"/> for the text of every thread (null = keep the OS display language). The date in the text
    /// follows it (<see cref="ViewModels.LicenseLines.Until"/>); the number format stays that of the OS (<see cref="Loc.Format"/>).
    /// </summary>
    public static void Apply(string? code)
    {
        if (Normalize(code) is not { } supported)
        {
            return;
        }

        var culture = CultureInfo.GetCultureInfo(supported);
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        CultureInfo.CurrentUICulture = culture;
    }
}
