// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using System.Collections.Frozen;
using System.Globalization;

namespace IceScreenTouch.Core;

/// <summary>One key press on the HID keyboard: a Keyboard/Keypad page usage plus the modifiers held with it.</summary>
/// <param name="Usage">Keyboard/Keypad page (0x07) usage, for example 0x04 = A.</param>
/// <param name="Modifiers">Modifier bits (<see cref="HidModifiers"/>).</param>
public readonly record struct HidKey(byte Usage, byte Modifiers = 0);

/// <summary>Modifier bits of the keyboard report (byte 0).</summary>
public static class HidModifiers
{
    public const byte LeftControl = 0x01;
    public const byte LeftShift = 0x02;
    public const byte LeftAlt = 0x04;
    public const byte LeftGui = 0x08;
    public const byte RightControl = 0x10;
    public const byte RightShift = 0x20;
    public const byte RightAlt = 0x40;
    public const byte RightGui = 0x80;
}

/// <summary>
/// The layout the device reads the HID keyboard with. HID sends key positions, so the same usage types different
/// characters on each. iPhone and iPad use the layout of the keyboard language selected on them (2026-12-27); the
/// English, Japanese and Korean keyboards read the keys as US.
/// </summary>
public enum HidKeyboardLayout
{
    /// <summary>US (ANSI) layout.</summary>
    Us,

    /// <summary>Japanese (JIS) layout.</summary>
    Jis,

    /// <summary>The German keyboard of iOS (QWERTZ, symbols on Option).</summary>
    German,

    /// <summary>The Spanish (Spain) keyboard of iOS.</summary>
    SpanishSpain,

    /// <summary>The Spanish (Mexico) keyboard of iOS.</summary>
    SpanishMexico,
}

/// <summary>Keyboard/Keypad page usages and the mapping from text to key presses.</summary>
public static class HidKeyboard
{
    public const byte Enter = 0x28;
    public const byte Escape = 0x29;
    public const byte Backspace = 0x2A;
    public const byte Tab = 0x2B;
    public const byte Space = 0x2C;
    public const byte CapsLock = 0x39;
    public const byte Delete = 0x4C;
    public const byte RightArrow = 0x4F;
    public const byte LeftArrow = 0x50;
    public const byte DownArrow = 0x51;
    public const byte UpArrow = 0x52;

    /// <summary>JIS "ro" key (International1): backslash, shifted underscore.</summary>
    public const byte International1 = 0x87;

    /// <summary>JIS yen key (International3): yen, shifted vertical bar.</summary>
    public const byte International3 = 0x89;

    /// <summary>LANG1: kana on a Japanese Mac keyboard (Hangul/English toggle on Korean).</summary>
    public const byte Lang1 = 0x90;

    /// <summary>LANG2: eisu (alphanumeric) on a Japanese Mac keyboard.</summary>
    public const byte Lang2 = 0x91;

    private const byte S = HidModifiers.LeftShift;

    // Option on the device.
    private const byte O = HidModifiers.LeftAlt;

    // Symbols that differ between the layouts. Letters, digits and whitespace are shared.
    private static readonly FrozenDictionary<char, HidKey> UsSymbols = new Dictionary<char, HidKey>
    {
        ['!'] = new(0x1E, S), ['@'] = new(0x1F, S), ['#'] = new(0x20, S), ['$'] = new(0x21, S), ['%'] = new(0x22, S),
        ['^'] = new(0x23, S), ['&'] = new(0x24, S), ['*'] = new(0x25, S), ['('] = new(0x26, S), [')'] = new(0x27, S),
        ['-'] = new(0x2D), ['_'] = new(0x2D, S), ['='] = new(0x2E), ['+'] = new(0x2E, S),
        ['['] = new(0x2F), ['{'] = new(0x2F, S), [']'] = new(0x30), ['}'] = new(0x30, S),
        ['\\'] = new(0x31), ['|'] = new(0x31, S), [';'] = new(0x33), [':'] = new(0x33, S),
        ['\''] = new(0x34), ['"'] = new(0x34, S), ['`'] = new(0x35), ['~'] = new(0x35, S),
        [','] = new(0x36), ['<'] = new(0x36, S), ['.'] = new(0x37), ['>'] = new(0x37, S),
        ['/'] = new(0x38), ['?'] = new(0x38, S),
    }.ToFrozenDictionary();

