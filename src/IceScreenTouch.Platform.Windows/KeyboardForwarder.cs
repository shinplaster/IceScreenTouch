// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using IceScreenTouch.Core;

namespace IceScreenTouch.Platform.Windows;

/// <summary>What a key of the PC's keyboard layout types.</summary>
/// <param name="Symbol">The character, or the symbol of the dead key.</param>
/// <param name="Dead">A dead key: Windows waits for the next key to put an accent on it.</param>
public readonly record struct PcCharacter(char Symbol, bool Dead = false);

/// <summary>
/// What the PC's keyboard layout types for a key, or null for nothing. Ctrl, Alt (other than
/// <paramref name="altGr"/>) and Caps Lock must not be applied.
/// </summary>
/// <param name="vk">The virtual key.</param>
/// <param name="scanCode">Its scan code.</param>
/// <param name="shift">Shift is held.</param>
/// <param name="altGr">AltGr is held (Windows' Ctrl+Alt level of the layout).</param>
public delegate PcCharacter? PcKeyReader(int vk, int scanCode, bool shift, bool altGr);

/// <summary>
/// Decides, for every key the low-level hook sees, whether it goes to the device (and is swallowed) or stays with
/// Windows, and translates it. Free of Win32 calls so it can be tested; <see cref="KeyboardHook"/> feeds it.
/// </summary>
/// <remarks>
/// While the mirror window has the focus: Home = the home button and Ctrl+R = rotation (both handled by the bridge,
/// never sent); keys with Alt or Win stay with Windows (Alt+Tab, Win+D...), and so do F1..F24 and the media keys,
/// except AltGr with a key that types a character on the PC's layout (@ on a German keyboard), which is that character;
/// Ctrl is sent as Command (Ctrl+C = Command+C) except Ctrl+Space, which stays Ctrl+Space (the input source
/// switch on iOS), and so does the Zenkaku/Hankaku key. Shift and Ctrl themselves are never swallowed (the mouse
/// hook reads Ctrl for the pinch): each key carries the modifiers held when it went down. A dead key of the PC's
/// layout is kept until the next key decides what it becomes, as Windows does. Called on the hook thread only, except
/// <see cref="DropPendingDeadKey"/> and the shortcut presses.
/// </remarks>
public sealed class KeyboardForwarder
{
    private readonly bool[] _down = new bool[256];
    private readonly Dictionary<int, KeyboardInputEvent> _forwarded = [];
    private readonly HashSet<int> _pressAgain = []; // those of _forwarded typed with AltGr or a dead key (see Send)
    private readonly HashSet<int> _swallowed = [];

    // Presses of Home and Ctrl+R not yet taken by the bridge (written on the hook thread, taken on the bridge's).
    private readonly int[] _shortcutPresses = new int[2];
    private readonly Func<bool> _mirrorFocused;
    private readonly PcKeyReader _toChar;
    private readonly Action<KeyboardInputEvent> _emit;
    private readonly Func<bool> _koreanPcLayout;

    // The symbol of a dead key waiting for the next key. Never logged.
    private char? _deadKey;
    private volatile bool _dropDeadKey;

    /// <summary>Creates the forwarder.</summary>
    /// <param name="mirrorFocused">True while the mirror window has the keyboard focus.</param>
    /// <param name="toChar">What the PC's keyboard layout types for a key.</param>
    /// <param name="emit">Receives the translated events (must be quick, e.g. a channel write).</param>
    /// <param name="koreanPcLayout">
    /// Whether the PC's keyboard layout is Korean: its Hanja key has the number of the Japanese Kanji key, and is no
    /// input source switch. Null = it is not.
    /// </param>
    public KeyboardForwarder(Func<bool> mirrorFocused, PcKeyReader toChar, Action<KeyboardInputEvent> emit, Func<bool>? koreanPcLayout = null)
    {
        ArgumentNullException.ThrowIfNull(mirrorFocused);
        ArgumentNullException.ThrowIfNull(toChar);
        ArgumentNullException.ThrowIfNull(emit);
        _mirrorFocused = mirrorFocused;
        _toChar = toChar;
        _emit = emit;
        _koreanPcLayout = koreanPcLayout ?? (() => false);
    }

    /// <summary>Keys go to the device (off: only the shortcuts are taken, everything else stays with Windows).</summary>
    public bool Forwarding { get; set; } = true;

    /// <summary>The layout the device reads the keys with (how characters become keys).</summary>
    public HidKeyboardLayout DeviceLayout { get; set; } = HidKeyboardLayout.Us;

