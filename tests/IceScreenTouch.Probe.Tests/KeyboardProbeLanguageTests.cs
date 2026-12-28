// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using System.Net;
using System.Text;
using System.Text.Json;
using IceScreenTouch.Core;
using IceScreenTouch.Probe;

namespace IceScreenTouch.Probe.Tests;

/// <summary>A whole run of the typing test takes seconds, so these are classes of their own (classes run side by side).</summary>
public sealed class KeyboardProbeLanguageTests
{
    [Theory]
    [InlineData(HidKeyboardLayout.German)]
    [InlineData(HidKeyboardLayout.SpanishSpain)]
    [InlineData(HidKeyboardLayout.SpanishMexico)]
    public async Task PassesOnALanguageLayout(HidKeyboardLayout layout)
    {
        // With the device's dead keys: ^ and the like take a Space after them. < and > are left out for Spanish (Mexico).
        var (result, device) = await KeyboardProbeRun.RunAsync(layout, layout);

        Assert.True(result.Passed, string.Join("; ", result.Checks.Select(c => $"{c.Name}: {c.Ok} {c.Detail}")));
        Assert.Null(result.LikelyLayout);
        Assert.Equal(string.Empty, device.Text);
        Assert.Equal(
            layout != HidKeyboardLayout.SpanishMexico,
            result.Checks.Single(c => c.Name == KeyboardProbe.SymbolsCheck).Detail.Contains('<', StringComparison.Ordinal));
    }
}

/// <inheritdoc cref="KeyboardProbeLanguageTests"/>
public sealed class KeyboardProbeRecognitionTests
{
    [Theory]
    [InlineData(HidKeyboardLayout.Us, HidKeyboardLayout.German)]
    [InlineData(HidKeyboardLayout.Us, HidKeyboardLayout.SpanishSpain)]
    [InlineData(HidKeyboardLayout.Us, HidKeyboardLayout.SpanishMexico)]
    [InlineData(HidKeyboardLayout.German, HidKeyboardLayout.Us)]
    [InlineData(HidKeyboardLayout.SpanishSpain, HidKeyboardLayout.SpanishMexico)]
    [InlineData(HidKeyboardLayout.SpanishMexico, HidKeyboardLayout.SpanishSpain)]
    public async Task TheLayoutOfTheDeviceIsNamedAlsoWhenDeadKeysMeet(HidKeyboardLayout assumed, HidKeyboardLayout actual)
    {
        var (result, _) = await KeyboardProbeRun.RunAsync(assumed, actual);

        Assert.False(result.Passed);
        Assert.Equal(actual, result.LikelyLayout);
        Assert.False(result.NavigationKeysTaken);
        Assert.False(result.JapaneseInput);
    }
}

/// <summary>Runs the typing test against <see cref="FakeDevice"/>.</summary>
internal static class KeyboardProbeRun
{
    public static readonly HidKeyboardLayout[] All = Enum.GetValues<HidKeyboardLayout>();

    public static async Task<(KeyboardProbeResult Result, FakeDevice Device)> RunAsync(
        HidKeyboardLayout assumed, HidKeyboardLayout actual, bool japanese = false, bool smartPaste = false, bool navigationTaken = false)
    {
        var server = new ProbeServer(0, IPAddress.Loopback);
        server.Add("""{"type":"hello","pg":"keys","state":"visible","f":true,"v":""}""");
        var device = new FakeDevice(server, actual, japanese, smartPaste, navigationTaken);
        var result = await new KeyboardProbe(device, server, TextWriter.Null) { Quiet = TimeSpan.FromMilliseconds(60), StepTimeout = TimeSpan.FromSeconds(2), OtherLayouts = All }
            .RunAsync(assumed);
        return (result, device);
    }
}

/// <summary>A text box on a device with a hardware keyboard: turns key-down reports into the page's events.</summary>
internal sealed class FakeDevice(ProbeServer server, HidKeyboardLayout layout, bool japanese, bool smartPaste, bool navigationTaken) : IKeyboardSink
{
    private readonly StringBuilder _text = new();
    private int _start;
    private int _end;
    private string _clipboard = string.Empty;
    private byte _lastKey;
    private char? _dead;

