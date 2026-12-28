// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using IceScreenTouch.Core;
using IceScreenTouch.Platform.Windows;

namespace IceScreenTouch.Windows.Tests;

/// <summary>AltGr, dead keys, the Hanja key and the device's language layouts in the forwarder, with fake PC layouts.</summary>
public class KeyboardForwarderLanguageTests
{
    private const int Oem1 = 0xBA;
    private const int OemPlus = 0xBB;
    private const int Oem2 = 0xBF;
    private const int Oem3 = 0xC0;
    private const int Oem4 = 0xDB;
    private const int Oem5 = 0xDC;
    private const int Oem6 = 0xDD;
    private const int Oem7 = 0xDE;
    private const int Oem102 = 0xE2;
    private const int Hangul = 0x15;

    // The keys of the Windows layouts that the tests use: plain, Shift, AltGr; '!' in front marks a dead key.
    private static readonly Dictionary<int, string[]> German = new()
    {
        ['2'] = ["2", "\"", "²"], ['7'] = ["7", "/", "{"], ['8'] = ["8", "(", "["], ['9'] = ["9", ")", "]"], ['0'] = ["0", "=", "}"],
        ['Q'] = ["q", "Q", "@"], ['E'] = ["e", "E", "€"], [OemPlus] = ["+", "*", "~"], [Oem102] = ["<", ">", "|"],
        [Oem1] = ["ü", "Ü"], [Oem3] = ["ö", "Ö"], [Oem7] = ["ä", "Ä"], [Oem4] = ["ß", "?", "\\"],
        [Oem5] = ["!^", "°"], [Oem6] = ["!´", "!`"],
    };

    private static readonly Dictionary<int, string[]> SpanishSpain = new()
    {
        ['1'] = ["1", "!", "|"], ['2'] = ["2", "\"", "@"], ['3'] = ["3", "·", "#"], ['4'] = ["4", "$", "!~"], ['E'] = ["e", "E", "€"],
        [Oem1] = ["!`", "!^", "["], [Oem7] = ["!´", "!¨", "{"], [Oem3] = ["ñ", "Ñ"], [Oem2] = ["ç", "Ç", "}"], [Oem6] = ["¡", "¿"],
    };

    private static readonly Dictionary<int, string[]> LatinAmerican = new()
    {
        ['Q'] = ["q", "Q", "@"], [Oem1] = ["!´", "!¨"], [Oem3] = ["ñ", "Ñ"], [Oem7] = ["{", "[", "!^"], [Oem2] = ["}", "]", "!`"],
        [OemPlus] = ["+", "*", "~"], [Oem102] = ["<", ">"],
    };

    private static readonly Dictionary<int, string[]> UsInternational = new()
    {
        ['E'] = ["e", "E", "é"], ['6'] = ["6", "!^"], [Oem7] = ["!'", "!\""], [Oem3] = ["!`", "!~"],
    };

    private static readonly Dictionary<int, string[]> Us = new() { ['2'] = ["2", "@"], [Oem7] = ["'", "\""], [Oem3] = ["`", "~"] };

    private static readonly Dictionary<int, string[]> Japanese = new() { ['2'] = ["2", "\""], [Oem3] = ["@", "`"], [Oem7] = ["^", "~"], [Oem102] = ["\\", "_"] };

    private readonly List<KeyboardInputEvent> _sent = [];
    private bool _focused = true;
    private bool _korean;
    private int _altGrReads;

    private KeyboardForwarder Create(Dictionary<int, string[]> pc, HidKeyboardLayout device) =>
        new(() => _focused, (vk, _, shift, altGr) => Read(pc, vk, shift, altGr), _sent.Add, () => _korean) { DeviceLayout = device };

    private PcCharacter? Read(Dictionary<int, string[]> pc, int vk, bool shift, bool altGr)
    {
        _altGrReads += altGr ? 1 : 0;
        var level = altGr ? 2 : shift ? 1 : 0;
        if (pc.TryGetValue(vk, out var levels))
        {
            return level >= levels.Length ? null : levels[level] is ['!', var dead] ? new(dead, true) : new(levels[level][0]);
        }

        return altGr ? null
            : vk is >= 'A' and <= 'Z' ? new((char)(shift ? vk : vk + 32))
            : vk is >= '0' and <= '9' && !shift ? new((char)vk)
            : vk == VirtualKeys.Space ? new(' ')
            : null;
    }

