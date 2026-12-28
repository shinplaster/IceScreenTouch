// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using System.Net;
using System.Text;
using System.Text.Json;
using IceScreenTouch.Core;

namespace IceScreenTouch.Probe.Tests;

/// <summary>One run of the typing test against <see cref="FakeDevice"/>, in <see cref="VirtualTime"/>.</summary>
internal sealed record KeyboardProbeRun(KeyboardProbeResult Result, FakeDevice Device, string Output, TimeSpan Duration)
{
    public static readonly HidKeyboardLayout[] All = Enum.GetValues<HidKeyboardLayout>();

    /// <summary>Whether <paramref name="check"/> passed.</summary>
    public bool Ok(string check) => Result.Checks.Single(c => c.Name == check).Ok;

    /// <summary>What <paramref name="check"/> says.</summary>
    public string Detail(string check) => Result.Checks.Single(c => c.Name == check).Detail;

    /// <summary>The checks that failed.</summary>
    public string[] Failed => [.. Result.Checks.Where(c => !c.Ok).Select(c => c.Name)];

    public static async Task<KeyboardProbeRun> RunAsync(
        HidKeyboardLayout assumed, HidKeyboardLayout actual, Action<FakeDevice>? setUp = null, TimeSpan? lateWait = null)
    {
        var time = new VirtualTime();
        var server = new ProbeServer(0, IPAddress.Loopback, time.Seconds);
        var device = new FakeDevice(server, time, actual);
        setUp?.Invoke(device);
        device.OpenPage();
        var output = new StringWriter();
        var probe = new KeyboardProbe(device, server, output) { Time = time, OtherLayouts = All, LateWait = lateWait ?? KeyboardProbe.DefaultLateWait };
        var start = time.Seconds();
        var result = await probe.RunAsync(assumed);
        return new KeyboardProbeRun(result, device, output.ToString(), TimeSpan.FromSeconds(time.Seconds() - start));
    }
}

/// <summary>
/// A clock without real waiting: a delay moves the time on at once, and what was scheduled up to then happens on the way.
/// For code that waits for one thing at a time, like the typing test.
/// </summary>
internal sealed class VirtualTime : TimeProvider
{
    private readonly PriorityQueue<Action, (long At, long Order)> _scheduled = new();
    private long _now;
    private long _order;

    public override long TimestampFrequency => TimeSpan.TicksPerSecond;

    public override long GetTimestamp() => _now;

    public double Seconds() => TimeSpan.FromTicks(_now).TotalSeconds;

    public void Schedule(TimeSpan delay, Action action) => _scheduled.Enqueue(action, (_now + delay.Ticks, _order++));

    public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
    {
        Assert.Equal(Timeout.InfiniteTimeSpan, period);
        var end = _now + dueTime.Ticks;
        while (_scheduled.TryPeek(out var action, out var due) && due.At <= end)
        {
            _scheduled.Dequeue();
            _now = due.At;
            action();
        }

        _now = end;
        callback(state);
        return new Done();
    }

    private sealed class Done : ITimer
    {
        public bool Change(TimeSpan dueTime, TimeSpan period) => false;

        public void Dispose()
        {
        }

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}

/// <summary>A report of the page (<see cref="FakeDevice"/>): what happened, and the box after it.</summary>
internal sealed record PageReport(string Type, string? Key, string Text, int Start, int End);

/// <summary>A text box on a device with a hardware keyboard: turns key-down reports into the page's events.</summary>
internal sealed class FakeDevice(ProbeServer server, VirtualTime time, HidKeyboardLayout layout) : IKeyboardSink
{
    private readonly StringBuilder _text = new();
    private int _start;
    private int _end;
    private long _seq;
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

    /// <summary>The input source is Japanese.</summary>
    public bool Japanese { get; set; }

    /// <summary>iOS puts a space before the pasted text.</summary>
    public bool SmartPaste { get; set; }

    /// <summary>The device keeps Space and the arrows for itself (Full Keyboard Access).</summary>
    public bool NavigationTaken { get; set; }

    /// <summary>A key the device does nothing with (the page still sees the key).</summary>
    public Func<HidKey, bool> Ignores { get; set; } = _ => false;

    /// <summary>How long a report is on its way to the PC (null: it never arrives).</summary>
    public Func<PageReport, TimeSpan?> Delay { get; set; } = _ => TimeSpan.Zero;

    /// <summary>What the page says about itself in its hellos.</summary>
    public string State { get; set; } = "visible";

    /// <summary>Another app comes to the front: the page says so at once.</summary>
    public void LeaveFront()
    {
        State = "hidden";
        Post("hello");
    }

    /// <summary>How many key reports the PC sent.</summary>
    public int Reports { get; private set; }

    /// <summary>The page says hello now and every 2 s, like the real one.</summary>
    public void OpenPage()
    {
        Post("hello");
        time.Schedule(TimeSpan.FromSeconds(2), OpenPage);
    }

    public ValueTask SendKeyboardAsync(byte modifiers, ReadOnlyMemory<byte> keys, CancellationToken cancellationToken)
    {
        Reports++;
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

    private void Press(HidKey key)
    {
        var command = (key.Modifiers & HidModifiers.LeftGui) != 0;
        if (NavigationTaken && key.Usage is 0x2C or HidKeyboard.LeftArrow or HidKeyboard.RightArrow)
        {
            return; // the device keeps the key for itself: the page sees nothing
        }

        Post("keydown", command ? "Command" : "k");
        if (Ignores(key))
        {
            return;
        }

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
                Insert(SmartPaste && _start > 0 && _text[_start - 1] != ' ' ? " " + _clipboard : _clipboard);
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

            Insert(Japanese && char.IsAsciiLetter(c) ? "あ" : c.ToString());
        }
    }

    private void Insert(string s)
    {
        _text.Remove(_start, _end - _start).Insert(_start, s);
        _start = _end = _start + s.Length;
        Post("input");
    }

    // Each report is a request of its own: a slow one arrives after those the page sent later.
    private void Post(string type, string? key = null)
    {
        var json = JsonSerializer.Serialize(new Dictionary<string, object?>
        {
            ["type"] = type,
            ["key"] = key,
            ["pg"] = type == "hello" ? "keys" : null,
            ["state"] = type == "hello" ? State : null,
            ["f"] = type == "hello" ? true : null,
            ["seq"] = ++_seq,
            ["v"] = Text,
            ["ss"] = _start,
            ["se"] = _end,
        });
        if (Delay(new PageReport(type, key, Text, _start, _end)) is not { } delay)
        {
            return;
        }

        if (delay == TimeSpan.Zero)
        {
            server.Add(json);
        }
        else
        {
            time.Schedule(delay, () => server.Add(json));
        }
    }
}