    private static readonly FrozenDictionary<char, HidKey> JisSymbols = new Dictionary<char, HidKey>
    {
        ['!'] = new(0x1E, S), ['"'] = new(0x1F, S), ['#'] = new(0x20, S), ['$'] = new(0x21, S), ['%'] = new(0x22, S),
        ['&'] = new(0x23, S), ['\''] = new(0x24, S), ['('] = new(0x25, S), [')'] = new(0x26, S),
        ['-'] = new(0x2D), ['='] = new(0x2D, S), ['^'] = new(0x2E), ['~'] = new(0x2E, S),
        ['@'] = new(0x2F), ['`'] = new(0x2F, S), ['['] = new(0x30), ['{'] = new(0x30, S),
        [']'] = new(0x32), ['}'] = new(0x32, S), [';'] = new(0x33), ['+'] = new(0x33, S),
        [':'] = new(0x34), ['*'] = new(0x34, S),
        [','] = new(0x36), ['<'] = new(0x36, S), ['.'] = new(0x37), ['>'] = new(0x37, S),
        ['/'] = new(0x38), ['?'] = new(0x38, S),
        ['\\'] = new(International1), ['_'] = new(International1, S),
        ['¥'] = new(International3), ['|'] = new(International3, S),
    }.ToFrozenDictionary();

    // Measured on iPhone and iPad with the German keyboard selected and the default hardware layout (2026-12-27).
    // "Keys" type the character at once; "DeadKeys" wait on the device for the next key.
    private static readonly FrozenDictionary<char, HidKey> GermanKeys = new Dictionary<char, HidKey>
    {
        ['@'] = new(0x0F, O), ['z'] = new(0x1C), ['Z'] = new(0x1C, S), ['y'] = new(0x1D), ['Y'] = new(0x1D, S),
        ['!'] = new(0x1E, S), ['"'] = new(0x1F, S), ['$'] = new(0x21, S), ['%'] = new(0x22, S), ['['] = new(0x22, O),
        ['&'] = new(0x23, S), [']'] = new(0x23, O), ['/'] = new(0x24, S), ['|'] = new(0x24, O), ['\\'] = new(0x24, S | O),
        ['('] = new(0x25, S), ['{'] = new(0x25, O), [')'] = new(0x26, S), ['}'] = new(0x26, O), ['='] = new(0x27, S),
        ['?'] = new(0x2D, S), ['+'] = new(0x30), ['*'] = new(0x30, S), ['#'] = new(0x31), ['\''] = new(0x31, S),
        ['<'] = new(0x35), ['>'] = new(0x35, S), [','] = new(0x36), [';'] = new(0x36, S), ['.'] = new(0x37),
        [':'] = new(0x37, S), ['-'] = new(0x38), ['_'] = new(0x38, S), ['ç'] = new(0x06, O), ['Ç'] = new(0x06, S | O),
        ['€'] = new(0x08, O), ['Ï'] = new(0x09, S | O), ['Ì'] = new(0x0A, S | O), ['ª'] = new(0x0B, O),
        ['Ó'] = new(0x0B, S | O), ['Û'] = new(0x0C, S | O), ['º'] = new(0x0D, O), ['µ'] = new(0x10, O),
        ['Í'] = new(0x16, S | O), ['Á'] = new(0x18, S | O), ['Ù'] = new(0x1B, S | O), ['¡'] = new(0x1E, O),
        ['¬'] = new(0x1E, S | O), ['§'] = new(0x20, S), ['·'] = new(0x26, S | O), ['ß'] = new(0x2D), ['¿'] = new(0x2D, O),
        ['ü'] = new(0x2F), ['Ü'] = new(0x2F, S), ['ö'] = new(0x33), ['Ö'] = new(0x33, S), ['ä'] = new(0x34),
        ['Ä'] = new(0x34, S), ['°'] = new(0x64, S),
    }.ToFrozenDictionary();