    private static bool Tap(KeyboardForwarder f, int vk)
    {
        var taken = f.OnKey(vk, 0, true);
        Assert.Equal(taken, f.OnKey(vk, 0, false)); // the release goes where the press went
        return taken;
    }

    private static bool Shifted(KeyboardForwarder f, int vk)
    {
        Assert.False(f.OnKey(VirtualKeys.LeftShift, 0, true));
        var taken = Tap(f, vk);
        Assert.False(f.OnKey(VirtualKeys.LeftShift, 0, false));
        return taken;
    }

    // As Windows reports it: a left Ctrl that nobody pressed, then the right Alt.
    private static bool AltGr(KeyboardForwarder f, int vk)
    {
        Assert.False(f.OnKey(VirtualKeys.LeftControl, 0x21D, true));
        Assert.False(f.OnKey(VirtualKeys.RightMenu, 0, true));
        var taken = Tap(f, vk);
        Assert.False(f.OnKey(VirtualKeys.LeftControl, 0x21D, false));
        Assert.False(f.OnKey(VirtualKeys.RightMenu, 0, false));
        return taken;
    }

    private static string Show(HidKey key) => $"{key.Modifiers:X2}:{key.Usage:X2}";

    // The presses since the last call: a key that is held shows as one, a unit in brackets.
    private string Sent()
    {
        var text = string.Join(' ', _sent.Where(e => e.Down).Select(e => e.Role == KeyRole.Sequence ? $"[{string.Join(' ', e.Presses!.Select(Show))}]" : Show(e.Key)));
        Assert.All(_sent.Where(e => e.Role == KeyRole.Sequence), e => Assert.True(e.Down)); // complete in itself
        Assert.Equal(_sent.Count(e => e.Down && e.Role != KeyRole.Sequence), _sent.Count(e => !e.Down)); // everything held was released
        _sent.Clear();
        return text;
    }

    private static string KeysOf(string text, HidKeyboardLayout layout) => string.Join(' ', text.SelectMany(c =>
    {
        Assert.True(HidKeyboard.TryMapPresses(c, layout, out var first, out var second), $"{layout}: {c}");
        return second is { } next ? (HidKey[])[first, next] : [first];
    }).Select(Show));

    // ---- AltGr ----

    [Fact]
    public void AltGrTypesTheCharacterWithoutCommand()
    {
        var f = Create(German, HidKeyboardLayout.German);

        Assert.True(AltGr(f, 'Q'));
        Assert.Equal("04:0F", Sent()); // @ is Option+L there
        Assert.True(AltGr(f, 'E'));
        Assert.Equal("04:08", Sent()); // no Command from the Ctrl in AltGr
        Assert.True(AltGr(f, OemPlus));
        Assert.Equal("[04:11 00:2C]", Sent()); // ~ is a dead key on the device: Space after it
        foreach (var (vk, c) in ((int, char)[])[('7', '{'), ('8', '['), ('9', ']'), ('0', '}'), (Oem4, '\\'), (Oem102, '|')])
        {
            Assert.True(AltGr(f, vk));
            Assert.Equal(KeysOf(c.ToString(), HidKeyboardLayout.German), Sent());
        }
    }

    [Fact]
    public void AltGrTypesAsciiOnAUsDeviceAsWell()
    {
        var f = Create(German, HidKeyboardLayout.Us);

        Assert.True(AltGr(f, 'Q'));
        Assert.Equal("02:1F", Sent());
        Assert.False(AltGr(f, 'E')); // the euro has no key there: it stays with Windows, as before
        Assert.Empty(Sent());
    }

    [Fact]
    public void AltGrWithoutACharacterStaysWithWindows()
    {
        var f = Create(German, HidKeyboardLayout.German);

        Assert.False(AltGr(f, 'R'));
        Assert.False(AltGr(f, VirtualKeys.Home));
        Assert.False(AltGr(f, VirtualKeys.Tab));
        Assert.False(AltGr(f, VirtualKeys.Space));
        Assert.False(AltGr(f, '2')); // ² cannot be typed on the device
        Assert.False(f.TakeShortcutPress(ShortcutKey.Home));
        Assert.False(f.TakeShortcutPress(ShortcutKey.Rotate));
        Assert.Empty(Sent());
    }

