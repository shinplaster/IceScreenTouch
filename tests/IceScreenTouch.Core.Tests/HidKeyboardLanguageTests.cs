// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using System.Globalization;
using IceScreenTouch.Core;

namespace IceScreenTouch.Core.Tests;

/// <summary>
/// The layouts of the German and Spanish keyboards of iOS, compared with what the devices typed for every key position
/// (Data/device-keyboards.tsv, made from the recordings and not from the tables in the code), and US and JIS compared with
/// what they were before (Data/us-jis-keys.tsv).
/// </summary>
public class HidKeyboardLanguageTests
{
    private const byte Shift = HidModifiers.LeftShift;
    private const byte Option = HidModifiers.LeftAlt;

    // What the German, Spanish and Latin American layouts of Windows type besides ASCII, as far as the devices can.
    private const string PcLetters = "äöüÄÖÜßñÑçÇ€§°µ¿¡ºª·¬";

    private static readonly HidKeyboardLayout[] Languages = [HidKeyboardLayout.German, HidKeyboardLayout.SpanishSpain, HidKeyboardLayout.SpanishMexico];

    private static readonly List<(HidKeyboardLayout Layout, HidKey Key, string Got, bool Dead)> Recorded = [.. Lines("device-keyboards.tsv")
        .Select(f => (Enum.Parse<HidKeyboardLayout>(f[0]), Key(f[1]), Text(f[2]), f[3] == "dead"))];

    public static TheoryData<HidKeyboardLayout> LanguageLayouts => [.. Languages];

    private static IEnumerable<string[]> Lines(string file) =>
        File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Data", file)).Where(l => l.Length > 0 && l[0] != '#').Select(l => l.Split('\t'));

    private static HidKey Key(string text) =>
        new(byte.Parse(text[3..], NumberStyles.HexNumber, CultureInfo.InvariantCulture), byte.Parse(text[..2], NumberStyles.HexNumber, CultureInfo.InvariantCulture));

    private static string Text(string codePoints) =>
        string.Concat(codePoints.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(c => (char)int.Parse(c, NumberStyles.HexNumber, CultureInfo.InvariantCulture)));

    private static (string Got, bool Dead) On(HidKeyboardLayout layout, HidKey key)
    {
        var (_, _, got, dead) = Assert.Single(Recorded, r => r.Layout == layout && r.Key == key);
        return (got, dead);
    }

    private static string Presses(char c, HidKeyboardLayout layout) =>
        !HidKeyboard.TryMapPresses(c, layout, out var first, out var second) ? "-"
        : second is { } next ? $"{Show(first)} {Show(next)}"
        : Show(first);

    private static string Show(HidKey key) => $"{key.Modifiers:X2}:{key.Usage:X2}";

    [Fact]
    public void TheRecordingHasEveryPosition()
    {
        Assert.Equal(3 * 49 * 4, Recorded.Count);
        Assert.All(Languages, l => Assert.Equal(49 * 4, Recorded.Where(r => r.Layout == l).Select(r => r.Key).Distinct().Count()));
    }

    [Theory]
    [MemberData(nameof(LanguageLayouts))]
    public void EveryCharacterIsWhatTheDeviceTypedForItsKeys(HidKeyboardLayout layout)
    {
        var single = 0;
        for (var i = 0x21; i <= 0xFFFF; i++)
        {
            var c = (char)i;
            if (!HidKeyboard.TryMapPresses(c, layout, out var first, out var second))
            {
                Assert.False(HidKeyboard.TryMap(c, layout, out _));
                continue;
            }

            Assert.Equal(second is null, HidKeyboard.TryMap(c, layout, out var key));
            var (got, dead) = On(layout, first);
            if (second is not { } next)
            {
                Assert.Equal(first, key);
                Assert.Equal((c.ToString(), false), (got, dead));
                single++;
                continue;
            }

            // Two presses: a dead key of the device, then Space for the symbol alone or the plain letter for an accent.
            Assert.True(dead, $"{layout}: {c}");
            if (next == new HidKey(HidKeyboard.Space))
            {
                Assert.Equal(c.ToString(), got);
                continue;
            }

            var letter = On(layout, next);
            Assert.False(letter.Dead);
            Assert.Equal(c.ToString().Normalize(System.Text.NormalizationForm.FormD), letter.Got + Combining(got));
        }

        Assert.InRange(single, 100, 196);
    }