    private static readonly FrozenDictionary<char, HidKey> GermanDeadKeys = new Dictionary<char, HidKey>
    {
        ['~'] = new(0x11, O), ['¨'] = new(0x18, O), ['´'] = new(0x2E), ['`'] = new(0x2E, S), ['^'] = new(0x64),
    }.ToFrozenDictionary();

    // Measured on iPhone and iPad with the Spanish (Spain) keyboard selected and the default hardware layout (2026-12-27).
    private static readonly FrozenDictionary<char, HidKey> SpanishSpainKeys = new Dictionary<char, HidKey>
    {
        ['!'] = new(0x1E, S), ['|'] = new(0x1E, O), ['"'] = new(0x1F, S), ['@'] = new(0x1F, O), ['#'] = new(0x20, O),
        ['$'] = new(0x21, S), ['%'] = new(0x22, S), ['&'] = new(0x23, S), ['/'] = new(0x24, S), ['('] = new(0x25, S),
        [')'] = new(0x26, S), ['='] = new(0x27, S), ['\''] = new(0x2D), ['?'] = new(0x2D, S), ['['] = new(0x2F, O),
        ['+'] = new(0x30), ['*'] = new(0x30, S), [']'] = new(0x30, O), ['}'] = new(0x31, O), ['{'] = new(0x34, O),
        ['<'] = new(0x35), ['>'] = new(0x35, S), [','] = new(0x36), [';'] = new(0x36, S), ['.'] = new(0x37),
        [':'] = new(0x37, S), ['-'] = new(0x38), ['_'] = new(0x38, S), ['\\'] = new(0x64, O), ['ß'] = new(0x05, O),
        ['€'] = new(0x08, O), ['§'] = new(0x0E, O), ['µ'] = new(0x10, O), ['·'] = new(0x20, S), ['¬'] = new(0x23, O),
        ['´'] = new(0x2D, O), ['¡'] = new(0x2E), ['¿'] = new(0x2E, S), ['ç'] = new(0x31), ['Ç'] = new(0x31, S),
        ['ñ'] = new(0x33), ['Ñ'] = new(0x33, S), ['º'] = new(0x64), ['ª'] = new(0x64, S), ['°'] = new(0x64, S | O),
    }.ToFrozenDictionary();

    private static readonly FrozenDictionary<char, HidKey> SpanishSpainDeadKeys = new Dictionary<char, HidKey>
    {
        ['`'] = new(0x2F), ['^'] = new(0x2F, S), ['~'] = new(0x33, O), ['´'] = new(0x34), ['¨'] = new(0x34, S),
    }.ToFrozenDictionary();

    // Measured on iPad only, with the Spanish (Mexico) keyboard selected and the default hardware layout (2026-12-27).
    // It has no position for '<' and '>'.
    private static readonly FrozenDictionary<char, HidKey> SpanishMexicoKeys = new Dictionary<char, HidKey>
    {
        ['@'] = new(0x14, O), ['!'] = new(0x1E, S), ['"'] = new(0x1F, S), ['#'] = new(0x20, S), ['$'] = new(0x21, S),
        ['%'] = new(0x22, S), ['&'] = new(0x23, S), ['/'] = new(0x24, S), ['('] = new(0x25, S), [')'] = new(0x26, S),
        ['='] = new(0x27, S), ['\''] = new(0x2D), ['?'] = new(0x2D, S), ['\\'] = new(0x2D, O), ['+'] = new(0x30),
        ['*'] = new(0x30, S), ['}'] = new(0x31), [']'] = new(0x31, S), ['`'] = new(0x31, S | O), ['~'] = new(0x33, O),
        ['{'] = new(0x34), ['['] = new(0x34, S), ['^'] = new(0x34, S | O), ['|'] = new(0x35), [','] = new(0x36),
        [';'] = new(0x36, S), ['.'] = new(0x37), [':'] = new(0x37, S), ['-'] = new(0x38), ['_'] = new(0x38, S),
        ['ç'] = new(0x06, O), ['Ç'] = new(0x06, S | O), ['€'] = new(0x08, O), ['µ'] = new(0x10, O), ['ß'] = new(0x16, O),
        ['¨'] = new(0x18, S | O), ['§'] = new(0x23, O), ['ª'] = new(0x26, O), ['·'] = new(0x26, S | O),
        ['º'] = new(0x27, O), ['¿'] = new(0x2E), ['¡'] = new(0x2E, S), ['ñ'] = new(0x33), ['Ñ'] = new(0x33, S),
        ['°'] = new(0x35, S), ['¬'] = new(0x35, O),
    }.ToFrozenDictionary();

