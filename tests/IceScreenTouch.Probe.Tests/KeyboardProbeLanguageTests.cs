// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using IceScreenTouch.Core;

namespace IceScreenTouch.Probe.Tests;

public sealed class KeyboardProbeLanguageTests
{
    [Theory]
    [InlineData(HidKeyboardLayout.German)]
    [InlineData(HidKeyboardLayout.SpanishSpain)]
    [InlineData(HidKeyboardLayout.SpanishMexico)]
    public async Task PassesOnALanguageLayout(HidKeyboardLayout layout)
    {
        // With the device's dead keys: ^ and the like take a Space after them. < and > are left out for Spanish (Mexico).
        var (result, device, _, _) = await KeyboardProbeRun.RunAsync(layout, layout);

        Assert.True(result.Passed, string.Join("; ", result.Checks.Select(c => $"{c.Name}: {c.Ok} {c.Detail}")));
        Assert.Null(result.LikelyLayout);
        Assert.Equal(string.Empty, device.Text);
        Assert.Equal(
            layout != HidKeyboardLayout.SpanishMexico,
            result.Checks.Single(c => c.Name == KeyboardProbe.SymbolsCheck).Detail.Contains('<', StringComparison.Ordinal));
    }
}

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
        var (result, _, _, _) = await KeyboardProbeRun.RunAsync(assumed, actual);

        Assert.False(result.Passed);
        Assert.Equal(actual, result.LikelyLayout);
        Assert.False(result.NavigationKeysTaken);
        Assert.False(result.JapaneseInput);
    }
}
