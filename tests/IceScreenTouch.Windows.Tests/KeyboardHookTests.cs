// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;
using IceScreenTouch.Core;
using IceScreenTouch.Platform.Windows;

namespace IceScreenTouch.Windows.Tests;

/// <summary>The parts of the keyboard hook that ask Windows, with the layouts installed on the machine (none is loaded).</summary>
public class KeyboardHookTests
{
    private const uint EventSystemForeground = 0x0003;

    [DllImport("user32.dll")]
    private static extern int GetKeyboardLayoutList(int count, [Out] nint[]? layouts);

    [DllImport("user32.dll")]
    private static extern uint MapVirtualKeyExW(uint code, uint type, nint layout);

    [DllImport("user32.dll")]
    private static extern nint GetDesktopWindow();

    [DllImport("user32.dll")]
    private static extern void NotifyWinEvent(uint eventId, nint window, int objectId, int childId);

    [Fact]
    public void ThePlainUsAndJapaneseLayoutsHaveNothingOnAltGrAndNoDeadKeys()
    {
        var installed = new nint[GetKeyboardLayoutList(0, null)];
        _ = GetKeyboardLayoutList(installed.Length, installed);

        // The high word is the layout itself: 0409 is US, 0411 (or an IME, E0xx) Japanese; variants have F0xx.
        var plain = installed.Where(l => ((long)l & 0xFFFF) is 0x0409 or 0x0411 && (((long)l >> 16) & 0xFFFF) is 0x0409 or 0x0411 or (>= 0xE000 and <= 0xE0FF)).ToList();
        foreach (var layout in plain)
        {
            for (var vk = 0x20; vk < 0xF0; vk++)
            {
                var scan = (int)MapVirtualKeyExW((uint)vk, 0, layout);
                foreach (var shift in (bool[])[false, true])
                {
                    Assert.Null(KeyboardHook.ToChar(vk, scan, shift, altGr: true, layout));
                    Assert.False(KeyboardHook.ToChar(vk, scan, shift, altGr: false, layout)?.Dead ?? false);
                }
            }

            Assert.Equal(new PcCharacter('A'), KeyboardHook.ToChar(VirtualKeys.A, 0x1E, shift: true, altGr: false, layout));
        }
    }

    [Theory]
    [InlineData(0x04120412, true)]
    [InlineData(0x04110411, false)]
    [InlineData(0x04090409, false)]
    public void KoreanIsKnownByTheLanguageOfTheLayout(int layout, bool korean) => Assert.Equal(korean, KeyboardHook.IsKorean(layout));

    [Fact]
    public async Task AChangeOfTheFrontWindowForgetsTheDeadKey()
    {
        // The event itself, not a real switch of windows: the hook's thread must receive it in its message loop.
        var sent = new List<KeyboardInputEvent>();
        var forwarder = new KeyboardForwarder(() => true, (vk, _, _, altGr) => altGr ? null : vk == 0xDD ? new('´', Dead: true) : new('e'), sent.Add)
        {
            DeviceLayout = HidKeyboardLayout.German,
        };
        using var hook = new KeyboardHook(new KeyboardForwarder(() => false, (_, _, _, _) => null, _ => { }));
        hook.ForegroundChanged += forwarder.DropPendingDeadKey;
        hook.Start();

        for (var attempt = 0; attempt < 100 && !sent.Exists(e => e.Role == KeyRole.Character); attempt++)
        {
            sent.Clear();
            forwarder.OnKey(0xDD, 0, true);
            forwarder.OnKey(0xDD, 0, false);
            NotifyWinEvent(EventSystemForeground, GetDesktopWindow(), 0, 0);
            await Task.Delay(50);
            forwarder.OnKey('E', 0, true);
            forwarder.OnKey('E', 0, false);
        }

        Assert.Equal(new HidKey(0x08), sent[0].Key); // e without its accent
    }
}