    private static readonly FrozenDictionary<char, HidKey> SpanishMexicoDeadKeys = new Dictionary<char, HidKey>
    {
        ['~'] = new(0x11, O), ['´'] = new(0x2F), ['¨'] = new(0x2F, S), ['`'] = new(0x31, O), ['^'] = new(0x34, O),
    }.ToFrozenDictionary();

    // The accented letters typed as the device's dead key and then the letter, on the layouts that have no key for them.
    // Only these: a letter that iOS does not compose would arrive as two characters without anyone noticing. The Spanish
    // vowels with an acute accent and the u with a diaeresis are verified on devices; the others follow the same rule.
    private const string ComposedLetters = "ÀÁÂÃÄÈÉÊËÌÍÎÏÑÒÓÔÕÖÙÚÛÜÝàáâãäèéêëìíîïñòóôõöùúûüýÿ";

    private static readonly FrozenDictionary<string, byte> Names = BuildNames();

    // After the tables above: static fields are initialized in this order.
    private static readonly FrozenDictionary<HidKeyboardLayout, LanguageLayout> LanguageLayouts = new Dictionary<HidKeyboardLayout, LanguageLayout>
    {
        [HidKeyboardLayout.German] = LanguageLayout.Create(GermanKeys, GermanDeadKeys),
        [HidKeyboardLayout.SpanishSpain] = LanguageLayout.Create(SpanishSpainKeys, SpanishSpainDeadKeys),
        [HidKeyboardLayout.SpanishMexico] = LanguageLayout.Create(SpanishMexicoKeys, SpanishMexicoDeadKeys, (0x64, 0x35)),
    }.ToFrozenDictionary();

    private static readonly FrozenDictionary<HidKey, char> UsChars = BuildReverse(HidKeyboardLayout.Us);

    private static readonly FrozenDictionary<HidKey, char> JisChars = BuildReverse(HidKeyboardLayout.Jis);

    /// <summary>
    /// The character a device set to <paramref name="layout"/> types for <paramref name="key"/> (the reverse of
    /// <see cref="TryMap"/>; only Shift counts among the modifiers, and Option on the language layouts). For example,
    /// the key that types '@' on US types '"' on JIS. A dead key counts as its symbol.
    /// </summary>
    public static bool TryChar(HidKey key, HidKeyboardLayout layout, out char c)
    {
        var shift = (key.Modifiers & (HidModifiers.LeftShift | HidModifiers.RightShift)) != 0 ? S : (byte)0;
        if (LanguageLayouts.TryGetValue(layout, out var language))
        {
            var option = (key.Modifiers & (HidModifiers.LeftAlt | HidModifiers.RightAlt)) != 0 ? O : (byte)0;
            return language.Chars.TryGetValue(key with { Modifiers = (byte)(shift | option) }, out c);
        }

        return (layout == HidKeyboardLayout.Jis ? JisChars : UsChars).TryGetValue(key with { Modifiers = shift }, out c);
    }

    /// <summary>
    /// The key presses that type <paramref name="c"/> on a device set to <paramref name="layout"/>: one
    /// (<paramref name="second"/> is null), or a dead key of the device and the key after it. Two presses are an accented
    /// letter (dead key, letter) or a symbol that has only a dead key (dead key, Space); US and JIS never need them.
    /// Send two presses with <see cref="KeyboardTyping.SendPressesAsync"/>, which keeps them together.
    /// </summary>
    public static bool TryMapPresses(char c, HidKeyboardLayout layout, out HidKey first, out HidKey? second)
    {
        second = null;
        if (TryMap(c, layout, out first))
        {
            return true;
        }

        if (LanguageLayouts.TryGetValue(layout, out var language) && language.Pairs.TryGetValue(c, out var pair))
        {
            (first, second) = pair;
            return true;
        }

        return false;
    }

