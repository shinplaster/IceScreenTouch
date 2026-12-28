// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using System.Net;
using IceScreenTouch.Core;

namespace IceScreenTouch.Probe.Tests;

/// <summary>Reports of the page that arrive late, in another order or never (an iPad failed this way with the right layout, 2026-12-28).</summary>
public sealed class KeyboardProbeLateTests
{
    private const HidKeyboardLayout Spain = HidKeyboardLayout.SpanishSpain;

    private static readonly TimeSpan NoWait = TimeSpan.Zero;

    private static TimeSpan Ms(int ms) => TimeSpan.FromMilliseconds(ms);

    // The last symbol of the test arrives after the page has been quiet for the usual 0.5 s.
    private static Action<FakeDevice> LastSymbolAfter(TimeSpan delay) =>
        d => d.Delay = r => r.Type == "input" && r.Text.EndsWith('~') ? delay : TimeSpan.Zero;

    private static Action<FakeDevice> SelectionAfter(TimeSpan? delay) =>
        d => d.Delay = r => r.Type == "sel" && r.Start == 0 && r.End == r.Text.Length ? delay : TimeSpan.Zero;

    [Fact]
    public async Task ALastSymbolThatIsLateIsWaitedFor()
    {
        // Recorded at 14:30: the symbols without the "~", and the "~" in front of what the editing keys typed.
        var before = await KeyboardProbeRun.RunAsync(Spain, Spain, LastSymbolAfter(Ms(700)), NoWait);
        Assert.Equal([KeyboardProbe.SymbolsCheck], before.Failed);

        var run = await KeyboardProbeRun.RunAsync(Spain, Spain, LastSymbolAfter(Ms(700)));

        Assert.Empty(run.Failed);
        Assert.Contains("symbols: arrived late", run.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ASymbolLaterThanTheWaitFailsOnlyItsOwnCheck()
    {
        var run = await KeyboardProbeRun.RunAsync(Spain, Spain, d => d.Delay = r => r.Text.EndsWith('~') ? Ms(2700) : TimeSpan.Zero);

        Assert.Equal([KeyboardProbe.SymbolsCheck], run.Failed);
        Assert.EndsWith("|`\"", run.Detail(KeyboardProbe.SymbolsCheck), StringComparison.Ordinal);
        Assert.Null(run.Result.LikelyLayout);
    }

    [Fact]
    public async Task ALetterLaterThanTheWaitFailsOnlyItsOwnCheck()
    {
        var run = await KeyboardProbeRun.RunAsync(Spain, Spain, d => d.Delay = r => r.Text == KeyboardProbe.Letters ? Ms(2700) : TimeSpan.Zero);

        Assert.Equal([KeyboardProbe.LettersCheck], run.Failed);
        Assert.Null(run.Result.LikelyLayout);
        Assert.False(run.Result.NavigationKeysTaken);
    }

    [Fact]
    public async Task ASelectionThatIsLateIsWaitedFor()
    {
        // Recorded at 14:32: "selection 44..44 of 46 characters", the cursor from before Command+A.
        var before = await KeyboardProbeRun.RunAsync(Spain, Spain, SelectionAfter(Ms(900)), NoWait);
        Assert.Equal([KeyboardProbe.SelectAllCheck, KeyboardProbe.PasteCheck], before.Failed);
        Assert.Equal("selection 44..44 of 46 characters", before.Detail(KeyboardProbe.SelectAllCheck));
        Assert.Equal("not tried: Command+A did not select the text", before.Detail(KeyboardProbe.PasteCheck));

        var run = await KeyboardProbeRun.RunAsync(Spain, Spain, SelectionAfter(Ms(900)));
        Assert.Empty(run.Failed);
        Assert.Equal("selection 0..46 of 46 characters", run.Detail(KeyboardProbe.SelectAllCheck));
    }

    [Fact]
    public async Task ASelectionWhoseReportIsLostComesWithTheNextHello()
    {
        var run = await KeyboardProbeRun.RunAsync(Spain, Spain, SelectionAfter(null));

        Assert.Empty(run.Failed);
    }

    [Fact]
    public async Task ReportsThatOvertakeEachOtherAreReadInTheOrderOfThePage()
    {
        // The keydown of Command+A still has the old cursor; it arrives after the selection.
        var run = await KeyboardProbeRun.RunAsync(Spain, Spain, d => d.Delay = r => r.Type == "keydown" ? Ms(120) : TimeSpan.Zero, NoWait);

        Assert.Empty(run.Failed);
    }

    [Fact]
    public async Task APastedTextThatIsLateIsWaitedFor()
    {
        var run = await KeyboardProbeRun.RunAsync(Spain, Spain, d => d.Delay = r => r.Text.Length > 50 ? Ms(1500) : TimeSpan.Zero);

        Assert.Empty(run.Failed);
        Assert.Contains("copy and paste: arrived late", run.Output, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(HidKeyboardLayout.Us)]
    [InlineData(HidKeyboardLayout.German)]
    [InlineData(Spain)]
    public async Task ARightResultTakesNoLongerThanBefore(HidKeyboardLayout layout)
    {
        var run = await KeyboardProbeRun.RunAsync(layout, layout);
        var without = await KeyboardProbeRun.RunAsync(layout, layout, lateWait: NoWait);

        Assert.Empty(run.Failed);
        Assert.Equal(without.Duration, run.Duration);
        Assert.DoesNotContain("arrived late", run.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ACharacterThatNeverArrivesStillFails()
    {
        Assert.True(HidKeyboard.TryMapPresses('|', Spain, out var bar, out _));
        void Ignore(FakeDevice d) => d.Ignores = k => k == bar;
        var run = await KeyboardProbeRun.RunAsync(Spain, Spain, Ignore);
        var without = await KeyboardProbeRun.RunAsync(Spain, Spain, Ignore, NoWait);

        Assert.Equal([KeyboardProbe.SymbolsCheck], run.Failed);
        Assert.Equal(without.Result.Checks, run.Result.Checks);
        Assert.InRange((run.Duration - without.Duration).TotalSeconds, 1.95, 2.1); // one wait
    }

    [Fact]
    public async Task ASelectAllTheDeviceIgnoresStillFails()
    {
        var run = await KeyboardProbeRun.RunAsync(Spain, Spain, d => d.Ignores = k => k == new HidKey(0x04, HidModifiers.LeftGui));

        Assert.Equal([KeyboardProbe.SelectAllCheck, KeyboardProbe.PasteCheck], run.Failed);
        Assert.Equal("selection 44..44 of 46 characters", run.Detail(KeyboardProbe.SelectAllCheck));
    }

    [Theory]
    [InlineData(HidKeyboardLayout.Us, HidKeyboardLayout.German)]
    [InlineData(HidKeyboardLayout.Us, Spain)]
    [InlineData(HidKeyboardLayout.German, HidKeyboardLayout.Us)]
    [InlineData(HidKeyboardLayout.Us, HidKeyboardLayout.Jis)]
    public async Task AWrongLayoutFailsWithTheSameChecksAndHintAsWithoutTheWait(HidKeyboardLayout assumed, HidKeyboardLayout actual)
    {
        var run = await KeyboardProbeRun.RunAsync(assumed, actual);
        var without = await KeyboardProbeRun.RunAsync(assumed, actual, lateWait: NoWait);

        Assert.Contains(KeyboardProbe.SymbolsCheck, run.Failed);
        Assert.Equal(actual, run.Result.LikelyLayout);
        Assert.Equal(without.Result.Checks, run.Result.Checks);
        Assert.InRange((run.Duration - without.Duration).TotalSeconds, 1.95, 2.1 * run.Failed.Length);
    }

    [Fact]
    public async Task APageThatLeavesTheFrontDuringTheWaitGetsNoMoreKeys()
    {
        var time = new VirtualTime();
        var server = new ProbeServer(0, IPAddress.Loopback, time.Seconds);
        var device = new FakeDevice(server, time, Spain);
        var (early, sent, left) = (0, 0, false);

        // No report has the "~", the hellos neither: the test waits for it, and the page leaves meanwhile.
        device.Delay = r =>
        {
            if (left || !r.Text.EndsWith('~'))
            {
                return TimeSpan.Zero;
            }

            if (r.Type == "input")
            {
                time.Schedule(Ms(600), () => early = device.Reports);
                time.Schedule(Ms(1000), () =>
                {
                    (left, sent) = (true, device.Reports);
                    device.LeaveFront();
                });
            }

            return null;
        };
        device.OpenPage();

        await Assert.ThrowsAsync<ProbePageLeftException>(() => new KeyboardProbe(device, server, TextWriter.Null) { Time = time }.RunAsync(Spain));

        Assert.NotEqual(0, sent);
        Assert.Equal(early, sent); // nothing was typed during the wait
        Assert.Equal(sent, device.Reports); // nor after the page left
    }
}
