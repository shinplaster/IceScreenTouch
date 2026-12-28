// Copyright (c) 2026 Shin-plaster
// SPDX-License-Identifier: MIT

using System.Globalization;
using System.Reflection;
using System.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using IceScreenTouch.App.Logging;
using IceScreenTouch.App.Resources;
using IceScreenTouch.App.Services;
using IceScreenTouch.App.Settings;
using IceScreenTouch.App.ViewModels;
using IceScreenTouch.Core;

namespace IceScreenTouch.App.Tests;

/// <summary>The layout tests swap the app's texts for the whole process, so nothing may run beside them.</summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class LayoutTestGroup : ICollectionFixture<HeadlessWindows>
{
    public const string Name = "layout";
}

/// <summary>One Avalonia without a screen (real text layout with Skia) for all layout tests: starting it takes seconds.</summary>
public sealed class HeadlessWindows : IDisposable
{
    public HeadlessUnitTestSession Session { get; } = HeadlessUnitTestSession.StartNew(typeof(HeadlessWindows));

    /// <summary>Found by name by <see cref="HeadlessUnitTestSession"/>.</summary>
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>().With(AppFonts.Options).UseSkia().UseHarfBuzz().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });

    public void Dispose() => Session.Dispose();
}

/// <summary>
/// Draws every tab of the real window in several states, at the default and the smallest size, and looks for text that is cut
/// off: past the right edge, wider than its place, shortened with "…" but no tooltip, or below the window with no way to scroll.
/// Not covered: open combo box lists, the tray menu, Windows dialogs.
/// </summary>
[Collection(LayoutTestGroup.Name)]
public sealed class LayoutOverflowTests(HeadlessWindows headless)
{
    /// <summary>
    /// What the window shows. Together they show every text row that comes and goes, but for the AI translation note
    /// (<see cref="ShownWindow.ShowTheAiTranslationNote"/>).
    /// </summary>
    private enum Scene
    {
        /// <summary>A new PC in the trial: UxPlay is started by the app, no iPhone yet, no firewall rule.</summary>
        Setup,

        /// <summary>In use, landscape, two devices, the automation API on; a touch test waits for its page, then ends.</summary>
        InUse,

        /// <summary>The trial has ended and the purchase could not be opened; no receiver was found.</summary>
        Expired,

        /// <summary>Things that go wrong: Bluetooth cannot be used, no receiver was found, the license could not be read.</summary>
        Trouble,
    }

    private static readonly (int Width, int Height)[] Sizes = [(480, 680), (400, 440)];