    private static string Combining(string symbol) => symbol switch
    {
        "`" => "\u0300",
        "´" => "\u0301",
        "^" => "\u0302",
        "~" => "\u0303",
        "¨" => "\u0308",
        _ => "?",
    };

    [Theory]
    [MemberData(nameof(LanguageLayouts))]
    public void NoCharacterThatTheDeviceTypesIsMissing(HidKeyboardLayout layout)
    {
        var wanted = Enumerable.Range('!', '~' - '!' + 1).Select(i => (char)i).Concat(PcLetters);
        foreach (var c in wanted.Where(c => Recorded.Any(r => r.Layout == layout && r.Got == c.ToString())))
        {
            Assert.True(HidKeyboard.TryMapPresses(c, layout, out _, out _), $"{layout}: {c}");
        }
    }

    [Theory]
    [MemberData(nameof(LanguageLayouts))]
    public void TheReverseIsWhatTheDeviceTyped(HidKeyboardLayout layout)
    {
        var known = 0;
        foreach (var (_, key, got, _) in Recorded.Where(r => r.Layout == layout))
        {
            if (HidKeyboard.TryChar(key, layout, out var c))
            {
                Assert.Equal(got, c.ToString());
                known++;
            }
        }

        // Without Option: every position, the keys that are there twice (0x32, and 0x64 on Spanish (Mexico)) as well.
        Assert.All(
            Recorded.Where(r => r.Layout == layout && (r.Key.Modifiers & Option) == 0),
            r => Assert.True(HidKeyboard.TryChar(r.Key, layout, out _), $"{layout}: {r.Key}"));
        Assert.True(known > 98);
        Assert.True(HidKeyboard.TryChar(new HidKey(HidKeyboard.Space), layout, out var space) && space == ' ');

        // The right-hand modifiers count as well, Command does not.
        Assert.True(HidKeyboard.TryChar(new HidKey(0x08, HidModifiers.RightAlt | HidModifiers.LeftGui), layout, out var euro));
        Assert.Equal('€', euro);
    }

    [Theory]
    [InlineData(HidKeyboardLayout.German, "yz-_@äöüÄÖÜß€", "00:1D 00:1C 00:38 02:38 04:0F 00:34 00:33 00:2F 02:34 02:33 02:2F 00:2D 04:08")]
    [InlineData(HidKeyboardLayout.SpanishSpain, "yz-_@ñÑ¿¡€", "00:1C 00:1D 00:38 02:38 04:1F 00:33 02:33 02:2E 00:2E 04:08")]
    [InlineData(HidKeyboardLayout.SpanishSpain, "áéíóúü", "00:34 00:04 00:34 00:08 00:34 00:0C 00:34 00:12 00:34 00:18 02:34 00:18")]
    [InlineData(HidKeyboardLayout.SpanishMexico, "yz-_@ñÑ¿¡€", "00:1C 00:1D 00:38 02:38 04:14 00:33 02:33 00:2E 02:2E 04:08")]
    [InlineData(HidKeyboardLayout.SpanishMexico, "áéíóúü", "00:2F 00:04 00:2F 00:08 00:2F 00:0C 00:2F 00:12 00:2F 00:18 02:2F 00:18")]
    public void TheCharactersEachLanguageNeedsUseTheKeysThatWorkedOnTheDevices(HidKeyboardLayout layout, string text, string keys) =>
        Assert.Equal(keys, string.Join(' ', text.Select(c => Presses(c, layout))));

    [Theory]
    [InlineData(HidKeyboardLayout.German, '^', "00:64 00:2C")]
    [InlineData(HidKeyboardLayout.German, '~', "04:11 00:2C")]
    [InlineData(HidKeyboardLayout.German, 'é', "00:2E 00:08")]
    [InlineData(HidKeyboardLayout.German, 'ñ', "04:11 00:11")]
    [InlineData(HidKeyboardLayout.German, 'ý', "00:2E 00:1D")]
    [InlineData(HidKeyboardLayout.SpanishSpain, 'Á', "00:34 02:04")]
    [InlineData(HidKeyboardLayout.SpanishSpain, '´', "04:2D")]
    [InlineData(HidKeyboardLayout.SpanishSpain, '~', "04:33 00:2C")]
    [InlineData(HidKeyboardLayout.SpanishMexico, '´', "00:2F 00:2C")]
    [InlineData(HidKeyboardLayout.SpanishMexico, '^', "06:34")]
    [InlineData(HidKeyboardLayout.Us, 'é', "-")]
    [InlineData(HidKeyboardLayout.Jis, 'ä', "-")]
    [InlineData(HidKeyboardLayout.Us, '^', "02:23")]
    public void AccentsAndDeadSymbolsTakeTwoPresses(HidKeyboardLayout layout, char c, string keys) =>
        Assert.Equal(keys, Presses(c, layout));

