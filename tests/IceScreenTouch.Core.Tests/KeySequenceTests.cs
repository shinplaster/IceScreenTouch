// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using System.Threading.Channels;
using IceScreenTouch.Core;
using Microsoft.Extensions.Time.Testing;

namespace IceScreenTouch.Core.Tests;

/// <summary>
/// Characters that take several key presses go out as one unit: the order, the waits for a slow device, and what happens
/// when it is cut short, for the relay (the user's keys) and for <see cref="KeyboardTyping"/> (the probe, the API).
/// </summary>
public class KeySequenceTests
{
    private const byte Shift = HidModifiers.LeftShift;

    // "á" on Spanish (Spain).
    private static readonly HidKey[] AcuteA = [new(0x34), new(0x04)];
    private static readonly string[] AcuteAReports = ["00:34", "-", "00:04", "-"];

    private static KeyboardInputEvent Down(int code, byte usage, byte modifiers = 0, KeyRole role = KeyRole.Character) =>
        new(code, true, new HidKey(usage, modifiers), role);

    private static KeyboardInputEvent Up(int code) => new(code, false, default, KeyRole.Character);

    private static KeyboardInputEvent Sequence(int code, params HidKey[] presses) => new(code, true, default, KeyRole.Sequence, presses);

    private static string Show(KeyboardReport r) =>
        r.Keys.Count == 0 && r.Modifiers == 0 ? "-" : $"{r.Modifiers:X2}:{string.Join('+', r.Keys.Select(k => $"{k:X2}"))}";

    private static List<KeyboardReport> Reports(params HidKey[] presses) =>
        [.. new KeyboardRelay().ApplySequence(Sequence(1, presses))];

    // ---- the relay ----

    [Fact]
    public void ASequencePressesAndReleasesEachKeyWithItsOwnModifiers()
    {
        var relay = new KeyboardRelay();

        Assert.Equal(["02:34", "-", "02:18", "-"], relay.ApplySequence(Sequence(1, new HidKey(0x34, Shift), new HidKey(0x18, Shift))).Select(Show));
        Assert.Equal(KeyboardReport.Released, relay.Last);
        Assert.Equal(0, relay.HeldKeys);
        Assert.Equal(
            ["00:64", "-", "00:2C", "-", "00:64", "-", "00:2C", "-"],
            relay.ApplySequence(Sequence(1, new(0x64), new(0x2C), new(0x64), new(0x2C))).Select(Show));
    }

    [Theory]
    [InlineData(0x04, 0)] // the same key as the second press
    [InlineData(0x08, 0)]
    [InlineData(0x08, HidModifiers.LeftShift)]
    public void AKeyStillHeldIsReleasedFirstAndNotPressedAgain(byte usage, byte modifiers)
    {
        var relay = new KeyboardRelay();
        relay.Apply(Down(65, usage, modifiers));

        Assert.Equal(["-", .. AcuteAReports], relay.ApplySequence(Sequence(222, AcuteA)).Select(Show));
        Assert.Equal(0, relay.HeldKeys);
        Assert.Null(relay.Apply(Up(65))); // its own release comes later and sends nothing
        Assert.Equal("00:05", Show(relay.Apply(Down(66, 0x05))!)); // the next report does not press it again
    }

    [Fact]
    public void OnlyASequenceIsASequence()
    {
        var relay = new KeyboardRelay();

        Assert.Throws<ArgumentException>(() => relay.Apply(Sequence(1, AcuteA)));
        Assert.Throws<ArgumentException>(() => relay.ApplySequence(Down(65, 0x04)));
        Assert.Throws<ArgumentException>(() => relay.ApplySequence(Sequence(1)));
    }

    private static async Task<SlowDevice> RelayAsync(SlowDevice device, params KeyboardInputEvent[] events)
    {
        var input = Channel.CreateUnbounded<KeyboardInputEvent>();
        foreach (var e in events)
        {
            input.Writer.TryWrite(e);
        }

        input.Writer.TryComplete();
        await device.Time.Drive(new ValueTask(new KeyboardRelay().RunAsync(input.Reader, device, device.Lines.Add, device.Lines.Add)));
        return device;
    }