    [Fact]
    public void OnlyAltGrInTheMirrorWindowIsTaken()
    {
        var f = Create(German, HidKeyboardLayout.German);
        _focused = false;
        Assert.False(AltGr(f, 'Q')); // an @ typed in another window is that window's
        _focused = true;
        f.Forwarding = false;
        Assert.False(AltGr(f, 'Q'));
        f.Forwarding = true;
        Assert.Equal(0, _altGrReads);

        // The left Alt, alone and with Ctrl, and AltGr with Win.
        f.OnKey(VirtualKeys.LeftMenu, 0, true);
        Assert.False(Tap(f, 'Q'));
        f.OnKey(VirtualKeys.LeftControl, 0, true);
        Assert.False(Tap(f, 'Q'));
        f.OnKey(VirtualKeys.LeftControl, 0, false);
        f.OnKey(VirtualKeys.LeftMenu, 0, false);
        f.OnKey(VirtualKeys.LeftWin, 0, true);
        Assert.False(AltGr(f, 'Q'));
        f.OnKey(VirtualKeys.LeftWin, 0, false);
        Assert.Empty(Sent());
    }

    [Fact]
    public void AKeyThatIsTheHeldOneOnTheDeviceIsPressedAgain()
    {
        // "l@" typed quickly: @ is Option+L on German, and L is still down.
        var f = Create(German, HidKeyboardLayout.German);
        f.OnKey('L', 0, true);
        Assert.True(AltGr(f, 'Q'));
        f.OnKey('L', 0, false);

        Assert.Equal("00:0F [04:0F]", Sent());
    }

    [Fact]
    public void AltGrCharactersThatShareAKeyOnAUsDeviceArriveBoth()
    {
        // "[{" with AltGr+8 and AltGr+7, overlapping: both are the [ key on US, once with Shift.
        var f = Create(German, HidKeyboardLayout.Us);
        f.OnKey(VirtualKeys.LeftControl, 0x21D, true);
        f.OnKey(VirtualKeys.RightMenu, 0, true);
        Assert.True(f.OnKey('8', 0, true));
        Assert.True(f.OnKey('7', 0, true));
        Assert.True(f.OnKey('8', 0, false));
        Assert.True(f.OnKey('7', 0, false));

        Assert.Equal("00:2F [02:2F]", Sent());

        // The other way round: "@2", with AltGr up again but Q still down. Both are the 2 key on US.
        Assert.True(f.OnKey('Q', 0, true));
        f.OnKey(VirtualKeys.LeftControl, 0x21D, false);
        f.OnKey(VirtualKeys.RightMenu, 0, false);
        Assert.True(f.OnKey('2', 0, true));
        Assert.True(f.OnKey('Q', 0, false));
        Assert.True(f.OnKey('2', 0, false));
        Assert.Equal("02:1F [00:1F]", Sent());
    }

    [Fact]
    public void PlainKeysThatShareAKeyOnAUsDeviceAreSentAsBefore()
    {
        // 2 and @ are two keys on a Japanese PC and one on US: what an overlap sends has not changed.
        var f = Create(Japanese, HidKeyboardLayout.Us);
        Assert.True(f.OnKey('2', 0, true));
        Assert.True(f.OnKey(Oem3, 0, true));
        Assert.True(f.OnKey('2', 0, false));
        Assert.True(f.OnKey(Oem3, 0, false));

        Assert.Equal("00:1F 02:1F", Sent());
    }

    // ---- dead keys ----