    [Fact]
    public void AsciiIsCompleteExceptTheAngleBracketsInMexico()
    {
        foreach (var layout in Languages)
        {
            var missing = Enumerable.Range(' ', '~' - ' ' + 1).Select(i => (char)i).Where(c => !HidKeyboard.TryMapPresses(c, layout, out _, out _));
            Assert.Equal(layout == HidKeyboardLayout.SpanishMexico ? "<>" : string.Empty, string.Concat(missing));
            Assert.True(HidKeyboard.TryMap('\n', layout, out var enter) && enter == new HidKey(HidKeyboard.Enter));
            Assert.True(HidKeyboard.TryMap('\t', layout, out var tab) && tab == new HidKey(HidKeyboard.Tab));
        }
    }

    [Theory]
    [MemberData(nameof(LanguageLayouts))]
    public void LettersThatIosMayNotComposeAreNotTried(HidKeyboardLayout layout)
    {
        foreach (var c in "ẞ²³ŵćřŸ¥あ\r")
        {
            Assert.Equal("-", Presses(c, layout));
        }
    }

    [Fact]
    public void UsAndJisAreAsTheyWereBefore()
    {
        var before = Lines("us-jis-keys.tsv").ToDictionary(f => (Enum.Parse<HidKeyboardLayout>(f[0]), Text(f[1])[0]), f => Key(f[2]));
        Assert.Equal(98 + 97, before.Count);
        foreach (var layout in (HidKeyboardLayout[])[HidKeyboardLayout.Us, HidKeyboardLayout.Jis])
        {
            var reverse = new Dictionary<HidKey, char>();
            for (var i = 0; i <= 0xFFFF; i++)
            {
                var c = (char)i;
                var expected = before.TryGetValue((layout, c), out var key);
                Assert.Equal(expected, HidKeyboard.TryMap(c, layout, out var now));
                Assert.Equal(expected, HidKeyboard.TryMapPresses(c, layout, out var first, out var second));
                Assert.Null(second);
                Assert.Equal(key, now);
                Assert.Equal(key, first);
                Assert.Equal(expected && c >= ' ', HidKeyboard.TryParse("cmd+" + c, layout, out var command) && c >= ' ');
                if (expected && c >= ' ')
                {
                    Assert.Equal(key with { Modifiers = (byte)(key.Modifiers | HidModifiers.LeftGui) }, command);
                    reverse.TryAdd(key, c);
                }
            }

            // The reverse looks at Shift only, whatever else is held.
            for (var bits = 0; bits <= 0xFF; bits++)
            {
                var shift = (bits & (HidModifiers.LeftShift | HidModifiers.RightShift)) != 0 ? Shift : (byte)0;
                for (var usage = 0; usage <= 0xFF; usage++)
                {
                    var known = reverse.TryGetValue(new HidKey((byte)usage, shift), out var expected);
                    Assert.Equal(known, HidKeyboard.TryChar(new HidKey((byte)usage, (byte)bits), layout, out var c));
                    Assert.Equal(expected, c);
                }
            }
        }
    }

    [Fact]
    public void DeadKeysComposeAsInTheWindowsLayouts()
    {
        Assert.Equal("áéíóúýç", Compose('´', "aeiouyc"));
        Assert.Equal("ÁÉÍÓÚÝÇ", Compose('\'', "AEIOUYC"));
        Assert.Equal("àèìòù", Compose('`', "aeiou"));
        Assert.Equal("âêîôû", Compose('^', "aeiou"));
        Assert.Equal("äëïöüÿ", Compose('¨', "aeiouy"));
        Assert.Equal("ÄËÏÖÜŸ", Compose('"', "AEIOUY"));
        Assert.Equal("ãñõ", Compose('~', "ano"));
        Assert.Equal("???", Compose('´', "sn´"));
        Assert.Equal("??", Compose('~', "e "));

        static string Compose(char dead, string letters) =>
            string.Concat(letters.Select(l => DeadKeyComposition.TryCompose(dead, l, out var c) ? c : '?'));
    }
}