    /// <summary>Every language of the app, and English made longer (percent) for the languages to come.</summary>
    public static TheoryData<string, int> Languages
    {
        get
        {
            var data = new TheoryData<string, int>();
            foreach (var code in AppLanguage.Supported)
            {
                data.Add(code, 0);
            }

            data.Add("en", 30);
            return data;
        }
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public async Task NoTextIsCutOff(string culture, int longer)
    {
        var found = await headless.Session.Dispatch(() => MeasureAsync(culture, longer), CancellationToken.None);
        Assert.True(found.Count == 0, string.Join(Environment.NewLine, found));
    }

    private static async Task<List<string>> MeasureAsync(string culture, int longer)
    {
        using var ui = new AppCulture(culture); // the dates
        using var texts = new TestTexts(CultureInfo.CurrentUICulture, longer);
        var found = new List<string>();
        foreach (var scene in Enum.GetValues<Scene>())
        {
            foreach (var (width, height) in Sizes)
            {
                await using var app = await ShownWindow.OpenAsync(scene, width, height);
                foreach (var tab in new[] { MainViewModel.StatusTab, MainViewModel.SettingsTab, MainViewModel.ProbeTab, MainViewModel.LogTab, MainViewModel.AboutTab })
                {
                    app.ShowTab(tab);
                    if (tab == MainViewModel.SettingsTab && longer > 0)
                    {
                        app.ShowTheAiTranslationNote();
                    }

                    var where = $"{scene} {width}x{height} tab {tab}";
                    if (tab == MainViewModel.ProbeTab && scene == Scene.InUse)
                    {
                        await app.WaitForThePageAsync();
                        Check(found, app.Window, where + " (waiting)");
                        await app.EndTheProbeAsync();
                    }

                    Check(found, app.Window, where);
                }
            }
        }

        return found;
    }

    private static void Check(List<string> found, Window window, string where)
    {
        var texts = window.GetVisualDescendants().OfType<TextBlock>().Where(t => t.IsEffectivelyVisible).ToList();
        Assert.NotEmpty(texts);
        foreach (var t in texts)
        {
            var text = t.Text ?? string.Concat((t.Inlines ?? []).OfType<Run>().Select(r => r.Text));
            if (!string.IsNullOrWhiteSpace(text) && Problem(t, window) is { } problem)
            {
                found.Add($"{where}: {problem} | {text}");
            }
        }
    }

    // What is wrong with a text on screen, or null.
    private static string? Problem(TextBlock t, Window window)
    {
        const double Tolerance = 1;
        if (t.TextLayout.TextLines.Any(l => l.HasCollapsed))
        {
            return ToolTip.GetTip(t) is null ? "shortened without a tooltip" : null;
        }

        // The space at the end of a wrapped line does not count (Width leaves it out, WidthIncludingTrailingWhitespace does not).
        var textWidth = t.TextLayout.Width;
        var place = Place(t, window);
        var right = window.ClientSize.Width;
        var bottom = place.Bottom;
        foreach (var a in t.GetVisualAncestors().OfType<Control>())
        {
            var box = Place(a, window);
            if (a.ClipToBounds || a is ScrollViewer)
            {
                right = Math.Min(right, box.Right);
            }

            // What a scroll viewer holds can be brought into it: from there on it is the viewer that has to be on screen.
            if (a is ScrollViewer { VerticalScrollBarVisibility: not ScrollBarVisibility.Disabled })
            {
                bottom = box.Bottom;
            }
        }

        // The second one: a text that does not wrap and is wider than its own place is cut, or lies over its neighbour.
        var over = Math.Max(place.X + textWidth - right, t.TextWrapping == TextWrapping.NoWrap ? textWidth - t.Bounds.Width : 0);
        return over > Tolerance ? string.Create(CultureInfo.InvariantCulture, $"{over:0} px too wide")
            : bottom > window.ClientSize.Height + Tolerance ? string.Create(CultureInfo.InvariantCulture, $"{bottom - window.ClientSize.Height:0} px below the window, cannot be scrolled to")
            : null;
    }

    private static Rect Place(Visual v, Window window) =>
        v.TransformToVisual(window) is { } m ? new Rect(v.Bounds.Size).TransformToAABB(m) : throw new InvalidOperationException("not in the window");

    /// <summary>The real window over fake services.</summary>
    private sealed class ShownWindow : IAsyncDisposable
    {
        private readonly TempFolder _dir = new();
        private readonly AppLog _log = new(null);
        private readonly FakeProbe _probe = new();
        private readonly LicenseService _license;
        private readonly ApiService _api;
        private readonly MainViewModel _vm;

        private ShownWindow(Scene scene, int width, int height)
        {
            var inUse = scene == Scene.InUse;
            var phone = new HidClient("a", "iPhone", 1);
            var mirror = new FakeMirror
            {
                Status = new MirrorStatus
                {
                    Running = scene != Scene.Expired,
                    Ble = inUse ? BleState.Connected : scene == Scene.Trouble ? BleState.Unsupported : BleState.Advertising,
                    BleDetail = scene == Scene.Trouble ? Strings.BleNoAdapter : null,
                    Receiver = inUse ? ReceiverState.Showing : scene == Scene.Trouble ? ReceiverState.NotFound : ReceiverState.Waiting,
                    ReceiverName = inUse ? "AirServer" : "UxPlay",
                    Device = inUse ? "iPhone (iPhone16,1)" : null,
                    DeviceWithoutWindow = scene is Scene.Setup or Scene.Expired,
                    Devices = inUse ? [phone, new HidClient("b", "iPad", 2)] : [],
                    Target = inUse ? new TargetChoice(phone, TargetReason.Mirrored) : TargetChoice.None,
                    Bridge = inUse
                        ? BridgeStatus.Initial with { Window = 1, Picture = new RectD(0, 0, 1040, 480) }
                        : BridgeStatus.Initial with { PortraitRotation = Rotation.R180 },
                },
            };
            var finder = new FakeFinder();
            if (FindsReceivers(scene))
            {
                finder.Candidates.Add(new("AirServer", ReceiverCandidateKind.Attach, "AirServer", @"C:\a.exe", inUse));
                finder.Candidates.Add(new(Strings.ReceiverUxPlayLocal, ReceiverCandidateKind.StartUxPlay, "uxplay", @"C:\u.exe", false));
            }

            _probe.Firewall = inUse ? FirewallState.TooBroad : FirewallState.Missing;
            var source = new FakeLicenseSource
            {
                Next = scene switch
                {
                    Scene.Expired => LicenseState.Expired,
                    Scene.Trouble => LicenseState.Unknown,
                    _ => LicenseState.Trial(TimeProvider.System.GetUtcNow().AddDays(6.5)),
                },
                Outcome = PurchaseOutcome.Failed,
            };
            _license = new LicenseService(source, TimeProvider.System, _log);
            var settings = new AppSettings { Receiver = inUse ? ReceiverMode.AttachToProcess : ReceiverMode.StartUxPlay, AttachProcessName = "AirServer" }.Normalize();
            _api = new ApiService(mirror, _license, _dir.Path, () => _vm?.Settings ?? settings, anyPort: true);

            // Like the app, work from other threads goes to the UI thread: the window is bound to what it changes.
            _vm = new MainViewModel(mirror, new SettingsStore(_dir.File("settings.json")), _log, settings, a => Dispatcher.UIThread.Post(a), _probe, finder, _license, _api, "MY-PC");
            _vm.LogLines.Add("[app ] a line of the log");
            Window = new MainWindow { DataContext = _vm, Width = width, Height = height };
        }

        public MainWindow Window { get; }

        private static bool FindsReceivers(Scene scene) => scene is Scene.Setup or Scene.InUse;

        public static async Task<ShownWindow> OpenAsync(Scene scene, int width, int height)
        {
            var app = new ShownWindow(scene, width, height);
            try
            {
                await app.PrepareAsync(scene);
                return app;
            }
            catch
            {
                await app.DisposeAsync();
                throw;
            }
        }

        private async Task PrepareAsync(Scene scene)
        {
            await _license.RefreshAsync();
            _vm.BuyCommand.Execute(null);
            await _vm.BuyCommand.Last;
            await _api.ConfigureAsync(enabled: true, port: 0);
            _vm.Refresh();
            _vm.RegenerateApiTokenCommand.Execute(null); // asks first
            _vm.ApiTokenCopied = true;
            _vm.About.Copied = true;

            // The receivers and the firewall are looked up on other threads.
            await TestWait.UntilAsync(() => _vm.Probe!.Firewall == _probe.Firewall && (FindsReceivers(scene) ? _vm.Setup.Receivers.Count > 0 : _vm.Setup.NoReceivers), "the receivers and the firewall");
            Assert.Equal(scene is Scene.Setup or Scene.InUse, _vm.IsTrial);
            if (_license.Current.Expiration is { } end)
            {
                // The culture here is the one MeasureAsync set; the line was written by work posted to the UI thread.
                Assert.Contains(LicenseLines.Until(end, TimeZoneInfo.Local, CultureInfo.CurrentUICulture), _vm.TrialText, StringComparison.Ordinal);
            }

            Assert.Equal(scene == Scene.Expired, _vm.IsExpired);
            Assert.Equal(scene == Scene.Trouble, _vm.ApiLicenseUnknown);
            Assert.True(_vm.HasPurchaseMessage);
            Assert.True(_vm.HasApiStatus);
            Assert.Equal(_vm.IsTrial, _vm.ApiConfirmingRegenerate); // without a license for the API there is no token
            Window.Show();
            Pump();
        }

        public void ShowTab(int tab)
        {
            _vm.SelectedTab = tab;
            Pump();
            foreach (var x in Window.GetVisualDescendants().OfType<Expander>())
            {
                x.IsExpanded = true;
            }

            Pump();
        }

        // Never shown in English or Japanese; the longer English stands for the languages to come, which show it.
        public void ShowTheAiTranslationNote()
        {
            var note = Window.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Text == Strings.AiTranslationNote);
            note.GetVisualParent()!.IsVisible = true;
            Pump();
            Assert.True(note.IsEffectivelyVisible);
        }

        public async Task WaitForThePageAsync()
        {
            _vm.Probe!.StartTouchCommand.Execute(null);
            _probe.Progress!.Report(new ProbeUpdate { Phase = ProbePhase.Waiting, WaitingFor = ProbeWaitingFor.PageNotOpened, Line = "waiting for the page" });
            await TestWait.UntilAsync(() => _vm.Probe.ShowQr, "the QR code");
            Pump();
        }

        // Every check there is, whichever test it belongs to.
        public async Task EndTheProbeAsync()
        {
            var names = typeof(Strings).GetProperties(BindingFlags.Public | BindingFlags.Static)
                .Where(p => p.PropertyType == typeof(string) && p.Name.StartsWith("Check", StringComparison.Ordinal))
                .Select(p => (string)p.GetValue(null)!)
                .Append(Strings.ScrollOneNotch)
                .Append(Strings.ScrollFiveFast)
                .Append(Strings.LatencyPicturePart);
            _probe.Result.SetResult(new ProbeReport(ProbePhase.Failed, Strings.TouchFailedNone, [.. names.Select(n => new ProbeCheckItem(n, false, "9 of 9 arrived, 12 px off at most"))]));
            await TestWait.UntilAsync(() => !_vm.Probe!.IsRunning, "the end of the probe");
            Assert.NotEmpty(_vm.Probe!.Checks);
            Pump();
        }

        public async ValueTask DisposeAsync()
        {
            Window.Close();
            await _api.StopAsync();
            _api.Dispose();
            _license.Dispose();
            _log.Dispose();
            _dir.Dispose();
        }

        // Bindings, layout and drawing settle over a few frames.
        private static void Pump()
        {
            for (var i = 0; i < 4; i++)
            {
                Dispatcher.UIThread.RunJobs();
                AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            }
        }
    }