    /// <summary>
    /// The single key press that types <paramref name="c"/> on a device set to <paramref name="layout"/>. US and JIS
    /// have one for printable ASCII (and the yen sign on JIS), space, tab and newline; the language layouts also for
    /// their own letters and symbols, but not for a character that needs a dead key (<see cref="TryMapPresses"/>).
    /// </summary>
    public static bool TryMap(char c, HidKeyboardLayout layout, out HidKey key)
    {
        // First: German has y and z the other way round.
        if (LanguageLayouts.TryGetValue(layout, out var language) && language.Keys.TryGetValue(c, out key))
        {
            return true;
        }

        if (TryMapCommon(c, out key))
        {
            return true;
        }

        if (language is not null)
        {
            key = default;
            return false;
        }

        return (layout == HidKeyboardLayout.Jis ? JisSymbols : UsSymbols).TryGetValue(c, out key);
    }

    // Letters, digits and whitespace: the same keys on US and JIS, and elsewhere unless the layout's own table differs.
    private static bool TryMapCommon(char c, out HidKey key)
    {
        switch (c)
        {
            case >= 'a' and <= 'z':
                key = new((byte)(0x04 + (c - 'a')));
                return true;
            case >= 'A' and <= 'Z':
                key = new((byte)(0x04 + (c - 'A')), S);
                return true;
            case >= '1' and <= '9':
                key = new((byte)(0x1E + (c - '1')));
                return true;
            case '0':
                key = new(0x27);
                return true;
            case ' ':
                key = new(Space);
                return true;
            case '\t':
                key = new(Tab);
                return true;
            case '\n':
                key = new(Enter);
                return true;
        }

        key = default;
        return false;
    }

