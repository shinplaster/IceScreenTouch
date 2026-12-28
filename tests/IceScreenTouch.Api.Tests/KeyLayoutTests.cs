// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using IceScreenTouch.Api;
using IceScreenTouch.Core;

namespace IceScreenTouch.Api.Tests;

/// <summary>Keys for a device whose keyboard is not US (the setting "Keyboard layout on the device").</summary>
public class KeyLayoutTests : ApiTestBase
{
    [Theory]
    [InlineData("z", 0x1C)]
    [InlineData("y", 0x1D)]
    [InlineData("ä", 0x34)]
    [InlineData("ß", 0x2D)]
    [InlineData("#", 0x31)]
    [InlineData("<", 0x35)]
    [InlineData("Enter", HidKeyboard.Enter)]
    public void GermanKeyNamesAreTheKeysOfTheGermanLayout(string name, byte usage)
    {
        Assert.True(ApiKeys.TryParse(name, null, HidKeyboardLayout.German, out var key, out _));
        Assert.Equal(new HidKey(usage), key);
    }

    [Theory]
    [InlineData(HidKeyboardLayout.German, "[")] // Option on its own
    [InlineData(HidKeyboardLayout.German, "=")] // Shift on its own
    [InlineData(HidKeyboardLayout.German, "^")] // dead keys
    [InlineData(HidKeyboardLayout.German, "´")]
    [InlineData(HidKeyboardLayout.SpanishSpain, "`")]
    [InlineData(HidKeyboardLayout.SpanishSpain, "á")]
    [InlineData(HidKeyboardLayout.Us, "ä")]
    public void ACharacterWithoutAKeyOfItsOwnIsRefused(HidKeyboardLayout layout, string name)
    {
        Assert.False(ApiKeys.TryParse(name, null, layout, out _, out var error));
        Assert.NotEmpty(error);
    }

    [Fact]
    public void TheStatusNamesTheLayoutInItsJson()
    {
        var json = System.Text.Json.JsonSerializer.Serialize(Host.GetStatus() with { KeyboardLayout = "es-mx" }, ApiJson.Default.ApiStatus);

        Assert.Contains("\"keyboardLayout\":\"es-mx\"", json, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AShortcutIsPressedWhereTheLayoutHasItsLetter()
    {
        Host.KeyboardLayout = HidKeyboardLayout.German;

        await Time.Drive(Controller.PressKeyAsync(new KeyPressRequest { Key = "z", Modifiers = ["cmd"] }));

        var down = Keys.Reports.Single(r => r.Keys.Length > 0);
        Assert.Equal((HidModifiers.LeftGui, (byte)0x1C), (down.Modifiers, down.Keys[0]));
    }

    [Fact]
    public async Task TextIsTypedOnTheLayoutOfTheDevice()
    {
        Host.KeyboardLayout = HidKeyboardLayout.German;

        var result = await Time.Drive(Controller.TypeTextAsync(new TypeTextRequest { Text = "zä@ほ" }));

        Assert.Equal("ほ", result.Value!.Skipped);
        Assert.Equal(
            [(0, 0x1C), (0, 0x34), (HidModifiers.LeftAlt, 0x0F)],
            Keys.Reports.Where(r => r.Keys.Length > 0).Select(r => ((int)r.Modifiers, (int)r.Keys[0])));
        Assert.Empty(Keys.Sequences);
    }

    [Fact]
    public async Task ACharacterOfTwoPressesIsSentAsOneSequence()
    {
        Host.KeyboardLayout = HidKeyboardLayout.SpanishSpain;

        var result = await Time.Drive(Controller.TypeTextAsync(new TypeTextRequest { Text = "á" }));

        Assert.Equal(string.Empty, result.Value!.Skipped);
        var sequence = Assert.Single(Keys.Sequences);
        Assert.Equal([0x34, 0x04], sequence.Where(r => r.Keys.Count > 0).Select(r => (int)r.Keys[0]));
        Assert.Equal(4 * (15 + 50), ApiController.TwoPressesMs);
    }

    [Theory]
    [InlineData(230, true)] // 230 x (260 + 0) ms = 59.8 s
    [InlineData(231, false)]
    public async Task ACharacterOfTwoPressesCountsLongerForTheLimit(int count, bool allowed)
    {
        Host.KeyboardLayout = HidKeyboardLayout.SpanishSpain;

        var result = await Time.Drive(Controller.TypeTextAsync(new TypeTextRequest { Text = new string('á', count), IntervalMs = 0 }));

        Assert.Equal(allowed, result.IsSuccess);
        Assert.Equal(allowed ? count : 0, Keys.Sequences.Count);
        if (!allowed)
        {
            AssertError(result, ApiErrorCodes.InvalidRequest);
        }
    }
}

/// <summary>The key messages of a stream on another layout.</summary>
public class StreamKeyLayoutTests : StreamTestBase
{
    [Fact]
    public async Task AStreamKeepsTheLayoutItWasOpenedWithSoThatTheKeyThatWentDownComesUp()
    {
        Host.KeyboardLayout = HidKeyboardLayout.German;
        var client = await OpenAsync();

        await KeyAsync(client, 1, "z", down: true);
        await client.WaitForAckAsync(1);
        Host.KeyboardLayout = HidKeyboardLayout.Us;
        await KeyAsync(client, 2, "z", down: false);
        await client.WaitForAckAsync(2);

        Assert.Equal([[(byte)0x1C], []], Keys.Reports.Select(r => r.Keys));
    }
}
