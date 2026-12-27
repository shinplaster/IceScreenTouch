// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using System.Text.Json;
using System.Xml;
using IceScreenTouch.App.Resources;
using IceScreenTouch.Translations;

const string Usage = """
    Which translations have to be looked at after the English text changed (docs/translation/README.md).

      check [--store <listing.csv>]
          Lists the translations that do not follow the English text of today: the app and the user guide, or with
          --store the Store listing in a CSV exported from Partner Center. Exit code 1 when there are any.

      accept <app|guide|store> <language> <name>... [--store <listing.csv>]
      accept <app|guide|store> <language> --all [--store <listing.csv>]
          Records that these translations were compared with the English text of today and are right. Do this only
          after looking at them.
    """;

var arguments = args.ToList();
string? csvPath = null;
if (arguments.IndexOf("--store") is var option and >= 0)
{
    if (option + 1 >= arguments.Count)
    {
        return Fail(Usage);
    }

    csvPath = arguments[option + 1];
    arguments.RemoveRange(option, 2);
}

var root = string.Empty;
try
{
    root = TranslationSources.RepositoryRoot(Directory.GetCurrentDirectory());
    var lockPath = TranslationSources.LockPath(root);
    var record = File.Exists(lockPath) ? ReadRecord(lockPath) : TranslationLock.Empty();
    switch (arguments)
    {
        case ["check"]:
            var sections = csvPath is null ? new[] { TranslationSources.App, TranslationSources.Guide } : [TranslationSources.Store];
            var problems = sections
                .SelectMany(s => AppLanguage.Supported.Where(l => l != "en").SelectMany(l => record.Check(s, l, Texts(s, "en"))))
                .ToList();
            var lines = problems.Select(p => p.ToString()).ToList();
            if (csvPath is not null)
            {
                // No test looks at the listing, so a field that a language does not have shows only here.
                lines.AddRange(AppLanguage.Supported.Where(l => l != "en").SelectMany(l =>
                    Texts(TranslationSources.Store, "en").Keys.Except(Texts(TranslationSources.Store, l).Keys).Select(n => $"store {l} {n}: no text")));
            }

            lines.ForEach(Console.WriteLine);
            Console.WriteLine(lines.Count == 0 ? "Every translation follows the English text." : $"{lines.Count} to look at.");
            return lines.Count == 0 ? 0 : 1;

        case ["accept", (TranslationSources.App or TranslationSources.Guide or TranslationSources.Store) and var section, var code, _, ..] when AppLanguage.Normalize(code) != "en":
            // Windows finds the files of "JA" too, but the record would get a second language.
            var language = AppLanguage.Normalize(code) ?? code;
            var english = Texts(section, "en");
            var translated = Texts(section, language);
            var names = arguments.Skip(3).ToList();
            if (names is ["--all"])
            {
                names = [.. record.Check(section, language, english).Select(p => p.Name)];
            }

            // A chapter is named by its English anchor, so a guide is only checked for having as many chapters.
            if (section == TranslationSources.Guide && translated.Count != english.Count)
            {
                return Fail($"the '{language}' guide has {translated.Count} chapters, the English one {english.Count}");
            }

            if (section != TranslationSources.Guide && names.Where(n => english.ContainsKey(n) && !translated.ContainsKey(n)).ToList() is { Count: > 0 } missing)
            {
                return Fail($"no '{language}' text for: {string.Join(", ", missing)}");
            }

            names.ForEach(n => record.Accept(section, language, n, english));
            File.WriteAllText(lockPath, record.ToJson());
            Console.WriteLine($"{names.Count} recorded for '{language}' ({section}).");
            return 0;

        default:
            return Fail(Usage);
    }
}
catch (Exception ex) when (ex is IOException or InvalidDataException or InvalidOperationException or ArgumentException or XmlException)
{
    return Fail(ex.Message);
}

IReadOnlyDictionary<string, string> Texts(string section, string language) => section switch
{
    TranslationSources.App => TranslationSources.Resources(File.ReadAllText(TranslationSources.ResourcePath(root, language))),
    TranslationSources.Guide => TranslationSources.Chapters(File.ReadAllText(TranslationSources.GuidePath(root, language))),
    _ => TranslationSources.Listing(File.ReadAllText(csvPath ?? throw new ArgumentException("the Store texts need --store <listing.csv>")), language),
};

static TranslationLock ReadRecord(string path)
{
    try
    {
        return TranslationLock.Parse(File.ReadAllText(path));
    }
    catch (JsonException ex)
    {
        throw new InvalidDataException($"{path} is not valid JSON (a merge conflict?): {ex.Message}", ex);
    }
}

static int Fail(string message)
{
    Console.Error.WriteLine(message);
    return 2;
}