    public static TheoryData<string, HidKeyboardLayout, string, string> DeadKeyRows => new()
    {
        // PC layout, device, keys (' = Shift+, ^ = AltGr+ before a key), characters expected
        { "de", HidKeyboardLayout.German, "acute e", "é" },
        { "de", HidKeyboardLayout.German, "grave a", "à" },
        { "de", HidKeyboardLayout.German, "circ O", "Ô" },
        { "de", HidKeyboardLayout.German, "acute s", "´s" },
        { "de", HidKeyboardLayout.German, "circ circ", "^^" },
        { "de", HidKeyboardLayout.German, "circ acute e", "^é" },
        { "de", HidKeyboardLayout.German, "circ space", "^" },
        { "de", HidKeyboardLayout.Us, "circ space", "^" },
        { "de", HidKeyboardLayout.Us, "circ a", "^a" },
        { "de", HidKeyboardLayout.Us, "acute a", "a" },
        { "de", HidKeyboardLayout.Us, "acute acute a", "a" },
        { "de", HidKeyboardLayout.Us, "acute circ e", "^e" },
        { "de", HidKeyboardLayout.Us, "acute space", " " },
        { "es", HidKeyboardLayout.SpanishSpain, "acute a", "á" },
        { "es", HidKeyboardLayout.SpanishSpain, "acute A", "Á" },
        { "es", HidKeyboardLayout.SpanishSpain, "uml u", "ü" },
        { "es", HidKeyboardLayout.SpanishSpain, "tilde n", "ñ" },
        { "es", HidKeyboardLayout.SpanishSpain, "tilde space", "~" },
        { "es", HidKeyboardLayout.SpanishSpain, "acute space", "´" },
        { "es", HidKeyboardLayout.SpanishSpain, "uml Y", "¨Y" },
        { "la", HidKeyboardLayout.SpanishMexico, "acute c", "ç" },
        { "la", HidKeyboardLayout.SpanishMexico, "acute i", "í" },
        { "la", HidKeyboardLayout.SpanishMexico, "circ space", "^" },
        { "la", HidKeyboardLayout.SpanishMexico, "grave e", "è" },
        { "intl", HidKeyboardLayout.Us, "acute e", "'e" },
        { "intl", HidKeyboardLayout.Us, "acute s", "'s" },
        { "intl", HidKeyboardLayout.Us, "acute space", "'" },
        { "intl", HidKeyboardLayout.Us, "uml space", "\"" },
        { "intl", HidKeyboardLayout.Us, "tilde a", "~a" },
        { "intl", HidKeyboardLayout.German, "acute e", "é" },
        { "intl", HidKeyboardLayout.German, "uml u", "ü" },
    };

    [Theory]
    [MemberData(nameof(DeadKeyRows))]
    public void ADeadKeyIsDecidedByTheNextKey(string pc, HidKeyboardLayout device, string keys, string expected)
    {
        var (layout, dead) = pc switch
        {
            "de" => (German, new Dictionary<string, (int Vk, string Level)> { ["acute"] = (Oem6, ""), ["grave"] = (Oem6, "s"), ["circ"] = (Oem5, "") }),
            "es" => (SpanishSpain, new() { ["acute"] = (Oem7, ""), ["uml"] = (Oem7, "s"), ["grave"] = (Oem1, ""), ["circ"] = (Oem1, "s"), ["tilde"] = ('4', "g") }),
            "la" => (LatinAmerican, new() { ["acute"] = (Oem1, ""), ["uml"] = (Oem1, "s"), ["circ"] = (Oem7, "g"), ["grave"] = (Oem2, "g") }),
            _ => (UsInternational, new() { ["acute"] = (Oem7, ""), ["uml"] = (Oem7, "s"), ["grave"] = (Oem3, ""), ["tilde"] = (Oem3, "s") }),
        };
        var f = Create(layout, device);
        foreach (var name in keys.Split(' '))
        {
            var (vk, level) = dead.TryGetValue(name, out var d) ? d
                : name == "space" ? (VirtualKeys.Space, "")
                : (char.ToUpperInvariant(name[0]), char.IsUpper(name[0]) ? "s" : "");
            Assert.True(level == "s" ? Shifted(f, vk) : level == "g" ? AltGr(f, vk) : Tap(f, vk), name);
        }

        Assert.Equal(KeysOf(expected, device), Sent().Replace("[", string.Empty, StringComparison.Ordinal).Replace("]", string.Empty, StringComparison.Ordinal));
    }

    [Fact]
    public void ThePressesOfOneKeyAreOneUnit()
    {
        var f = Create(German, HidKeyboardLayout.German);
        Tap(f, Oem5);
        Assert.Empty(Sent()); // nothing until the next key
        Tap(f, Oem5);
        Assert.Equal("[00:64 00:2C 00:64 00:2C]", Sent());
        Tap(f, Oem6);
        Tap(f, 'S');
        Assert.Equal("[00:2E 00:2C 00:16]", Sent());

        // One press is held down like any other key.
        f = Create(German, HidKeyboardLayout.SpanishMexico);
        Tap(f, Oem5);
        Assert.True(f.OnKey(VirtualKeys.Space, 0, true));
        Assert.Equal(KeyRole.Character, Assert.Single(_sent).Role);
        f.OnKey(VirtualKeys.Space, 0, false);
        Assert.Equal("06:34", Sent());
    }

