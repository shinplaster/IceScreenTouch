// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using System.Net;
using System.Text;
using System.Text.Json;
using IceScreenTouch.Core;
using IceScreenTouch.Probe;

namespace IceScreenTouch.Probe.Tests;

public sealed class KeyboardProbeTests
{
    [Fact]
    public void PredictsWhatTheOtherLayoutTypes()
    {
        // US keys for @ " : = are JIS " * + ^ (Shift+2, Shift+', Shift+;, =)
        Assert.Equal("\"*+^", KeyboardProbe.Predict("@\":=", HidKeyboardLayout.Us, HidKeyboardLayout.Jis));
        Assert.Equal("@\":=", KeyboardProbe.Predict("@\":=", HidKeyboardLayout.Us, HidKeyboardLayout.Us));
        Assert.Equal("abc 123", KeyboardProbe.Predict("abc 123", HidKeyboardLayout.Jis, HidKeyboardLayout.Us));
    }

    [Fact]
    public void TextHelpers()
    {
        Assert.Equal("xyz", KeyboardProbe.Typed("ab", "abxyz"));
        Assert.Equal("q", KeyboardProbe.Typed("ab", "q"));
        Assert.Equal("'\"'\"\n", KeyboardProbe.Normalize("‘“’”\r\n"));
        Assert.True(KeyboardProbe.IsJapanese("にほんご"));
        Assert.True(KeyboardProbe.IsJapanese("ａｂｃ"));
        Assert.False(KeyboardProbe.IsJapanese("abc ¥"));
        Assert.Equal(0, KeyboardProbe.Distance("abc", "abc"));
        Assert.Equal(1, KeyboardProbe.Distance("abc", "abd"));
        Assert.Equal(3, KeyboardProbe.Distance("", "abc"));
    }

    [Fact]
    public async Task PassesOnADeviceWithTheSameLayout()
    {
        var (result, device) = await KeyboardProbeRun.RunAsync(HidKeyboardLayout.Us, HidKeyboardLayout.Us);

        Assert.True(result.Passed, string.Join("; ", result.Checks.Select(c => $"{c.Name}: {c.Ok} {c.Detail}")));
        Assert.Equal(6, result.Checks.Count);
        Assert.NotNull(result.LatencyMs);
        Assert.Null(result.LikelyLayout);
        Assert.Equal(string.Empty, device.Text); // the box is left empty
        Assert.Contains("11 of 11", result.Checks[0].Detail, StringComparison.Ordinal); // the Shift keydowns are not keys
    }

