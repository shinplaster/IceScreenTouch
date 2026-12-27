// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using System.Runtime.InteropServices;
using IceScreenTouch.Core;
using IceScreenTouch.Platform.Windows;

namespace IceScreenTouch.Windows.Tests;

/// <summary>
/// The parts of the keyboard hook that ask Windows, with the layouts installed on the machine. Another layout is loaded only
/// on a build server (it shows up in the language bar while it is loaded).
/// </summary>
public class KeyboardHookTests
{
    private const uint EventSystemForeground = 0x0003;

    [DllImport("user32.dll")]
    private static extern int GetKeyboardLayoutList(int count, [Out] nint[]? layouts);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern nint LoadKeyboardLayoutW(string id, uint flags);

    [DllImport("user32.dll")]
    private static extern bool UnloadKeyboardLayout(nint layout);

    [DllImport("user32.dll")]
    private static extern uint MapVirtualKeyExW(uint code, uint type, nint layout);

    [DllImport("user32.dll")]
    private static extern nint GetDesktopWindow();

    [DllImport("user32.dll")]
    private static extern void NotifyWinEvent(uint eventId, nint window, int objectId, int childId);

    private static nint[] InstalledLayouts()
    {
        var installed = new nint[GetKeyboardLayoutList(0, null)];
        _ = GetKeyboardLayoutList(installed.Length, installed);
        return installed;
    }

    [Fact]
    public void TheGermanLayoutHasAltGrCharactersAndDeadKeys()
    {
        const nint German = 0x04070407;
        var loaded = false;
        if (!InstalledLayouts().Contains(German))
        {
            if (Environment.GetEnvironmentVariable("CI") != "true")
            {
                return;
            }

            loaded = LoadKeyboardLayoutW("00000407", 0) == German;
            Assert.True(loaded);
        }

        try
        {
            PcCharacter? Read(int vk, bool shift = false, bool altGr = false) =>
                KeyboardHook.ToChar(vk, (int)MapVirtualKeyExW((uint)vk, 0, German), shift, altGr, German);

            Assert.Equal(new PcCharacter('@'), Read('Q', altGr: true));
            Assert.Equal(new PcCharacter('{'), Read('7', altGr: true));
            Assert.Null(Read('A', altGr: true));
            Assert.Equal(new PcCharacter('\u00B4', Dead: true), Read(0xDD)); // acute
            Assert.Equal(new PcCharacter('`', Dead: true), Read(0xDD, shift: true));
            Assert.Equal(new PcCharacter('^', Dead: true), Read(0xDC));
            Assert.Equal(new PcCharacter('e'), Read('E')); // the dead keys before it do not wait in Windows
        }
        finally
        {
            if (loaded)
            {
                UnloadKeyboardLayout(German);
            }
        }
    }

    [Fact]
    public void ThePlainUsAndJapaneseLayoutsHaveNothingOnAltGrAndNoDeadKeys()
    {
        var installed = InstalledLayouts();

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
        // The event itself, not a real switch of windows: the hook's thread must receive it in its message loop. The mirror
        // counts as focused only on this thread, so the hook takes no key that is really typed meanwhile.
        var sent = new List<KeyboardInputEvent>();
        var here = new ThreadLocal<bool>();
        var forwarder = new KeyboardForwarder(() => here.Value, (vk, _, _, altGr) => altGr ? null : vk == 0xDD ? new('´', Dead: true) : new('e'), sent.Add)
        {
            DeviceLayout = HidKeyboardLayout.German,
        };
        using var hook = new KeyboardHook(forwarder);
        hook.Start();

        for (var attempt = 0; attempt < 100 && !sent.Exists(e => e.Role == KeyRole.Character); attempt++)
        {
            sent.Clear();
            here.Value = true;
            forwarder.OnKey(0xDD, 0, true);
            forwarder.OnKey(0xDD, 0, false);
            here.Value = false;
            NotifyWinEvent(EventSystemForeground, GetDesktopWindow(), 0, 0);
            await Task.Delay(50);
            here.Value = true;
            forwarder.OnKey('E', 0, true);
            forwarder.OnKey('E', 0, false);
        }

        Assert.Equal(new HidKey(0x08), sent[0].Key); // e without its accent
    }
}