    [Fact]
    public async Task TheRelaySendsASequenceInOrderAndLogsNoKeys()
    {
        var device = await RelayAsync(new SlowDevice(), Down(69, 0x08), Sequence(222, AcuteA), Up(69), Down(66, 0x05), Up(66));

        Assert.Equal(["00:08", "-", .. AcuteAReports, "00:05", "-"], device.Delivered);
        Assert.Equal(["[keys] 1 key(s) held", "[keys] 1 key(s) held", "[keys] released", "[keys] 1 key(s) held", "[keys] released"], device.Lines);
    }

    [Fact]
    public async Task ASlowDeviceStillGetsEveryReportFromTheRelay()
    {
        // Each notification takes 120 ms: the ordinary path gives up after 50 ms and skips reports while it is busy.
        var device = await RelayAsync(new SlowDevice { Takes = TimeSpan.FromMilliseconds(120) }, Down(69, 0x08), Sequence(222, AcuteA));

        Assert.Equal(["00:08", "-", .. AcuteAReports], device.Delivered);
    }

    [Fact]
    public async Task WithoutAKeyboardNothingIsSentButTheStateIsKept()
    {
        var device = await RelayAsync(new SlowDevice { HasKeyboard = false }, Sequence(222, AcuteA));

        Assert.Empty(device.Delivered);
        Assert.Empty(device.Lines);
    }

    [Fact]
    public async Task AFailedSequenceDoesNotEndTheRelay()
    {
        var device = await RelayAsync(new SlowDevice { ThrowOnSequence = true }, Sequence(222, AcuteA), Down(66, 0x05), Up(66));

        Assert.Equal(["-", "00:05", "-"], device.Delivered); // released, then the next key as usual
        Assert.Contains(device.Lines, l => l.StartsWith("[keys] cannot send a key sequence", StringComparison.Ordinal));
    }

    [Fact]
    public async Task StoppingTheRelayInTheMiddleReleasesTheKeys()
    {
        var device = new SlowDevice { Takes = TimeSpan.FromMilliseconds(40) };
        var input = Channel.CreateUnbounded<KeyboardInputEvent>();
        using var stop = new CancellationTokenSource();
        device.OnDelivered = report =>
        {
            if (report == "00:34")
            {
                stop.Cancel();
            }
        };
        input.Writer.TryWrite(Sequence(222, AcuteA));
        await device.Time.Drive(new ValueTask(new KeyboardRelay().RunAsync(input.Reader, device, cancellationToken: stop.Token)));
        device.Time.Wait(200); // the release was skipped behind the notification on its way: it follows

        Assert.Equal("00:34", device.Delivered[0]);
        Assert.Equal("-", device.Delivered[^1]);
        Assert.DoesNotContain("00:04", device.Delivered);
    }

    [Fact]
    public async Task TheApiGivesWayToASequenceAndItCountsAsUserInput()
    {
        var time = new FakeTimeProvider();
        var arbiter = new ApiInputArbiter(time);
        var acquiring = arbiter.TryAcquireAsync().AsTask();
        Assert.True(arbiter.CompleteAcquire(bridgeIdle: true));
        var lease = (await acquiring).Lease!;
        var device = new SlowDevice(time);
        var input = Channel.CreateUnbounded<KeyboardInputEvent>();
        var run = new KeyboardRelay().RunAsync(input.Reader, device, arbiter: arbiter);
        var interrupted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        await using var registration = lease.UserInput.Register(() => interrupted.TrySetResult());

        input.Writer.TryWrite(Sequence(222, AcuteA));
        await interrupted.Task.WaitAsync(TimeSpan.FromSeconds(10));
        Assert.Empty(device.Delivered); // held back while the API has the input
        time.Advance(TimeSpan.FromMinutes(1));
        var givenBack = time.GetUtcNow();
        await lease.DisposeAsync();
        input.Writer.TryComplete();

        // The relay goes on from the lease on another thread: the clock moves in step with real time, so it cannot run ahead.
        var patience = System.Diagnostics.Stopwatch.StartNew();
        while (!run.IsCompleted && patience.Elapsed < TimeSpan.FromSeconds(30))
        {
            time.AdvanceInline(TimeSpan.FromMilliseconds(5));
            await Task.Delay(1);
        }

        await run.WaitAsync(TimeSpan.FromSeconds(1));

        Assert.Equal(AcuteAReports, device.Delivered);
        Assert.False(arbiter.UserInputActive);
        Assert.True(arbiter.LastUserInput > givenBack); // stamped at its end
    }

