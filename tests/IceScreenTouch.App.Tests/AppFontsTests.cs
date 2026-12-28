// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using Avalonia.Media;
using Avalonia.Media.TextFormatting;

namespace IceScreenTouch.App.Tests;

[Collection(LayoutTestGroup.Name)]
public sealed class AppFontsTests(HeadlessWindows headless)
{
    [Fact]
    public async Task KoreanHeadingsAreBold()
    {
        await headless.Session.Dispatch(() =>
        {
            // The normal weight first: it must not be taken for the heading after it.
            Assert.Equal((AppFonts.Hangul, FontWeight.Normal), FontOf("설정", FontWeight.Normal));
            Assert.Equal((AppFonts.Hangul, FontWeight.Bold), FontOf("설정", FontWeight.SemiBold));
        }, CancellationToken.None);
    }

    [Fact]
    public void OnlyHangulGetsTheKoreanFontByName()
    {
        var range = Assert.Single(AppFonts.Options.FontFallbacks!).UnicodeRange;
        Assert.All("가힣ㄱㅣ", c => Assert.True(range.IsInRange(c)));
        Assert.All("Aß設あア、（", c => Assert.False(range.IsInRange(c)));
    }

    private static (string Family, FontWeight Weight) FontOf(string text, FontWeight weight)
    {
        using var layout = new TextLayout(text, new Typeface(FontFamily.Default, FontStyle.Normal, weight), 14, Brushes.Black);
        var font = Assert.Single(layout.TextLines.SelectMany(l => l.TextRuns).OfType<ShapedTextRun>()).GlyphRun.GlyphTypeface;
        return (font.FamilyName, font.Weight);
    }
}