    [Fact]
    public void RepeatsOfADeadKeyAndOfAUnitAreSwallowed()
    {
        var f = Create(SpanishSpain, HidKeyboardLayout.SpanishSpain);
        Assert.True(f.OnKey(Oem7, 0, true));
        Assert.True(f.OnKey(Oem7, 0, true)); // auto-repeat, not a second dead key
        Assert.True(f.OnKey(Oem7, 0, false));
        Assert.True(f.OnKey('A', 0, true));
        Assert.True(f.OnKey('A', 0, true));
        Assert.True(f.OnKey('A', 0, true));
        Assert.True(f.OnKey('A', 0, false));

        Assert.Equal("[00:34 00:04]", Sent());
        Assert.False(f.OnKey('A', 0, false)); // nothing is remembered
    }

    [Theory]
    [InlineData(VirtualKeys.Back)]
    [InlineData(VirtualKeys.Escape)]
    public void BackspaceAndEscTakeTheDeadKeyBack(int vk)
    {
        var f = Create(German, HidKeyboardLayout.German);
        Tap(f, Oem6);
        Assert.True(Tap(f, vk));
        Assert.Empty(Sent());
        Assert.True(Tap(f, vk));
        Tap(f, 'E');
        Assert.Equal($"{(vk == VirtualKeys.Back ? "00:2A" : "00:29")} 00:08", Sent());
    }

    [Theory]
    [InlineData(VirtualKeys.Return, "00:28")]
    [InlineData(VirtualKeys.Tab, "00:2B")]
    [InlineData(VirtualKeys.Left, "00:50")]
    [InlineData(VirtualKeys.Delete, "00:4C")]
    public void OtherKeysDropTheDeadKeyAndAreSent(int vk, string sent)
    {
        var f = Create(German, HidKeyboardLayout.German);
        Tap(f, Oem6);
        Assert.True(Tap(f, vk));
        Tap(f, 'E');
        Assert.Equal(sent + " 00:08", Sent());
    }

    [Fact]
    public void ShortcutsAndWindowsKeysDropTheDeadKeyAndWorkAsUsual()
    {
        var f = Create(German, HidKeyboardLayout.German);
        void Dropped(string sent, Action key)
        {
            Tap(f, Oem6);
            key();
            Tap(f, 'E');
            Assert.Equal((sent + " 00:08").Trim(), Sent());
        }

        Dropped("", () => Assert.True(Tap(f, VirtualKeys.Home)));
        Assert.True(f.TakeShortcutPress(ShortcutKey.Home));
        Dropped("", () => Assert.False(Tap(f, VirtualKeys.F1)));
        Dropped("01:2C", () => Control(VirtualKeys.Space));
        Dropped("", () => Control(VirtualKeys.R));
        Assert.True(f.TakeShortcutPress(ShortcutKey.Rotate));
        Dropped("08:06", () => Control('C'));
        Dropped("01:2C", () => f.OnKey(VirtualKeys.OemAuto, 0, true));
        Dropped("", () => Held(VirtualKeys.LeftWin, VirtualKeys.Space)); // Win+Space may change the PC's layout
        Dropped("", () => Held(VirtualKeys.LeftMenu, VirtualKeys.Tab));

        void Control(int vk)
        {
            f.OnKey(VirtualKeys.LeftControl, 0, true);
            Assert.True(Tap(f, vk));
            f.OnKey(VirtualKeys.LeftControl, 0, false);
        }

        void Held(int modifier, int vk)
        {
            f.OnKey(modifier, 0, true);
            Assert.False(Tap(f, vk));
            f.OnKey(modifier, 0, false);
        }
    }

    [Fact]
    public void ModifiersAndCapsLockKeepTheDeadKey()
    {
        var f = Create(SpanishSpain, HidKeyboardLayout.SpanishSpain);
        Tap(f, Oem7);
        foreach (var vk in (int[])[VirtualKeys.LeftShift, VirtualKeys.RightControl, VirtualKeys.LeftMenu, VirtualKeys.RightMenu, VirtualKeys.LeftWin])
        {
            Assert.False(Tap(f, vk));
        }

        Assert.True(Tap(f, VirtualKeys.Capital));
        Shifted(f, 'A');
        Assert.Equal("00:39 [00:34 02:04]", Sent());
    }

    [Fact]
    public void AnotherWindowOrAClickForgetsTheDeadKey()
    {
        var f = Create(German, HidKeyboardLayout.German);
        Tap(f, Oem6);
        f.DropPendingDeadKey(); // the front window changed, or a click
        Tap(f, 'A');
        Assert.Equal("00:04", Sent());

        Tap(f, Oem6);
        _focused = false;
        Assert.False(Tap(f, 'X'));
        _focused = true;
        Tap(f, 'A');
        Assert.Equal("00:04", Sent());

        // Asked for while nothing waits: the next dead key is not affected.
        f.DropPendingDeadKey();
        Tap(f, Oem6);
        Tap(f, 'A');
        Assert.Equal("[00:2E 00:04]", Sent());
    }

