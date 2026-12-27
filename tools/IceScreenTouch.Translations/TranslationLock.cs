// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace IceScreenTouch.Translations;

/// <summary>Why a translation has to be looked at.</summary>
public enum TranslationState
{
    /// <summary>The English text is new (or the translation was never recorded).</summary>
    NotRecorded,

    /// <summary>The English text changed after the translation was recorded.</summary>
    EnglishChanged,

    /// <summary>The English text is gone; the record (and the translation) can go too.</summary>
    EnglishRemoved,
}

/// <summary>A translation that does not follow the English text of today.</summary>
/// <param name="Section">What it belongs to: <c>app</c>, <c>guide</c> or <c>store</c>.</param>
/// <param name="Language">Language code of the translation.</param>
/// <param name="Name">Name of the text (resource name, chapter anchor or Store field).</param>
/// <param name="State">What is wrong.</param>
public sealed record TranslationProblem(string Section, string Language, string Name, TranslationState State)
{
    /// <summary>One line for the console and for a failed test.</summary>
    public override string ToString() => $"{Section} {Language} {Name}: " + State switch
    {
        TranslationState.NotRecorded => "new English text, the translation is not recorded",
        TranslationState.EnglishChanged => "the English text changed after it was translated",
        _ => "the English text is gone, its record is left",
    };
}

/// <summary>
/// The record of what each translation was made from: per section, language and text, a hash of the English text. A changed
/// English text no longer matches, which names the translations to look at.
/// </summary>
public sealed class TranslationLock
{
    // section -> language -> name -> hash; sorted, so that the file changes only where the texts did.
    private readonly SortedDictionary<string, SortedDictionary<string, SortedDictionary<string, string>>> _sections;

    private TranslationLock(SortedDictionary<string, SortedDictionary<string, SortedDictionary<string, string>>> sections) => _sections = sections;

    /// <summary>A record without entries.</summary>
    public static TranslationLock Empty() => new(new(StringComparer.Ordinal));

    /// <summary>The hash of a text: the first 16 hex digits of its SHA-256, with LF line ends (a checkout may have CRLF).</summary>
    public static string Hash(string text) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text.ReplaceLineEndings("\n"))))[..16];

    /// <summary>Reads the JSON written by <see cref="ToJson"/>.</summary>
    public static TranslationLock Parse(string json)
    {
        var result = Empty();
        using var document = JsonDocument.Parse(json);
        foreach (var section in document.RootElement.EnumerateObject().Where(p => p.Value.ValueKind == JsonValueKind.Object))
        {
            foreach (var language in section.Value.EnumerateObject())
            {
                var entries = result.Entries(section.Name, language.Name);
                foreach (var entry in language.Value.EnumerateObject())
                {
                    // Two entries of one name are the trace of a bad merge: neither can be trusted.
                    if (!entries.TryAdd(entry.Name, entry.Value.GetString() ?? string.Empty))
                    {
                        throw new InvalidDataException($"the record has '{section.Name} {language.Name} {entry.Name}' twice");
                    }
                }
            }
        }

        return result;
    }

    /// <summary>The file text: indented, sorted, LF line ends.</summary>
    public string ToJson()
    {
        using var stream = new MemoryStream();
        var options = new JsonWriterOptions { Indented = true, NewLine = "\n", Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
        using (var json = new Utf8JsonWriter(stream, options))
        {
            json.WriteStartObject();
            json.WriteString("about", "Hash of the English text each translation was made from. Written by tools/IceScreenTouch.Translations; see README.md.");
            foreach (var (section, languages) in _sections)
            {
                json.WriteStartObject(section);
                foreach (var (language, entries) in languages)
                {
                    json.WriteStartObject(language);
                    foreach (var (name, hash) in entries)
                    {
                        json.WriteString(name, hash);
                    }

                    json.WriteEndObject();
                }

                json.WriteEndObject();
            }

            json.WriteEndObject();
        }

        return Encoding.UTF8.GetString(stream.ToArray()) + "\n";
    }

    /// <summary>The languages recorded for a section.</summary>
    public IReadOnlyCollection<string> Languages(string section) => _sections.TryGetValue(section, out var languages) ? languages.Keys : [];

    /// <summary>The translations of one language that do not follow <paramref name="english"/>.</summary>
    public IReadOnlyList<TranslationProblem> Check(string section, string language, IReadOnlyDictionary<string, string> english)
    {
        ArgumentNullException.ThrowIfNull(english);
        IReadOnlyDictionary<string, string> recorded =
            _sections.TryGetValue(section, out var languages) && languages.TryGetValue(language, out var entries) ? entries : new Dictionary<string, string>();
        var problems = new List<TranslationProblem>();
        foreach (var (name, text) in english)
        {
            if (!recorded.TryGetValue(name, out var hash))
            {
                problems.Add(new(section, language, name, TranslationState.NotRecorded));
            }
            else if (hash != Hash(text))
            {
                problems.Add(new(section, language, name, TranslationState.EnglishChanged));
            }
        }

        problems.AddRange(recorded.Keys.Where(n => !english.ContainsKey(n)).Select(n => new TranslationProblem(section, language, n, TranslationState.EnglishRemoved)));
        return problems;
    }

    /// <summary>
    /// Records that the translation of <paramref name="name"/> follows the English text of today; an English text that is
    /// gone loses its record.
    /// </summary>
    public void Accept(string section, string language, string name, IReadOnlyDictionary<string, string> english)
    {
        ArgumentNullException.ThrowIfNull(english);
        var entries = Entries(section, language);
        if (english.TryGetValue(name, out var text))
        {
            entries[name] = Hash(text);
        }
        else if (!entries.Remove(name))
        {
            throw new ArgumentException($"there is no text '{name}' in '{section}'", nameof(name));
        }
    }

    private SortedDictionary<string, string> Entries(string section, string language)
    {
        if (!_sections.TryGetValue(section, out var languages))
        {
            _sections[section] = languages = new(StringComparer.Ordinal);
        }

        if (!languages.TryGetValue(language, out var entries))
        {
            languages[language] = entries = new(StringComparer.Ordinal);
        }

        return entries;
    }
}