    /// <summary>
    /// Parses a key name such as <c>enter</c>, <c>left</c>, <c>f5</c>, <c>kana</c>, a single character on
    /// <paramref name="layout"/>, or a hex usage (<c>0x90</c>). Modifiers come as prefixes joined by
    /// <c>+</c>: <c>ctrl+space</c>, <c>cmd+a</c>, <c>shift+tab</c>.
    /// </summary>
    public static bool TryParse(string text, HidKeyboardLayout layout, out HidKey key)
    {
        key = default;

        // "cmd++" is Command with the '+' key itself.
        var plusKey = text.Length >= 2 && text.EndsWith("++", StringComparison.Ordinal);
        string[] parts = text == "+" ? ["+"] : plusKey ? [.. text[..^2].Split('+'), "+"] : text.Split('+');
        byte modifiers = 0;
        for (var i = 0; i < parts.Length - 1; i++)
        {
            var m = ModifierBit(parts[i]);
            if (m == 0)
            {
                return false;
            }

            modifiers |= m;
        }

        var last = parts[^1];
        if (last.Length == 0)
        {
            return false;
        }

        if (Names.TryGetValue(last.ToLowerInvariant(), out var usage))
        {
            key = new(usage, modifiers);
            return true;
        }

        if (last.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
            && byte.TryParse(last.AsSpan(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out usage))
        {
            key = new(usage, modifiers);
            return true;
        }

        if (last.Length == 1 && TryMap(last[0], layout, out var single))
        {
            key = single with { Modifiers = (byte)(single.Modifiers | modifiers) };
            return true;
        }

        return false;
    }

    private static byte ModifierBit(string name) => name.ToLowerInvariant() switch
    {
        "ctrl" or "control" => HidModifiers.LeftControl,
        "shift" => HidModifiers.LeftShift,
        "alt" or "opt" or "option" => HidModifiers.LeftAlt,
        "cmd" or "command" or "gui" or "win" => HidModifiers.LeftGui,
        _ => 0,
    };

    private static FrozenDictionary<HidKey, char> BuildReverse(HidKeyboardLayout layout)
    {
        var map = new Dictionary<HidKey, char>();
        foreach (var c in Enumerable.Range(' ', '~' - ' ' + 1).Select(i => (char)i).Append('¥'))
        {
            if (TryMap(c, layout, out var key))
            {
                map.TryAdd(key, c);
            }
        }

        return map.ToFrozenDictionary();
    }

    private static FrozenDictionary<string, byte> BuildNames()
    {
        var names = new Dictionary<string, byte>
        {
            ["enter"] = Enter, ["return"] = Enter, ["esc"] = Escape, ["escape"] = Escape,
            ["bs"] = Backspace, ["backspace"] = Backspace, ["tab"] = Tab, ["space"] = Space,
            ["capslock"] = CapsLock, ["del"] = Delete, ["delete"] = Delete,
            ["home"] = 0x4A, ["pgup"] = 0x4B, ["end"] = 0x4D, ["pgdn"] = 0x4E,
            ["right"] = RightArrow, ["left"] = LeftArrow, ["down"] = DownArrow, ["up"] = UpArrow,
            ["kana"] = Lang1, ["lang1"] = Lang1, ["eisu"] = Lang2, ["lang2"] = Lang2,
            ["hankaku"] = 0x35, ["ro"] = International1, ["yen"] = International3,
            ["henkan"] = 0x8A, ["muhenkan"] = 0x8B, ["katakanahiragana"] = 0x88,
        };
        for (var i = 1; i <= 12; i++)
        {
            names[$"f{i}"] = (byte)(0x3A + i - 1);
        }

        return names.ToFrozenDictionary();
    }

    /// <summary>One keyboard language of the device: its own keys, the two-press characters and the reverse.</summary>
    private sealed record LanguageLayout(
        FrozenDictionary<char, HidKey> Keys,
        FrozenDictionary<char, (HidKey First, HidKey Second)> Pairs,
        FrozenDictionary<HidKey, char> Chars)
    {
        /// <summary>Builds the pairs and the reverse from the measured tables.</summary>
        /// <param name="keys">Characters typed by one press.</param>
        /// <param name="deadKeys">Symbols of the dead keys.</param>
        /// <param name="sameKeys">Usages that type the same as another one in the tables (0x32 and 0x31 on every layout).</param>
        public static LanguageLayout Create(FrozenDictionary<char, HidKey> keys, FrozenDictionary<char, HidKey> deadKeys, params (byte Usage, byte SameAs)[] sameKeys)
        {
            // Letters, digits and Space where the layout has nothing of its own: the US positions.
            var single = Enumerable.Range(' ', '~' - ' ' + 1).Select(i => (char)i)
                .Where(c => c == ' ' || char.IsAsciiLetterOrDigit(c))
                .ToDictionary(c => c, c => TryMapCommon(c, out var key) ? key : default);
            foreach (var (c, key) in keys)
            {
                single[c] = key;
            }

            var pairs = new Dictionary<char, (HidKey, HidKey)>();
            foreach (var (symbol, dead) in deadKeys)
            {
                if (!single.ContainsKey(symbol))
                {
                    pairs[symbol] = (dead, new HidKey(Space));
                }
            }

            foreach (var c in ComposedLetters)
            {
                // Taking a letter apart this way is safe; putting one together is not (see DeadKeyComposition).
                var parts = c.ToString().Normalize(System.Text.NormalizationForm.FormD);
                if (!single.ContainsKey(c) && deadKeys.TryGetValue(DeadSymbol(parts[1]), out var dead))
                {
                    pairs[c] = (dead, single[parts[0]]);
                }
            }

            var chars = new Dictionary<HidKey, char>();
            foreach (var (c, key) in single.Concat(deadKeys))
            {
                chars.TryAdd(key, c);
            }

            foreach (var (usage, sameAs) in sameKeys.Append(((byte)0x32, (byte)0x31)))
            {
                foreach (var (key, c) in chars.Where(p => p.Key.Usage == sameAs).ToList())
                {
                    chars.TryAdd(key with { Usage = usage }, c);
                }
            }

            return new(keys, pairs.ToFrozenDictionary(), chars.ToFrozenDictionary());
        }

        private static char DeadSymbol(char combining) => combining switch
        {
            '\u0300' => '`',
            '\u0301' => '´',
            '\u0302' => '^',
            '\u0303' => '~',
            '\u0308' => '¨',
            _ => throw new ArgumentOutOfRangeException(nameof(combining)),
        };
    }
}
