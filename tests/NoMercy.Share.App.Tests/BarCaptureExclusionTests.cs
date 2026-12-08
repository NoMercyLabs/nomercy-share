using Avalonia.Threading;
using NoMercy.Share.Core;
using NoMercy.Share.Core.Bar;
using NoMercy.Share.Core.Capture;
using NoMercy.Share.Core.Settings;
using NoMercy.Share.Core.Sharing;
using NoMercy.Share.Core.Tests;

namespace NoMercy.Share.App.Tests;

/// <summary>What the windows ask of the system while the tool is shown in a recording.</summary>
public sealed class BarCaptureExclusionTests
{
    [Fact]
    public void TheSwitchLetsTheBarIntoCapturesAndOutAgainWhileTheBorderNeverIs() => HeadlessApp.Run(() =>
    {
        string root = Path.Combine(Path.GetTempPath(), $"share-exclusion-{Guid.NewGuid():N}");
        Directory.CreateDirectory(root);
        try
        {
            FakeScreenRecorder recorder = new();
            SettingsFile file = new(Path.Combine(root, "settings.json"));
            LiveSettings live = new(new ShareSettings());
            BarViewModel bar = new(
                new CaptureFlow(new FakeScreenCapture(), new FakeCaptureHost(), new CaptureSettings { HideDelayMilliseconds = 0 }),
                new ShareFlow(new FakeUploader(), new FakeClipboard(), new ExpirySettings(), new ClipboardSettings()),
                recorder: recorder,
                live: live);
            Exclusion barCalls = new();
            Exclusion borderCalls = new();
            BarWindow window = new(bar, new BarPositionStore(file), new BarSettings(), barCalls);
            _ = new RecordingBorderPresenter(recorder, () => [(new ScreenRect(0, 0, 1920, 1080), 1.0)], borderCalls, new PassThrough());
            window.Summon();
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(["exclude"], barCalls.Calls.Distinct());

            live.Replace(new ShareSettings { Bar = new BarSettings { ShowInCaptures = true } });
            Dispatcher.UIThread.RunJobs();
            Assert.Equal("include", barCalls.Calls[^1]);

            Pump(bar.RunAsync(BarAction.Record));
            Pump(bar.StartRecordingAsync());
            Pump(bar.RunAsync(BarAction.Record));
            Assert.Equal("include", barCalls.Calls[^1]);

            live.Replace(new ShareSettings());
            Dispatcher.UIThread.RunJobs();
            Assert.Equal("exclude", barCalls.Calls[^1]);
            Assert.NotEmpty(borderCalls.Calls);
            Assert.DoesNotContain("include", borderCalls.Calls);
            window.Quit();
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    });

    /// <summary>Windows draws a black box in captures when a window that was hidden while excluded is shown and excluded again.</summary>
    [Fact]
    public void AHiddenBarDropsItsExclusionAndGetsItBackWhenItShows() => HeadlessApp.Run(() =>
    {
        string root = Path.Combine(Path.GetTempPath(), $"share-exclusion-{Guid.NewGuid():N}");
        Directory.CreateDirectory(root);
        try
        {
            LiveSettings live = new(new ShareSettings());
            BarViewModel bar = new(
                new CaptureFlow(new FakeScreenCapture(), new FakeCaptureHost(), new CaptureSettings { HideDelayMilliseconds = 0 }),
                new ShareFlow(new FakeUploader(), new FakeClipboard(), new ExpirySettings(), new ClipboardSettings()),
                live: live);
            Exclusion calls = new();
            BarWindow window = new(bar, new BarPositionStore(new SettingsFile(Path.Combine(root, "settings.json"))), new BarSettings(), calls);
            calls.IsShown = () => window.IsVisible;
            foreach (Action hide in (Action[])[window.Dismiss, () => window.HideForCapture()])
            {
                window.Summon();
                Dispatcher.UIThread.RunJobs();
                Assert.Equal("exclude", calls.Calls[^1]);

                hide();
                live.Replace(new ShareSettings { Bar = new BarSettings { ShowInCaptures = true } });
                live.Replace(new ShareSettings());
                Dispatcher.UIThread.RunJobs();
                Assert.Equal("include", calls.Calls[^1]);
            }

            Assert.False(calls.IncludedWhileShown, "the bar was let into captures while it was still on screen");
            window.Quit();
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    });

    private static void Pump(Task task)
    {
        Dispatcher.UIThread.RunJobs();
        Assert.True(task.IsCompletedSuccessfully, "the UI work did not finish");
    }

    private sealed class Exclusion : ICaptureExclusion
    {
        public List<string> Calls { get; } = [];

        public bool Exclude(nint window) => Add("exclude");

        public Func<bool> IsShown { get; set; } = () => false;

        public bool IncludedWhileShown { get; private set; }

        public bool Include(nint window)
        {
            IncludedWhileShown |= IsShown();
            return Add("include");
        }

        private bool Add(string call)
        {
            Calls.Add(call);
            return true;
        }
    }

    private sealed class PassThrough : IInputPassThrough
    {
        public bool Apply(nint window) => true;
    }
}
