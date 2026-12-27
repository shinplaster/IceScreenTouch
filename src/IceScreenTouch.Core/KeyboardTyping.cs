// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

namespace IceScreenTouch.Core;

/// <summary>Pressing keys and typing text through an <see cref="IKeyboardSink"/> (the probe and the console tools).</summary>
public static class KeyboardTyping
{
    private static readonly TimeSpan ModifierGap = TimeSpan.FromMilliseconds(15);

    /// <summary>
    /// Presses and releases one key. The modifiers go down one report before the key and come up after it, like a
    /// person typing. Returns when the key-down report was sent (<paramref name="pressed"/> gets that moment).
    /// </summary>
    public static async ValueTask PressAsync(this IKeyboardSink sink, HidKey key, TimeSpan? hold = null, Action? pressed = null, TimeProvider? time = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sink);
        time ??= TimeProvider.System;
        try
        {
            if (key.Modifiers != 0)
            {
                await sink.SendKeyboardAsync(key.Modifiers, ReadOnlyMemory<byte>.Empty, cancellationToken).ConfigureAwait(false);
                await Task.Delay(ModifierGap, time, cancellationToken).ConfigureAwait(false);
            }

            pressed?.Invoke();
            await sink.SendKeyboardAsync(key.Modifiers, new[] { key.Usage }, cancellationToken).ConfigureAwait(false);
            await Task.Delay(hold ?? TimeSpan.FromMilliseconds(30), time, cancellationToken).ConfigureAwait(false);
            if (key.Modifiers != 0)
            {
                await sink.SendKeyboardAsync(key.Modifiers, ReadOnlyMemory<byte>.Empty, cancellationToken).ConfigureAwait(false);
                await Task.Delay(ModifierGap, time, cancellationToken).ConfigureAwait(false);
            }
        }
        finally
        {
            // Release everything even when cancelled: a key left down repeats on the device.
            await ReleaseSend.RunAsync(ct => sink.SendKeyboardAsync(0, ReadOnlyMemory<byte>.Empty, ct), cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Types keys that belong together (a dead key of the device and the key after it) as one unit: down and up in turn,
    /// none left out for a busy device. The modifiers go in the same report as their key. Returns false when the device
    /// did not take all of them. The keys are released at the end, also when cancelled.
    /// </summary>
    public static ValueTask<bool> SendPressesAsync(this IKeyboardSink sink, IReadOnlyList<HidKey> presses, CancellationToken cancellationToken = default) =>
        sink.SendReleasedAfterwardsAsync(Reports(presses), cancellationToken);

    /// <summary>The reports of keys typed one after the other: each down, then everything released.</summary>
    internal static List<KeyboardReport> Reports(IReadOnlyList<HidKey> presses)
    {
        ArgumentNullException.ThrowIfNull(presses);
        var reports = new List<KeyboardReport>(presses.Count * 2);
        foreach (var key in presses)
        {
            reports.Add(new KeyboardReport(key.Modifiers, [key.Usage]));
            reports.Add(KeyboardReport.Released);
        }

        return reports;
    }

    /// <summary>Sends <paramref name="reports"/> as one unit and releases the keys when that is cut short by an exception.</summary>
    internal static async ValueTask<bool> SendReleasedAfterwardsAsync(this IKeyboardSink sink, IReadOnlyList<KeyboardReport> reports, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sink);
        var returned = false;
        try
        {
            var sent = await sink.SendKeyboardSequenceAsync(reports, cancellationToken).ConfigureAwait(false);
            returned = true;
            return sent;
        }
        finally
        {
            if (!returned)
            {
                await ReleaseSend.RunAsync(ct => sink.SendKeyboardAsync(0, ReadOnlyMemory<byte>.Empty, ct), cancellationToken).ConfigureAwait(false);
            }
        }
    }

    /// <summary>
    /// Types <paramref name="text"/> key by key for a device set to <paramref name="layout"/>. Returns the
    /// characters that were not typed: those with no key on that layout, and those that need two presses which the
    /// device was too slow to take. <paramref name="pressed"/> gets each character as its (first) key goes out.
    /// </summary>
    public static async ValueTask<string> TypeAsync(this IKeyboardSink sink, string text, HidKeyboardLayout layout, TimeSpan? interval = null, Action<char>? pressed = null, TimeProvider? time = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sink);
        time ??= TimeProvider.System;
        ArgumentNullException.ThrowIfNull(text);
        var skipped = new System.Text.StringBuilder();
        foreach (var c in text.ReplaceLineEndings("\n"))
        {
            if (!HidKeyboard.TryMapPresses(c, layout, out var key, out var second))
            {
                skipped.Append(c);
                continue;
            }

            if (second is { } next)
            {
                pressed?.Invoke(c);
                if (!await sink.SendPressesAsync([key, next], cancellationToken).ConfigureAwait(false))
                {
                    skipped.Append(c);
                }

                await Task.Delay(interval ?? TimeSpan.FromMilliseconds(20), time, cancellationToken).ConfigureAwait(false);
                continue;
            }

            await sink.PressAsync(key, pressed: pressed is null ? null : () => pressed(c), cancellationToken: cancellationToken, time: time).ConfigureAwait(false);
            await Task.Delay(interval ?? TimeSpan.FromMilliseconds(20), time, cancellationToken).ConfigureAwait(false);
        }

        return skipped.ToString();
    }
}
