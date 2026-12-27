// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using System.Globalization;
using System.Text;
using System.Xml.Linq;

namespace IceScreenTouch.Translations;

/// <summary>Where the texts are: the resources of the app, the user guides and the CSV that Partner Center exports.</summary>
public static class TranslationSources
{
    /// <summary>The section of the app's resources (Strings*.resx).</summary>
    public const string App = "app";

    /// <summary>The section of the user guides (docs/USER-GUIDE*.md), by chapter.</summary>
    public const string Guide = "guide";

    /// <summary>The section of the Store listing (an exported CSV, not in the repository), by field.</summary>
    public const string Store = "store";

    /// <summary>The nearest folder at or above <paramref name="start"/> that has IceScreenTouch.slnx.</summary>
    public static string RepositoryRoot(string start)
    {
        for (var dir = new DirectoryInfo(start); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "IceScreenTouch.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new InvalidOperationException("IceScreenTouch.slnx was not found above " + start);
    }

    /// <summary>The record file.</summary>
    public static string LockPath(string root) => Path.Combine(root, "docs", "translation", "translations.lock.json");

    /// <summary>The resource file of a language.</summary>
    public static string ResourcePath(string root, string language) =>
        Path.Combine(root, "src", "IceScreenTouch.App", "Resources", language == "en" ? "Strings.resx" : $"Strings.{language}.resx");

    /// <summary>The user guide of a language.</summary>
    public static string GuidePath(string root, string language) =>
        Path.Combine(root, "docs", language == "en" ? "USER-GUIDE.md" : $"USER-GUIDE.{language}.md");

    /// <summary>
    /// True when a tag of the Store or of the package manifest belongs to a language of the app: the same one, or one below
    /// it (<c>de-de</c> and <c>de</c>, <c>zh-CN</c> and <c>zh-Hans</c>).
    /// </summary>
    public static bool IsLanguage(string tag, string language)
    {
        for (var culture = CultureInfo.GetCultureInfo(tag); culture.Name.Length > 0; culture = culture.Parent)
        {
            if (string.Equals(culture.Name, language, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>The texts of a resource file by name.</summary>
    public static IReadOnlyDictionary<string, string> Resources(string xml) =>
        XDocument.Parse(xml, LoadOptions.PreserveWhitespace).Root!.Elements("data")
            .ToDictionary(d => (string)d.Attribute("name")!, d => (string?)d.Element("value") ?? string.Empty, StringComparer.Ordinal);

    /// <summary>The chapters of a guide by anchor.</summary>
    public static IReadOnlyDictionary<string, string> Chapters(string markdown) =>
        GuideDocument.Parse(markdown).Chapters.ToDictionary(c => c.Anchor, c => c.Text, StringComparer.Ordinal);

    /// <summary>
    /// The texts of one language of the listing CSV by field name (columns Field, ID, Type, default, then one per language
    /// such as <c>de-de</c>). Empty fields, pictures and switches are left out, and so are the search terms, which every
    /// language chooses for itself. Of a language with several columns (<c>es-es</c>, <c>es-mx</c>) the first one is read, and
    /// only the fields that all of them have.
    /// </summary>
    public static IReadOnlyDictionary<string, string> Listing(string csv, string language)
    {
        var rows = CsvRows(csv.TrimStart('\uFEFF'));
        var header = rows[0];
        var columns = Enumerable.Range(4, Math.Max(0, header.Count - 4))
            .Where(i => IsLanguage(header[i], language)).ToList();
        if (columns.Count == 0)
        {
            throw new InvalidDataException($"the CSV has no column for '{language}': {string.Join(", ", header)}");
        }

        return rows.Skip(1)
            .Where(r => r.Count > columns[^1] && r[2] == "Text" && !r[0].StartsWith("SearchTerm", StringComparison.Ordinal) && columns.All(c => r[c].Length > 0))
            .ToDictionary(r => r[0], r => r[columns[0]], StringComparer.Ordinal);
    }

    // CSV with quoted fields that may hold commas, line ends and doubled quotes.
    private static List<List<string>> CsvRows(string csv)
    {
        var rows = new List<List<string>>();
        var row = new List<string>();
        var field = new StringBuilder();
        var quoted = false;
        for (var i = 0; i < csv.Length; i++)
        {
            var c = csv[i];
            if (quoted)
            {
                if (c != '"')
                {
                    field.Append(c);
                }
                else if (i + 1 < csv.Length && csv[i + 1] == '"')
                {
                    field.Append('"');
                    i++;
                }
                else
                {
                    quoted = false;
                }
            }
            else if (c == '"')
            {
                quoted = true;
            }
            else if (c is ',' or '\n')
            {
                row.Add(field.ToString());
                field.Clear();
                if (c == '\n')
                {
                    rows.Add(row);
                    row = [];
                }
            }
            else if (c != '\r')
            {
                field.Append(c);
            }
        }

        if (quoted)
        {
            throw new InvalidDataException("the CSV ends inside a quoted field");
        }

        if (field.Length > 0 || row.Count > 0)
        {
            row.Add(field.ToString());
            rows.Add(row);
        }

        return rows.Count > 0 ? rows : throw new InvalidDataException("the CSV is empty");
    }
}
