// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using Avalonia.Media;

namespace IceScreenTouch.App;

/// <summary>Fonts for characters that the font of the window does not have.</summary>
public static class AppFonts
{
    /// <summary>The Korean font of Windows. A system without it uses the font that the system finds, as before.</summary>
    public const string Hangul = "Malgun Gothic";

    /// <summary>
    /// Hangul gets its font by name. Without this, a Windows whose own font has no Hangul showed the headings of the Korean texts
    /// in the normal weight: Avalonia 12.1 looks for SemiBold, the font has only Regular and Bold, and the Regular that is
    /// already loaded is taken. Only Hangul: the Korean font also has kana and Chinese characters, which keep their fonts.
    /// </summary>
    public static FontManagerOptions Options => new()
    {
        FontFallbacks =
        [
            new FontFallback
            {
                FontFamily = new FontFamily(Hangul),
                UnicodeRange = UnicodeRange.Parse("U+1100-11FF, U+3130-318F, U+AC00-D7A3"),
            },
        ],
    };
}