    /// <summary>
    /// True while <paramref name="vk"/> is held, including keys this forwarder swallowed (Windows' own key state
    /// never sees those). <see cref="VirtualKeys.Shift"/> and <see cref="VirtualKeys.Control"/> mean either side.
    /// </summary>
    public bool IsDown(int vk) => vk switch
    {
        VirtualKeys.Shift => _down[VirtualKeys.LeftShift] || _down[VirtualKeys.RightShift],
        VirtualKeys.Control => _down[VirtualKeys.LeftControl] || _down[VirtualKeys.RightControl],
        VirtualKeys.Menu => _down[VirtualKeys.LeftMenu] || _down[VirtualKeys.RightMenu],
        >= 0 and < 256 => _down[vk],
        _ => false,
    };

    /// <summary>
    /// Whether the shortcut was pressed since the last call (any thread): the presses of Home and Ctrl+R that
    /// this forwarder swallowed, even if they are up again now.
    /// </summary>
    public bool TakeShortcutPress(ShortcutKey key) => TakeShortcutPresses(key) > 0;

    /// <summary>
    /// How many times the shortcut was pressed since the last call (any thread). Each press counts once, also when
    /// it is made while the bridge is still busy with the one before.
    /// </summary>
    public int TakeShortcutPresses(ShortcutKey key) =>
        Interlocked.Exchange(ref _shortcutPresses[key == ShortcutKey.Home ? 0 : 1], 0);

    /// <summary>
    /// Forgets a dead key that waits for its letter (any thread; it takes effect at the next key): another window came to
    /// the front, or the mouse was clicked, so the next letter is not meant for it.
    /// </summary>
    public void DropPendingDeadKey() => _dropDeadKey = true;

    /// <summary>Handles one key transition. Returns true to swallow it (Windows and the focused window never see it).</summary>
    public bool OnKey(int vk, int scanCode, bool down)
    {
        if (vk is <= 0 or >= 256)
        {
            return false;
        }

        _down[vk] = down;
        if (!down)
        {
            if (_forwarded.Remove(vk, out var pressed))
            {
                _pressAgain.Remove(vk);
                _emit(pressed with { Down = false });
                return true;
            }

            return _swallowed.Remove(vk);
        }

        if (_forwarded.ContainsKey(vk) || _swallowed.Contains(vk))
        {
            return true; // auto-repeat: the device repeats a held key by itself
        }

        if (_dropDeadKey)
        {
            _dropDeadKey = false;
            _deadKey = null;
        }

        if (!_mirrorFocused())
        {
            _deadKey = null;
            return false;
        }

        // Before anything that forgets the dead key: AltGr arrives as Ctrl and Alt going down, and Shift may belong to the
        // letter that is still to come.
        if (IsModifier(vk))
        {
            return false;
        }

        var dead = _deadKey;
        if (vk != VirtualKeys.Capital)
        {
            _deadKey = null; // every other key uses it up or drops it; a new dead key sets it again below
        }

        if (IsWindowsKey(vk) || IsDown(VirtualKeys.LeftWin) || IsDown(VirtualKeys.RightWin))
        {
            return false;
        }

        var shift = IsDown(VirtualKeys.Shift);
        if (IsDown(VirtualKeys.Menu))
        {
            // AltGr is Ctrl + right Alt to Windows, so the Ctrl in it is not a Command. Only when the layout has a character
            // there: everything else with Alt stays with Windows.
            return Forwarding && IsDown(VirtualKeys.RightMenu) && IsDown(VirtualKeys.Control)
                && _toChar(vk, scanCode, shift, altGr: true) is { } level && !IsBlank(level.Symbol)
                && TypeCharacter(vk, level, dead, altGr: true);
        }

        if (vk == VirtualKeys.Home || (vk == VirtualKeys.R && IsDown(VirtualKeys.Control)))
        {
            // Shortcuts: the bridge takes the presses counted here (one each): a quick tap while its loop
            // waits (a long press holds it for 600 ms) would be up again before it looks, and lost to Windows too.
            _ = Interlocked.Increment(ref _shortcutPresses[vk == VirtualKeys.Home ? 0 : 1]);
            _swallowed.Add(vk);
            return true;
        }

        if (!Forwarding)
        {
            return false;
        }

        var control = IsDown(VirtualKeys.Control);
        if (dead is { } symbol && !control)
        {
            switch (vk)
            {
                case VirtualKeys.Back or VirtualKeys.Escape:
                    _swallowed.Add(vk); // takes the dead key back, as on Windows; nothing was typed yet
                    return true;
                case VirtualKeys.Space when Presses(symbol) is { Count: > 0 } alone:
                    Send(vk, alone, again: true);
                    return true;
            }
        }

        if (Translate(vk, shift, control) is { } e)
        {
            if (IsInputSourceToggle(vk))
            {
                // Zenkaku/Hankaku may never report its release: send a whole tap now. Not remembered as held: with no
                // release to forget it, every later press (in any window) would be taken for auto-repeat and swallowed.
                // A release that does come goes on to Windows, which ignores it.
                _emit(e);
                _emit(e with { Down = false });
                return true;
            }

            _forwarded[vk] = e;
            _emit(e);
            return true;
        }

        // The Hanja key ends here as well: it types nothing.
        if (IsInputSourceToggle(vk) || _toChar(vk, scanCode, shift, altGr: false) is not { } typed || IsBlank(typed.Symbol))
        {
            return false;
        }

        return control ? SendWithCommand(vk, typed) : TypeCharacter(vk, typed, dead, altGr: false);
    }