    /// <summary>
    /// While it lives, every thread uses one language, set the way the app sets it. <see cref="UiCulture"/> is not enough here: work
    /// posted to the UI thread does not take the test's culture along, and the trial line then had a Japanese date in every language.
    /// </summary>
    private sealed class AppCulture : IDisposable
    {
        private readonly CultureInfo? _everyThread = CultureInfo.DefaultThreadCurrentUICulture;
        private readonly CultureInfo _here = CultureInfo.CurrentUICulture;

        public AppCulture(string code) => AppLanguage.Apply(code);

        public void Dispose()
        {
            CultureInfo.DefaultThreadCurrentUICulture = _everyThread;
            CultureInfo.CurrentUICulture = _here;
        }
    }

    /// <summary>
    /// While it lives, the app's texts are in one language and longer by a percentage (German is up to 30 % longer than English).
    /// </summary>
    private sealed class TestTexts : ResourceManager, IDisposable
    {
        // Short texts grow more than long ones: the German "Auf- und Zuziehen (zwei Finger)" is twice the English text.
        private static readonly HashSet<string> Short =
        [
            nameof(Strings.ControlDrag), nameof(Strings.ControlPinch), nameof(Strings.ControlRight), nameof(Strings.ControlWheel), nameof(Strings.ControlHome),
            nameof(Strings.ReceiverUxPlayLocal), nameof(Strings.OptionStartUxPlay), nameof(Strings.OptionAttach), nameof(Strings.ButtonFirewall),
            nameof(Strings.ButtonReportTranslation),
        ];

        private const string Filler = " verlängert";

        // The generated class keeps its resource manager in a private static field.
        private static readonly FieldInfo Field =
            typeof(Strings).GetFields(BindingFlags.NonPublic | BindingFlags.Static).Single(f => f.FieldType == typeof(ResourceManager));

        private readonly ResourceManager _original = Strings.ResourceManager;
        private readonly CultureInfo _culture;
        private readonly int _percent;

        public TestTexts(CultureInfo culture, int percent)
        {
            _culture = culture;
            _percent = percent;
            Field.SetValue(null, this);
        }

        public void Dispose() => Field.SetValue(null, _original);

        public override string? GetString(string name, CultureInfo? culture)
        {
            var text = _original.GetString(name, _culture);
            var extra = (text?.Length ?? 0) * (Short.Contains(name) ? _percent * 3 : _percent) / 100;

            // Words of ordinary length, so that a text that may wrap can wrap.
            return extra == 0 ? text : text + string.Concat(Enumerable.Repeat(Filler, (extra / Filler.Length) + 1))[..extra].TrimEnd();
        }
    }
}