    [Fact]
    public async Task ASpaceThatIOSAddsWhenPastingIsFine()
    {
        var (result, _) = await KeyboardProbeRun.RunAsync(HidKeyboardLayout.Us, HidKeyboardLayout.Us, smartPaste: true);

        Assert.True(result.Passed, string.Join("; ", result.Checks.Select(c => $"{c.Name}: {c.Ok} {c.Detail}")));
        Assert.Contains("iOS added a space", result.Checks.Single(c => c.Name == KeyboardProbe.PasteCheck).Detail, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ADeviceSetToTheOtherLayoutIsNamed()
    {
        var (result, _) = await KeyboardProbeRun.RunAsync(HidKeyboardLayout.Us, HidKeyboardLayout.Jis);

        Assert.False(result.Passed);
        Assert.False(result.Checks.Single(c => c.Name == KeyboardProbe.SymbolsCheck).Ok);
        Assert.True(result.Checks.Single(c => c.Name == KeyboardProbe.LettersCheck).Ok);
        Assert.Equal(HidKeyboardLayout.Jis, result.LikelyLayout);

        var (back, _) = await KeyboardProbeRun.RunAsync(HidKeyboardLayout.Jis, HidKeyboardLayout.Us);
        Assert.Equal(HidKeyboardLayout.Us, back.LikelyLayout);
    }

    // Sent with the US keys, one at a time; what the devices typed (2026-12-27).
    private const string SentToLanguages = "yzaqwmYZ-_@!\"#$%&'()*+./:;<=>?[\\]^`{|}~";

    [Theory]
    [InlineData(HidKeyboardLayout.German, "zyaqwmZYß?\"!Ä§$%/ä)=(`.-Öö;´:_ü#+&<Ü'*>")]
    [InlineData(HidKeyboardLayout.SpanishSpain, "yzaqwmYZ'?\"!¨·$%/´)=(¿.-Ññ;¡:_`ç+&<^Ç*>")]
    [InlineData(HidKeyboardLayout.SpanishMexico, "yzaqwmYZ'?\"![#$%/{)=(¡.-Ññ;¿:_´}+&|¨]*°")]
    public void ADeviceIsRecognizedByWhatItTyped(HidKeyboardLayout device, string got)
    {
        Assert.Equal(got, KeyboardProbe.Predict(SentToLanguages, HidKeyboardLayout.Us, device));
        Assert.Equal(device, KeyboardProbe.Recognize(SentToLanguages, got, HidKeyboardLayout.Us, KeyboardProbeRun.All));
        Assert.Null(KeyboardProbe.Recognize(SentToLanguages, SentToLanguages, HidKeyboardLayout.Us, KeyboardProbeRun.All));

        // A layout that cannot be chosen is not named (another one may then be the closest).
        Assert.NotEqual(device, KeyboardProbe.Recognize(SentToLanguages, got, HidKeyboardLayout.Us, KeyboardProbeRun.All.Where(l => l != device)));
    }

    [Fact]
    public void TwoLayoutsEquallyCloseAreNoAnswer()
    {
        Assert.Null(KeyboardProbe.Recognize("?", "_", HidKeyboardLayout.Us, [HidKeyboardLayout.German, HidKeyboardLayout.SpanishSpain]));
        Assert.Equal(HidKeyboardLayout.German, KeyboardProbe.Recognize("?", "_", HidKeyboardLayout.Us, [HidKeyboardLayout.German, HidKeyboardLayout.Jis]));
        Assert.Null(KeyboardProbe.Recognize("abc", "xxx", HidKeyboardLayout.Us, KeyboardProbeRun.All)); // no layout explains it
    }

    [Fact]
    public async Task JapaneseInputIsReported()
    {
        var (result, _) = await KeyboardProbeRun.RunAsync(HidKeyboardLayout.Us, HidKeyboardLayout.Us, japanese: true);

        Assert.False(result.Passed);
        Assert.True(result.JapaneseInput);
        Assert.Null(result.LikelyLayout);
    }

    [Fact]
    public async Task SpaceAndArrowsTakenByTheDeviceAreReported()
    {
        // Full Keyboard Access on an iPad: no keydown for Space or the arrows, everything else as usual (2026-11-06).
        var (result, _) = await KeyboardProbeRun.RunAsync(HidKeyboardLayout.Us, HidKeyboardLayout.Us, navigationTaken: true);

        Assert.False(result.Passed);
        Assert.True(result.NavigationKeysTaken);
        Assert.False(result.JapaneseInput);
        Assert.Contains("9 of 11", result.Checks[0].Detail, StringComparison.Ordinal);
        Assert.True(result.Checks.Single(c => c.Name == KeyboardProbe.SymbolsCheck).Ok);

        var (fine, _) = await KeyboardProbeRun.RunAsync(HidKeyboardLayout.Us, HidKeyboardLayout.Us);
        Assert.False(fine.NavigationKeysTaken);
        var (japanese, _) = await KeyboardProbeRun.RunAsync(HidKeyboardLayout.Us, HidKeyboardLayout.Us, japanese: true);
        Assert.False(japanese.NavigationKeysTaken);
    }

    [Fact]
    public async Task NothingArrivingStopsEarly()
    {
        var server = new ProbeServer(0, IPAddress.Loopback);
        server.Add("""{"type":"hello","pg":"keys","state":"visible","f":true,"v":""}""");
        var sink = new SilentSink();
        var result = await new KeyboardProbe(sink, server, TextWriter.Null) { Quiet = TimeSpan.FromMilliseconds(30), StepTimeout = TimeSpan.FromMilliseconds(200) }
            .RunAsync(HidKeyboardLayout.Us);

        Assert.True(result.NothingArrived);
        Assert.Single(result.Checks);
    }

    [Fact]
    public async Task ThePageLeavingTheFrontStopsTheProbe()
    {
        // The page went to the background (another app came to the front): the editing keys must not follow.
        var server = new ProbeServer(0, IPAddress.Loopback);
        server.Add("""{"type":"hello","pg":"keys","state":"hidden","f":true,"v":""}""");
        var device = new FakeDevice(server, HidKeyboardLayout.Us, false, false, false);
        var output = new StringWriter();

        await Assert.ThrowsAsync<ProbePageLeftException>(() =>
            new KeyboardProbe(device, server, output) { Quiet = TimeSpan.FromMilliseconds(60), StepTimeout = TimeSpan.FromSeconds(2) }
                .RunAsync(HidKeyboardLayout.Us));

        Assert.Contains("no longer in front", output.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task NothingIsTypedWhenThePageIsNotInFrontAtTheStart()
    {
        // The phone switched apps during the countdown: not even the letters may go out (review, 2026-11-07).
        var server = new ProbeServer(0, IPAddress.Loopback);
        server.Add("""{"type":"hello","pg":"keys","state":"hidden","f":true,"v":""}""");
        var sink = new CountingSink();
        var output = new StringWriter();

        await Assert.ThrowsAsync<ProbePageLeftException>(() =>
            new KeyboardProbe(sink, server, output) { Quiet = TimeSpan.FromMilliseconds(60), StepTimeout = TimeSpan.FromSeconds(2) }
                .RunAsync(HidKeyboardLayout.Us));

        Assert.Equal(0, sink.Reports);
        Assert.Contains("no longer in front", output.ToString(), StringComparison.Ordinal);
    }

    private sealed class CountingSink : IKeyboardSink
    {
        public int Reports { get; private set; }

        public bool HasKeyboard => true;

        public ValueTask SendKeyboardAsync(byte modifiers, ReadOnlyMemory<byte> keys, CancellationToken cancellationToken)
        {
            Reports++;
            return ValueTask.CompletedTask;
        }
    }

    private sealed class SilentSink : IKeyboardSink
    {
        public bool HasKeyboard => true;

        public ValueTask SendKeyboardAsync(byte modifiers, ReadOnlyMemory<byte> keys, CancellationToken cancellationToken) => ValueTask.CompletedTask;
    }
}