    /// <summary>
    /// What a key that is not a character sends, with the modifiers held now already applied, or null for a key that may
    /// type one.
    /// </summary>
    private KeyboardInputEvent? Translate(int vk, bool shift, bool control)
    {
        if ((IsInputSourceToggle(vk) && !IsHanja(vk)) || (vk == VirtualKeys.Space && control))
        {
            return new(vk, true, new HidKey(HidKeyboard.Space, HidModifiers.LeftControl), KeyRole.Exact);
        }

        // Ctrl is Command on the device.
        var command = control ? HidModifiers.LeftGui : (byte)0;
        return NamedKey(vk) is { } usage
            ? new(vk, true, new HidKey(usage, (byte)(command | (shift ? HidModifiers.LeftShift : 0))), KeyRole.Other)
            : null;
    }

    // Ctrl with a character: Command with its key. One that needs Option or two keys stays with Windows: Command+Option
    // is another shortcut. So does a dead key.
    private bool SendWithCommand(int vk, PcCharacter typed)
    {
        if (typed.Dead || !HidKeyboard.TryMap(typed.Symbol, DeviceLayout, out var key) || (key.Modifiers & HidModifiers.LeftAlt) != 0)
        {
            return false;
        }

        var e = new KeyboardInputEvent(vk, true, key with { Modifiers = (byte)(key.Modifiers | HidModifiers.LeftGui) }, KeyRole.Character);
        _forwarded[vk] = e;
        _emit(e);
        return true;
    }

    // A character or a dead key of the PC's layout, after the dead key that was waiting (or null). Returns whether the key
    // was taken.
    private bool TypeCharacter(int vk, PcCharacter typed, char? waiting, bool altGr)
    {
        if (typed.Dead)
        {
            if (waiting == typed.Symbol)
            {
                Send(vk, [.. Presses(typed.Symbol), .. Presses(typed.Symbol)]); // twice the same: the symbol twice
                return true;
            }

            // The new one waits; the one before stands alone.
            _deadKey = typed.Symbol;
            Send(vk, waiting is { } before ? Presses(before) : [], again: true);
            return true;
        }

        IReadOnlyList<HidKey> presses;
        if (waiting is not { } symbol)
        {
            presses = Presses(typed.Symbol);
        }
        else if (DeadKeyComposition.TryCompose(symbol, typed.Symbol, out var composed) && Presses(composed) is { Count: > 0 } one)
        {
            presses = one;
        }
        else
        {
            // They do not combine, or the device cannot type the result: whichever of the two it can type.
            presses = [.. Presses(symbol), .. Presses(typed.Symbol)];
        }

        if (presses.Count == 0)
        {
            return false; // no key for it on the device
        }

        Send(vk, presses, again: altGr || waiting is not null);
        return true;
    }

    // Sends the presses of one key of the PC. One press is held down as long as the key is; more go out as one unit, and
    // the key is only remembered so that its repeats and its release are swallowed. No press: just that.
    //
    // Two keys of the PC may be the same key on the device: l and AltGr+Q (@) on German, AltGr+8 and AltGr+7 ([ and {) on
    // US. Typed quickly they overlap, and the device sees no new press of a key that is down: a unit releases it first.
    // Between two plain keys (again is false for both), a US or JIS device gets what it always got.
    private void Send(int vk, IReadOnlyList<HidKey> presses, bool again = false)
    {
        again |= DeviceLayout is not (HidKeyboardLayout.Us or HidKeyboardLayout.Jis);
        if (presses.Count == 1 && !_forwarded.Any(held => held.Value.Key.Usage == presses[0].Usage && (again || _pressAgain.Contains(held.Key))))
        {
            var e = new KeyboardInputEvent(vk, true, presses[0], KeyRole.Character);
            _forwarded[vk] = e;
            if (again)
            {
                _pressAgain.Add(vk);
            }

            _emit(e);
            return;
        }

        _swallowed.Add(vk);
        if (presses.Count > 0)
        {
            _emit(new KeyboardInputEvent(vk, true, default, KeyRole.Sequence, presses));
        }
    }