    // From the recordings (tests/IceScreenTouch.Core.Tests/Data/device-keyboards.tsv).
    private static readonly Dictionary<HidKeyboardLayout, (int Modifiers, byte Usage)[]> DeadKeys = new()
    {
        [HidKeyboardLayout.German] = [(0, 0x2E), (2, 0x2E), (0, 0x64), (4, 0x11), (4, 0x18)],
        [HidKeyboardLayout.SpanishSpain] = [(0, 0x2F), (2, 0x2F), (0, 0x34), (2, 0x34), (4, 0x33)],
        [HidKeyboardLayout.SpanishMexico] = [(0, 0x2F), (2, 0x2F), (4, 0x11), (4, 0x18), (4, 0x31), (4, 0x34)],
    };

    public bool HasKeyboard => true;

    public string Text => _text.ToString();

    public ValueTask SendKeyboardAsync(byte modifiers, ReadOnlyMemory<byte> keys, CancellationToken cancellationToken)
    {
        RepeatHello();
        var key = keys.Length > 0 ? keys.Span[^1] : (byte)0;
        if (key == 0 && _lastKey == 0 && (modifiers & HidModifiers.LeftShift) != 0)
        {
            Post("keydown", "Shift"); // Safari reports a modifier pressed alone
        }

        if (key != 0 && key != _lastKey)
        {
            Press(new HidKey(key, modifiers));
        }

        _lastKey = key;
        return ValueTask.CompletedTask;
    }

    // The real page says hello every 2 s while it is in front (ProbeReadiness.KeysPageFreshSeconds is 6 s). A full
    // probe run takes about 5 s on an idle machine, so a single hello at the start goes stale on a slow runner and
    // the probe rightly stops with "no longer in front". Repeat it like the page does, while the page is visible.
    private void RepeatHello()
    {
        var hello = server.HelloFor(ProbePage.Keys);
        if (hello is { State: "visible" } && ProbeClock.Now() - hello.T >= 1.0)
        {
            server.Add(JsonSerializer.Serialize(new Dictionary<string, object?> { ["type"] = "hello", ["pg"] = "keys", ["state"] = "visible", ["f"] = true, ["v"] = Text }));
        }
    }

    private void Press(HidKey key)
    {
        var command = (key.Modifiers & HidModifiers.LeftGui) != 0;
        if (navigationTaken && key.Usage is 0x2C or HidKeyboard.LeftArrow or HidKeyboard.RightArrow)
        {
            return; // the device keeps the key for itself: the page sees nothing
        }

        Post("keydown", "k");
        switch (key.Usage)
        {
            case 0x04 when command:
                (_start, _end) = (0, _text.Length);
                Post("sel");
                return;
            case 0x06 when command:
                _clipboard = Text[_start.._end];
                return;
            case 0x19 when command:
                Insert(smartPaste && _start > 0 && _text[_start - 1] != ' ' ? " " + _clipboard : _clipboard);
                return;
            case HidKeyboard.Enter:
                Insert("\n");
                return;
            case HidKeyboard.Backspace:
                if (_start == _end && _start > 0)
                {
                    _start--;
                }

                _text.Remove(_start, _end - _start);
                _end = _start;
                Post("input");
                return;
            case HidKeyboard.LeftArrow:
                _start = _end = _start == _end ? Math.Max(0, _start - 1) : _start;
                Post("sel");
                return;
            case HidKeyboard.RightArrow:
                _start = _end = _start == _end ? Math.Min(_text.Length, _end + 1) : _end;
                Post("sel");
                return;
        }

        if (HidKeyboard.TryChar(key, layout, out var c))
        {
            // A dead key of the device waits for the next key, like on iOS: Space gives the symbol alone.
            if (_dead is { } dead)
            {
                _dead = null;
                Insert(c == ' ' ? dead.ToString() : DeadKeyComposition.TryCompose(dead, c, out var composed) ? composed.ToString() : $"{dead}{c}");
                return;
            }

            if (DeadKeys.GetValueOrDefault(layout)?.Contains((key.Modifiers & (HidModifiers.LeftShift | HidModifiers.LeftAlt), key.Usage)) == true)
            {
                _dead = c;
                return;
            }

            Insert(japanese && char.IsAsciiLetter(c) ? "あ" : c.ToString());
        }
    }

    private void Insert(string s)
    {
        _text.Remove(_start, _end - _start).Insert(_start, s);
        _start = _end = _start + s.Length;
        Post("input");
    }

    private void Post(string type, string? key = null) =>
        server.Add(JsonSerializer.Serialize(new Dictionary<string, object?> { ["type"] = type, ["key"] = key, ["v"] = Text, ["ss"] = _start, ["se"] = _end }));
}