    [Fact]
    public async Task ASequenceIsDroppedWhileTheProbeTakesThePhone()
    {
        var arbiter = new ApiInputArbiter();
        arbiter.SetSuspendWanted(true);
        var device = new SlowDevice();
        var input = Channel.CreateUnbounded<KeyboardInputEvent>();
        input.Writer.TryWrite(Sequence(222, AcuteA));
        input.Writer.TryComplete();
        await device.Time.Drive(new ValueTask(new KeyboardRelay().RunAsync(input.Reader, device, arbiter: arbiter)));

        Assert.Empty(device.Delivered);
        Assert.False(arbiter.UserInputActive);
    }

    // ---- typing text ----

    private static async Task<(string Skipped, SlowDevice Device)> TypeAsync(string text, HidKeyboardLayout layout, SlowDevice device, CancellationToken cancellationToken = default)
    {
        var skipped = await device.Time.Drive(device.TypeAsync(text, layout, time: device.Time, cancellationToken: cancellationToken));
        return (skipped, device);
    }

    [Fact]
    public async Task TextUsesTheKeysOfTheLayoutAndSkipsWhatItDoesNotHave()
    {
        var pressed = new List<char>();
        var device = new SlowDevice();
        var skipped = await device.Time.Drive(device.TypeAsync("á@²", HidKeyboardLayout.SpanishSpain, pressed: pressed.Add, time: device.Time));

        Assert.Equal("²", skipped);
        Assert.Equal([.. AcuteAReports, "04:", "04:1F", "04:", "-"], device.Delivered);
        Assert.Equal(['á', '@'], pressed);
    }

    [Fact]
    public async Task ASlowDeviceStillGetsEveryReportOfTypedText()
    {
        var (skipped, device) = await TypeAsync("áá", HidKeyboardLayout.SpanishSpain, new SlowDevice { Takes = TimeSpan.FromMilliseconds(120) });

        Assert.Empty(skipped);
        Assert.Equal([.. AcuteAReports, .. AcuteAReports], device.Delivered);
    }

    [Fact]
    public async Task ACharacterThatDoesNotGetThroughIsReportedAndTheTextGoesOn()
    {
        var device = new SlowDevice { Takes = TimeSpan.FromMilliseconds(10) };
        device.OnDelivered = _ => device.Takes = device.Delivered.Count == 1 ? TimeSpan.FromSeconds(2) : TimeSpan.FromMilliseconds(10);
        var (skipped, _) = await TypeAsync("áb", HidKeyboardLayout.SpanishSpain, device);

        Assert.Equal("á", skipped);
        Assert.DoesNotContain("00:04", device.Delivered); // never the plain letter alone
        Assert.Equal(OrderedSendResult.TooSlow, device.LastResult);
    }

    [Fact]
    public async Task UsTextNeverGoesThroughTheSequencePath()
    {
        var device = new SlowDevice { ThrowOnSequence = true };
        var (skipped, _) = await TypeAsync(string.Concat(Enumerable.Range(' ', '~' - ' ' + 1).Select(i => (char)i)) + "é", HidKeyboardLayout.Us, device);

        Assert.Equal("é", skipped);
        Assert.Null(device.LastResult);
    }