    private IReadOnlyList<HidKey> Presses(char c) =>
        !HidKeyboard.TryMapPresses(c, DeviceLayout, out var first, out var second) ? []
        : second is { } next ? [first, next]
        : [first];

    private static bool IsBlank(char c) => c is '\n' or '\t' or ' ';

    private bool IsHanja(int vk) => vk == VirtualKeys.Kanji && _koreanPcLayout();

    private static bool IsModifier(int vk) =>
        vk is VirtualKeys.Shift or VirtualKeys.LeftShift or VirtualKeys.RightShift
        or VirtualKeys.Control or VirtualKeys.LeftControl or VirtualKeys.RightControl
        or VirtualKeys.Menu or VirtualKeys.LeftMenu or VirtualKeys.RightMenu
        or VirtualKeys.LeftWin or VirtualKeys.RightWin;

    private static bool IsInputSourceToggle(int vk) => vk is VirtualKeys.OemAuto or VirtualKeys.OemEnlw or VirtualKeys.Kanji;

    // Alt, Win, function keys, and everything from the browser / media / volume block stays with Windows.
    private static bool IsWindowsKey(int vk) =>
        vk is VirtualKeys.Menu or VirtualKeys.LeftMenu or VirtualKeys.RightMenu or VirtualKeys.LeftWin or VirtualKeys.RightWin or VirtualKeys.Apps
        or (>= VirtualKeys.F1 and <= VirtualKeys.F24)
        or (>= VirtualKeys.BrowserBack and <= VirtualKeys.LaunchApp2)
        or VirtualKeys.Snapshot or VirtualKeys.Pause or VirtualKeys.NumLock or VirtualKeys.Scroll;

    private static byte? NamedKey(int vk) => vk switch
    {
        VirtualKeys.Return => HidKeyboard.Enter,
        VirtualKeys.Escape => HidKeyboard.Escape,
        VirtualKeys.Back => HidKeyboard.Backspace,
        VirtualKeys.Tab => HidKeyboard.Tab,
        VirtualKeys.Space => HidKeyboard.Space,
        VirtualKeys.Capital => HidKeyboard.CapsLock,
        VirtualKeys.Delete => HidKeyboard.Delete,
        VirtualKeys.End => 0x4D,
        VirtualKeys.Prior => 0x4B,
        VirtualKeys.Next => 0x4E,
        VirtualKeys.Left => HidKeyboard.LeftArrow,
        VirtualKeys.Up => HidKeyboard.UpArrow,
        VirtualKeys.Right => HidKeyboard.RightArrow,
        VirtualKeys.Down => HidKeyboard.DownArrow,
        _ => null,
    };
}

/// <summary>The Windows virtual-key codes the keyboard forwarding uses.</summary>
public static class VirtualKeys
{
    public const int Back = 0x08;
    public const int Tab = 0x09;
    public const int Return = 0x0D;
    public const int Shift = 0x10;
    public const int Control = 0x11;
    public const int Menu = 0x12;
    public const int Pause = 0x13;
    public const int Capital = 0x14;
    public const int Kanji = 0x19;
    public const int Escape = 0x1B;
    public const int Space = 0x20;
    public const int Prior = 0x21;
    public const int Next = 0x22;
    public const int End = 0x23;
    public const int Home = 0x24;
    public const int Left = 0x25;
    public const int Up = 0x26;
    public const int Right = 0x27;
    public const int Down = 0x28;
    public const int Snapshot = 0x2C;
    public const int Delete = 0x2E;
    public const int A = 0x41;
    public const int R = 0x52;
    public const int LeftWin = 0x5B;
    public const int RightWin = 0x5C;
    public const int Apps = 0x5D;
    public const int F1 = 0x70;
    public const int F24 = 0x87;
    public const int NumLock = 0x90;
    public const int Scroll = 0x91;
    public const int LeftShift = 0xA0;
    public const int RightShift = 0xA1;
    public const int LeftControl = 0xA2;
    public const int RightControl = 0xA3;
    public const int LeftMenu = 0xA4;
    public const int RightMenu = 0xA5;
    public const int BrowserBack = 0xA6;
    public const int LaunchApp2 = 0xB7;
    public const int Oem1 = 0xBA;
    public const int OemAuto = 0xF3;
    public const int OemEnlw = 0xF4;
}
