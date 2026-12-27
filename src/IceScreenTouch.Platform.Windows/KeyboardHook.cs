// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using System.ComponentModel;
using System.Runtime.InteropServices;
using static IceScreenTouch.Platform.Windows.NativeMethods;

namespace IceScreenTouch.Platform.Windows;

/// <summary>
/// Low-level keyboard hook (WH_KEYBOARD_LL) on its own thread with a message loop. Every key transition goes to a
/// <see cref="KeyboardForwarder"/>, which decides whether the key is swallowed (sent to the device, or a shortcut)
/// or left to Windows.
/// </summary>
public sealed class KeyboardHook : IDisposable
{
    private readonly KeyboardForwarder _forwarder;
    private readonly HookProc _proc; // kept alive: the OS holds a pointer to it
    private readonly WinEventProc _foreground; // this one too
    private readonly ManualResetEventSlim _ready = new();
    private Thread? _thread;
    private volatile uint _threadId;
    private volatile bool _stopping;
    private nint _hook;
    private int _error;

    /// <summary>Creates the hook (not installed yet). The forwarder is called on the hook thread.</summary>
    public KeyboardHook(KeyboardForwarder forwarder)
    {
        ArgumentNullException.ThrowIfNull(forwarder);
        _forwarder = forwarder;
        _proc = Callback;
        _foreground = OnForegroundChanged;
    }

    private delegate nint HookProc(int code, nint wParam, nint lParam);

    private delegate void WinEventProc(nint watch, uint eventId, nint window, int objectId, int childId, uint thread, uint time);

    /// <summary>Another window came to the front (raised on the hook thread; for the tests).</summary>
    internal event Action? ForegroundChanged;

    /// <summary>The forwarder the hook feeds.</summary>
    public KeyboardForwarder Forwarder => _forwarder;

    /// <summary>Installs the hook. Throws <see cref="Win32Exception"/> if Windows refuses.</summary>
    public void Start()
    {
        if (_thread is not null)
        {
            throw new InvalidOperationException("the hook is already started");
        }

        _thread = new Thread(Run) { Name = "keyboard-hook", IsBackground = true };
        _thread.Start();
        if (!_ready.Wait(TimeSpan.FromSeconds(2)) || _hook == 0)
        {
            throw new Win32Exception(_error, "SetWindowsHookEx(WH_KEYBOARD_LL) failed");
        }
    }

    /// <summary>Removes the hook and ends its thread.</summary>
    public void Dispose()
    {
        _stopping = true;
        if (_threadId != 0)
        {
            _ = PostThreadMessage(_threadId, WmQuit, 0, 0);
        }

        // A thread that is still starting will set _ready later: keep it until the thread has ended.
        if (_thread is null || _thread.Join(TimeSpan.FromSeconds(1)))
        {
            _ready.Dispose();
        }
    }

    /// <summary>
    /// What the keyboard layout of the focused window types for <paramref name="vk"/> with only Shift and AltGr
    /// considered (no Ctrl or Alt alone, no Caps Lock), or null for a key that types nothing. Leaves the keyboard state
    /// alone (ToUnicodeEx flag 4, Windows 10 1607 and later), so a dead key does not wait in Windows. The buffer gets the
    /// symbol of a dead key.
    /// </summary>
    public static PcCharacter? ToChar(int vk, int scanCode, bool shift, bool altGr) =>
        ToChar(vk, scanCode, shift, altGr, ForegroundLayout());

    /// <summary><inheritdoc cref="ToChar(int, int, bool, bool)"/></summary>
    internal static unsafe PcCharacter? ToChar(int vk, int scanCode, bool shift, bool altGr, nint layout)
    {
        var state = stackalloc byte[256];
        if (shift)
        {
            state[VirtualKeys.Shift] = 0x80;
        }

        if (altGr)
        {
            state[VirtualKeys.Control] = 0x80;
            state[VirtualKeys.Menu] = 0x80;
        }

        var buffer = stackalloc char[4];
        var n = ToUnicodeEx((uint)vk, (uint)scanCode, state, buffer, 4, ToUnicodeNoStateChange, layout);
        return n is 1 or < 0 && !char.IsControl(buffer[0]) ? new PcCharacter(buffer[0], Dead: n < 0) : null;
    }

    /// <summary>The keyboard layout of the focused window is Korean.</summary>
    public static bool IsKoreanLayout() => IsKorean(ForegroundLayout());

    /// <summary>The language (the low word) of a keyboard layout handle is Korean.</summary>
    internal static bool IsKorean(nint layout) => ((long)layout & 0xFFFF) == 0x0412;

    private static nint ForegroundLayout() => GetKeyboardLayout(GetWindowThreadProcessId(GetForegroundWindow(), out _));

    private void Run()
    {
        nint watch = 0;
        RunHookLoop(
            () =>
            {
                // Best effort, on this thread because its message loop delivers the events: without it, only a dead key
                // followed by another window and back again keeps its accent.
                watch = SetWinEventHook(EventSystemForeground, EventSystemForeground, 0, Marshal.GetFunctionPointerForDelegate(_foreground), 0, 0, WinEventOutOfContext);
                return SetWindowsHookEx(WhKeyboardLl, Marshal.GetFunctionPointerForDelegate(_proc), GetModuleHandle(null), 0);
            },
            id => _threadId = id,
            (hook, error) =>
            {
                _hook = hook;
                _error = error;
                _ready.Set();
            },
            () => _stopping);
        if (watch != 0)
        {
            _ = UnhookWinEvent(watch);
        }
    }

    private void OnForegroundChanged(nint watch, uint eventId, nint window, int objectId, int childId, uint thread, uint time)
    {
        _forwarder.DropPendingDeadKey();
        ForegroundChanged?.Invoke();
    }

    private nint Callback(int code, nint wParam, nint lParam)
    {
        if (code >= 0)
        {
            var message = (uint)wParam;
            if (message is WmKeyDown or WmKeyUp or WmSysKeyDown or WmSysKeyUp)
            {
                var info = Marshal.PtrToStructure<KbdLlHookStruct>(lParam);
                try
                {
                    if (_forwarder.OnKey((int)info.VkCode, (int)info.ScanCode, message is WmKeyDown or WmSysKeyDown))
                    {
                        return 1; // swallowed
                    }
                }
#pragma warning disable CA1031 // An exception must never escape into the OS hook chain.
                catch (Exception)
#pragma warning restore CA1031
                {
                }
            }
        }

        return CallNextHookEx(0, code, wParam, lParam);
    }
}
