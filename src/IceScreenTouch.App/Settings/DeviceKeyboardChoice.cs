// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using IceScreenTouch.App.Resources;
using IceScreenTouch.Core;

namespace IceScreenTouch.App.Settings;

/// <summary>
/// A choice of "Keyboard layout on the device": the layout the iPhone or iPad reads the PC's keys with, which is that of
/// the keyboard language selected on it. Never chosen automatically (not from the PC's layout or language either): a
/// German PC may well control a device with an English keyboard.
/// </summary>
/// <param name="Id">Stored in settings.json.</param>
/// <param name="LabelName">Name of the text in <see cref="Strings"/>.</param>
/// <param name="Layout">The layout as the core type.</param>
public sealed record DeviceKeyboardChoice(string Id, string LabelName, HidKeyboardLayout Layout)
{
    /// <summary>US, the default: the keys as they were sent before there was a choice.</summary>
    public static DeviceKeyboardChoice Default { get; } = new("us", nameof(Strings.DeviceKeyboardUs), HidKeyboardLayout.Us);

    /// <summary>
    /// Every choice, in the order of the settings form. The only list: the form, the saved value and the hint of the
    /// typing test follow it, so a layout is offered or withdrawn by adding or removing its line here.
    /// </summary>
    public static IReadOnlyList<DeviceKeyboardChoice> All { get; } =
    [
        Default,
        new("de", nameof(Strings.DeviceKeyboardGerman), HidKeyboardLayout.German),
        new("es", nameof(Strings.DeviceKeyboardSpanishSpain), HidKeyboardLayout.SpanishSpain),
        new("es-mx", nameof(Strings.DeviceKeyboardSpanishMexico), HidKeyboardLayout.SpanishMexico),
    ];

    /// <summary>The name shown to the user.</summary>
    public string Name => Strings.ResourceManager.GetString(LabelName, Strings.Culture) ?? Id;

    /// <summary>The choice with <paramref name="id"/>, or null.</summary>
    public static DeviceKeyboardChoice? Find(string? id) =>
        All.FirstOrDefault(c => string.Equals(c.Id, id?.Trim(), StringComparison.OrdinalIgnoreCase));

    /// <summary>The choice for <paramref name="layout"/>, or null when it cannot be chosen (JIS).</summary>
    public static DeviceKeyboardChoice? For(HidKeyboardLayout layout) => All.FirstOrDefault(c => c.Layout == layout);

    /// <summary>The combo box shows this.</summary>
    public override string ToString() => Name;
}