    [Fact]
    public void ADeadKeyWithoutTheFocusOrWithCtrlStaysWithWindows()
    {
        var f = Create(German, HidKeyboardLayout.German);
        f.OnKey(VirtualKeys.LeftControl, 0, true);
        Assert.False(Tap(f, Oem5));
        f.OnKey(VirtualKeys.LeftControl, 0, false);
        f.Forwarding = false;
        Assert.False(Tap(f, Oem5));
        f.Forwarding = true;
        _focused = false;
        Assert.False(Tap(f, Oem5));
        _focused = true;
        Tap(f, 'A');

        Assert.Equal("00:04", Sent());
    }

    // ---- Ctrl ----

    [Fact]
    public void CtrlFollowsTheLetterAndNeverBecomesCommandOption()
    {
        var f = Create(German, HidKeyboardLayout.German);
        f.OnKey(VirtualKeys.LeftControl, 0, true);
        Assert.True(Tap(f, 'Z'));
        Assert.True(Tap(f, 'Y'));
        Assert.True(Tap(f, Oem7)); // ä has a key of its own
        Assert.Equal("08:1C 08:1D 08:34", Sent());

        var us = Create(new() { [Oem4] = ["["], [Oem5] = ["é"] }, HidKeyboardLayout.German);
        us.OnKey(VirtualKeys.LeftControl, 0, true);
        Assert.False(Tap(us, Oem4)); // [ needs Option there
        Assert.False(Tap(us, Oem5)); // é takes two presses
        Assert.Empty(Sent());
    }

    // ---- the PC layouts that were there before ----

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void JapaneseAndUsPcsSendWhatTheySentBefore(bool japanese)
    {
        var f = Create(japanese ? Japanese : Us, HidKeyboardLayout.Us);
        Tap(f, 'A');
        Shifted(f, 'A');
        Tap(f, '1');
        Tap(f, Oem3);
        Shifted(f, Oem3);
        Tap(f, VirtualKeys.Return);
        Assert.Equal(japanese ? "00:04 02:04 00:1E 02:1F 00:35 00:28" : "00:04 02:04 00:1E 00:35 02:35 00:28", Sent());

        Assert.True(f.OnKey(VirtualKeys.OemAuto, 0, true));
        Assert.False(f.OnKey(VirtualKeys.OemAuto, 0, false));
        Assert.True(f.OnKey(VirtualKeys.Kanji, 0, true));
        Assert.False(f.OnKey(VirtualKeys.Kanji, 0, false));
        f.OnKey(VirtualKeys.LeftControl, 0, true);
        Tap(f, VirtualKeys.Space);
        Tap(f, 'C');
        Tap(f, 'V');
        Tap(f, 'Z');
        Assert.True(Tap(f, 'R'));
        f.OnKey(VirtualKeys.LeftControl, 0, false);
        Assert.True(Tap(f, VirtualKeys.Home));
        Assert.Equal("01:2C 01:2C 01:2C 08:06 08:19 08:1D", Sent());
        Assert.Equal(1, f.TakeShortcutPresses(ShortcutKey.Rotate));
        Assert.Equal(1, f.TakeShortcutPresses(ShortcutKey.Home));

        // Ctrl + right Alt types nothing on these layouts, so it stays with Windows.
        Assert.False(AltGr(f, 'Q'));
        Assert.False(AltGr(f, Oem3));
        Assert.Empty(Sent());
    }

    // ---- Korean ----

    [Fact]
    public void TheHanjaKeyIsNoInputSourceSwitch()
    {
        var f = Create(Us, HidKeyboardLayout.Us);
        _korean = true;
        Assert.False(Tap(f, VirtualKeys.Kanji));
        Assert.False(Tap(f, Hangul));
        Assert.Empty(Sent());
        Assert.True(f.OnKey(VirtualKeys.OemAuto, 0, true)); // not a key of a Korean keyboard: as before

        _sent.Clear();
        _korean = false; // the same number is Kanji on a Japanese keyboard
        Assert.True(f.OnKey(VirtualKeys.Kanji, 0, true));
        Assert.Equal("01:2C", Sent());
    }
}