    [Fact]
    public async Task CancellingTypedTextInTheMiddleOfACharacterReleasesTheKeysAndThrows()
    {
        using var stop = new CancellationTokenSource();
        var device = new SlowDevice();
        device.OnDelivered = report =>
        {
            if (report == "00:34")
            {
                stop.Cancel();
            }
        };

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => TypeAsync("áb", HidKeyboardLayout.SpanishSpain, device, stop.Token));
        Assert.Equal(["00:34", "-"], device.Delivered.Distinct());
    }

    // ---- the ordered send itself ----

    [Fact]
    public async Task TheReportsAreApartAndEachWaitsForTheOneBefore()
    {
        var device = new SlowDevice { Takes = TimeSpan.FromMilliseconds(30) };
        Assert.True(await device.Time.Drive(device.SendKeyboardSequenceAsync(Reports(AcuteA), CancellationToken.None)));

        Assert.Equal([0, 45, 90, 135], device.Started.Select(t => (int)t.TotalMilliseconds));
    }

    [Theory]
    [InlineData(480, OrderedSendResult.Sent)]
    [InlineData(520, OrderedSendResult.TooSlow)]
    public async Task AReportMayTakeHalfASecond(int milliseconds, OrderedSendResult expected)
    {
        var device = new SlowDevice { Takes = TimeSpan.FromMilliseconds(milliseconds) };
        var sent = await device.Time.Drive(device.SendKeyboardSequenceAsync(Reports(AcuteA), CancellationToken.None));

        Assert.Equal(expected == OrderedSendResult.Sent, sent);
        Assert.Equal(expected, device.LastResult);
    }

    [Fact]
    public async Task AnEarlierNotificationIsWaitedForWithinTheSameLimit()
    {
        var device = new SlowDevice { Takes = TimeSpan.FromMilliseconds(200) };
        await device.Time.Drive(device.SendKeyboardAsync(0, new byte[] { 0x05 }, CancellationToken.None)); // gives up after 50 ms
        device.Takes = TimeSpan.FromMilliseconds(10);
        Assert.True(await device.Time.Drive(device.SendKeyboardSequenceAsync(Reports(AcuteA), CancellationToken.None)));
        Assert.Equal(["00:05", .. AcuteAReports], device.Delivered);

        var stuck = new SlowDevice { Takes = TimeSpan.FromSeconds(5) };
        await stuck.Time.Drive(stuck.SendKeyboardAsync(0, new byte[] { 0x05 }, CancellationToken.None));
        stuck.Takes = TimeSpan.Zero;
        Assert.False(await stuck.Time.Drive(stuck.SendKeyboardSequenceAsync(Reports(AcuteA), CancellationToken.None)));
        Assert.Equal(OrderedSendResult.TooSlow, stuck.LastResult);
        Assert.Single(stuck.Started); // nothing of the sequence went out
    }

    [Theory]
    [InlineData(1, OrderedSendResult.Lost)]
    [InlineData(3, OrderedSendResult.Lost)]
    public async Task ALostReportEndsIt(int lost, OrderedSendResult expected)
    {
        var device = new SlowDevice { LoseReport = lost };
        Assert.False(await device.Time.Drive(device.SendKeyboardSequenceAsync(Reports(AcuteA), CancellationToken.None)));

        Assert.Equal(expected, device.LastResult);
        Assert.Equal([.. AcuteAReports.Take(lost - 1), "-"], device.Delivered); // nothing after it but the release
        Assert.Equal(["release"], device.Endings);
    }

    [Theory]
    [InlineData(0, OrderedSendResult.NoReceiver)]
    [InlineData(2, OrderedSendResult.ReceiverGone)]
    public async Task ADeviceThatGoesAwayGetsNoMoreAndNobodyElseDoes(int reports, OrderedSendResult expected)
    {
        var device = new SlowDevice { GoneAfter = reports };
        Assert.False(await device.Time.Drive(device.SendKeyboardSequenceAsync(Reports(AcuteA), CancellationToken.None)));

        Assert.Equal(expected, device.LastResult);
        Assert.Equal(["release"], device.Endings);
        Assert.Equal(reports, device.Started.Count - 1); // only the release (the peripheral has nobody to send it to)
    }

    [Fact]
    public async Task EverySequenceEndsWithExactlyOneEnding()
    {
        var delivered = new SlowDevice();
        Assert.True(await delivered.Time.Drive(delivered.SendKeyboardSequenceAsync(Reports(AcuteA), CancellationToken.None)));
        Assert.Equal(["end"], delivered.Endings);

        var slow = new SlowDevice { Takes = TimeSpan.FromSeconds(2) };
        Assert.False(await slow.Time.Drive(slow.SendKeyboardSequenceAsync(Reports(AcuteA), CancellationToken.None)));
        Assert.Equal(["release"], slow.Endings);

        using var stop = new CancellationTokenSource();
        var cancelled = new SlowDevice { OnDelivered = _ => stop.Cancel() };
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => cancelled.Time.Drive(cancelled.SendKeyboardSequenceAsync(Reports(AcuteA), stop.Token)));
        Assert.Equal(["release"], cancelled.Endings);

        var endings = new List<string>();
        await Assert.ThrowsAsync<ObjectDisposedException>(() => OrderedReportSend.RunToReleaseAsync(
            Reports(AcuteA),
            (_, _) => throw new ObjectDisposedException("device"),
            () => throw new InvalidOperationException("not delivered"),
            () =>
            {
                endings.Add("release");
                return Task.CompletedTask;
            }));
        Assert.Equal(["release"], endings);
    }

    /// <summary>
    /// A device behind the two paths of the HID peripheral, on a fake clock: ordinary reports are given up after 50 ms and
    /// skipped while an earlier one is on its way; a sequence goes through <see cref="OrderedReportSend"/>.
    /// </summary>
    private sealed class SlowDevice(FakeTimeProvider? time = null) : IKeyboardSink
    {
        private readonly DateTimeOffset _start = (time ?? new FakeTimeProvider()).GetUtcNow();
        private Task _pending = Task.CompletedTask;
        private KeyboardReport? _missed;

        public FakeTimeProvider Time { get; } = time ?? new FakeTimeProvider();

        public bool HasKeyboard { get; init; } = true;

        /// <summary>How long a notification takes.</summary>
        public TimeSpan Takes { get; set; }

        public bool ThrowOnSequence { get; init; }

        /// <summary>The number (from 1) of the report that is lost.</summary>
        public int LoseReport { get; init; }

        /// <summary>The device is gone after this many reports.</summary>
        public int GoneAfter { get; init; } = int.MaxValue;

        public Action<string>? OnDelivered { get; set; }

        public List<string> Delivered { get; } = [];

        public List<TimeSpan> Started { get; } = [];

        public List<string> Lines { get; } = [];

        public OrderedSendResult? LastResult { get; private set; }

        /// <summary>How each sequence ended: "end" (all delivered) or "release" (cut short, the keys are released).</summary>
        public List<string> Endings { get; } = [];

        public async ValueTask SendKeyboardAsync(byte modifiers, ReadOnlyMemory<byte> keys, CancellationToken cancellationToken)
        {
            var report = new KeyboardReport(modifiers, keys.ToArray());
            if (!_pending.IsCompleted)
            {
                // Skipped while it is busy; it gets the latest one afterwards.
                _missed = report;
                return;
            }

            _pending = NotifyAsync(report);
            await _pending.WaitAsync(TimeSpan.FromMilliseconds(50), Time, cancellationToken).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
            cancellationToken.ThrowIfCancellationRequested();
        }

        public async ValueTask<bool> SendKeyboardSequenceAsync(IReadOnlyList<KeyboardReport> reports, CancellationToken cancellationToken)
        {
            if (ThrowOnSequence)
            {
                throw new InvalidOperationException("no sequences here");
            }

            LastResult = await OrderedReportSend.RunToReleaseAsync(
                reports,
                (report, _) =>
                {
                    if (Started.Count >= GoneAfter)
                    {
                        return ValueTask.FromResult(OrderedStep.Gone);
                    }

                    if (!_pending.IsCompleted)
                    {
                        return ValueTask.FromResult(OrderedStep.Busy(_pending));
                    }

                    var sent = NotifyAsync(report);
                    _pending = sent;
                    return ValueTask.FromResult(OrderedStep.Started(sent));
                },
                () =>
                {
                    Endings.Add("end");
                    return Task.CompletedTask;
                },
                async () =>
                {
                    Endings.Add("release");
                    await SendKeyboardAsync(0, ReadOnlyMemory<byte>.Empty, CancellationToken.None).ConfigureAwait(false);
                },
                Time,
                cancellationToken).ConfigureAwait(false);
            return LastResult == OrderedSendResult.Sent;
        }

        private async Task<bool> NotifyAsync(KeyboardReport report)
        {
            Started.Add(Time.GetUtcNow() - _start);
            var number = Started.Count;
            if (Takes > TimeSpan.Zero)
            {
                await Task.Delay(Takes, Time).ConfigureAwait(false);
            }

            if (number == LoseReport)
            {
                return false;
            }

            Delivered.Add(Show(report));
            OnDelivered?.Invoke(Show(report));
            if (_missed is { } missed)
            {
                _missed = null;
                await NotifyAsync(missed).ConfigureAwait(false);
            }

            return true;
        }
    }
}
