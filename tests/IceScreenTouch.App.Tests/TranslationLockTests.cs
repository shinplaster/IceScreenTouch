// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using IceScreenTouch.Translations;

namespace IceScreenTouch.App.Tests;

public sealed class TranslationLockTests
{
    private static Dictionary<string, string> Texts(params (string Name, string Text)[] texts) => texts.ToDictionary(t => t.Name, t => t.Text);

    [Fact]
    public void AChangedEnglishTextNamesTheTranslationsToLookAt()
    {
        var record = TranslationLock.Empty();
        var before = Texts(("Same", "a"), ("Changed", "b"), ("Removed", "c"));
        foreach (var name in before.Keys)
        {
            record.Accept("app", "de", name, before);
        }

        Assert.Empty(record.Check("app", "de", before));

        var after = Texts(("Same", "a"), ("Changed", "b!"), ("New", "d"));
        Assert.Equal(
            [("Changed", TranslationState.EnglishChanged), ("New", TranslationState.NotRecorded), ("Removed", TranslationState.EnglishRemoved)],
            record.Check("app", "de", after).Select(p => (p.Name, p.State)).OrderBy(p => p.Name, StringComparer.Ordinal));

        // Another language and another section have their own records.
        Assert.Equal(3, record.Check("app", "es", after).Count);
        Assert.Equal(3, record.Check("guide", "de", after).Count);

        foreach (var name in new[] { "Changed", "New", "Removed" })
        {
            record.Accept("app", "de", name, after);
        }

        Assert.Empty(record.Check("app", "de", after));
        Assert.Throws<ArgumentException>(() => record.Accept("app", "de", "Typo", after));
    }

    [Fact]
    public void TheFileIsSortedAndReadsBack()
    {
        var texts = Texts(("b", "2"), ("a", "1"), ("(top)", "あ"));
        var record = TranslationLock.Empty();
        record.Accept("guide", "ja", "b", texts);
        record.Accept("guide", "ja", "a", texts);
        record.Accept("guide", "ja", "(top)", texts);
        record.Accept("app", "ja", "a", texts);
        var json = record.ToJson();

        Assert.DoesNotContain('\r', json);
        Assert.True(json.IndexOf("\"app\"", StringComparison.Ordinal) < json.IndexOf("\"guide\"", StringComparison.Ordinal));
        Assert.True(json.IndexOf("\"a\"", json.IndexOf("\"guide\"", StringComparison.Ordinal), StringComparison.Ordinal) < json.IndexOf("\"b\"", StringComparison.Ordinal));
        Assert.Equal(json, TranslationLock.Parse(json).ToJson());
        Assert.Empty(TranslationLock.Parse(json).Check("guide", "ja", texts));
        Assert.Throws<InvalidDataException>(() => TranslationLock.Parse("""{ "app": { "ja": { "a": "1", "a": "2" } } }"""));
    }

    [Fact]
    public void TheHashDoesNotDependOnTheLineEndsOfTheCheckout()
    {
        Assert.Equal(TranslationLock.Hash("a\nb"), TranslationLock.Hash("a\r\nb"));
        Assert.NotEqual(TranslationLock.Hash("a\nb"), TranslationLock.Hash("a b"));

        // SHA-256 of "abc" (FIPS 180-2) starts with this: the record stays valid whatever the runtime.
        Assert.Equal("ba7816bf8f01cfea", TranslationLock.Hash("abc"));
    }

    [Fact]
    public void TheListingIsReadByFieldFromAnExportedCsv()
    {
        const string Csv = "\uFEFFField,ID,Type (Type),default,en-us,de-de\r\n"
            + "Description,2,Text,,\"One, \"\"two\"\"\r\nthree\",Eins\r\n"
            + "DesktopScreenshot1,100,Relative path (or URL to file in Partner Center),,a.png,b.png\r\n"
            + "Feature1,700,Text,,,\r\n"
            + "SearchTerm1,900,Text,,phone,handy\r\n"
            + "Title,4,Text,,T,T";

        var en = TranslationSources.Listing(Csv, "en");
        Assert.Equal(["Description", "Title"], en.Keys.Order(StringComparer.Ordinal));
        Assert.Equal("One, \"two\"\nthree", en["Description"].ReplaceLineEndings("\n"));
        Assert.Equal("Eins", TranslationSources.Listing(Csv, "de")["Description"]);
        Assert.Throws<InvalidDataException>(() => TranslationSources.Listing(Csv, "ko"));

        // Two columns of one language: a field that one of them does not have is missing.
        var es = TranslationSources.Listing("Field,ID,Type,default,es-es,es-mx\nTitle,4,Text,,Uno,Dos\nDescription,2,Text,,Tres,\n", "es");
        Assert.Equal([KeyValuePair.Create("Title", "Uno")], es);
    }

    [Theory]
    [InlineData("de-de", "de", true)]
    [InlineData("de", "de", true)]
    [InlineData("pt-br", "pt-BR", true)]
    [InlineData("zh-hans", "zh-Hans", true)]
    [InlineData("zh-CN", "zh-Hans", true)]
    [InlineData("zh-TW", "zh-Hans", false)]
    [InlineData("pt-pt", "pt-BR", false)]
    [InlineData("fr-fr", "en", false)]
    [InlineData("", "en", false)]
    public void ATagWithARegionBelongsToTheLanguageAboveIt(string tag, string language, bool expected) =>
        Assert.Equal(expected, TranslationSources.IsLanguage(tag, language));
}
