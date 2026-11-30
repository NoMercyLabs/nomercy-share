using Avalonia.Threading;
using NoMercy.Share.Core;
using NoMercy.Share.Core.Bar;
using NoMercy.Share.Core.Capture;
using NoMercy.Share.Core.Hotkeys;
using NoMercy.Share.Core.Settings;
using NoMercy.Share.Core.Sharing;
using NoMercy.Share.Core.Tests;
using NoMercy.Share.Platform.Windows;

namespace NoMercy.Share.App.Tests;

/// <summary>The settings window with the real encoder check: a GPU that passes the check is offered.</summary>
public sealed class SettingsRealEncoderTests
{
    [Fact]
    public void TheSettingsWindowOffersTheNvidiaEncoderWhereTheCheckPasses() => HeadlessApp.Run(() =>
    {
        if (!OperatingSystem.IsWindows()
            || FfmpegLocator.Find(string.Empty, Environment.GetEnvironmentVariable("PATH"), FfmpegLocator.NoMercyBuilds()) is null)
        {
            return; // no ffmpeg on this machine
        }

        RecordingSettings recording = new() { Codec = "h264", Encoder = "cpu" };
        FfmpegEncoderProbe probe = new(() => recording);
        if (!Task.Run(() => new FfmpegEncoderProbe(() => recording).WorkingFamiliesAsync("h264")).GetAwaiter().GetResult().Contains("nvidia"))
        {
            return; // no NVIDIA encoder on this machine
        }

        string folder = Path.Combine(Path.GetTempPath(), $"share-real-encoder-{Guid.NewGuid():N}");
        try
        {
            SettingsFile file = new(SettingsFile.DefaultPath(folder));
            FakeCredentialStore credentials = new();
            credentials.Stored[ShareDefaults.DiscordCredentialName] = new StoredCredential("webhook", "https://discord.com/api/webhooks/000/made-up-token");
            ShareSettings current = new() { Storage = new StorageSettings { Provider = "discord" }, Recording = recording };
            file.Save(current);
            LiveSettings live = new(current);
            BarViewModel bar = new(
                new CaptureFlow(new FakeScreenCapture(), new FakeCaptureHost(), new CaptureSettings { HideDelayMilliseconds = 0 }),
                new ShareFlow(new FakeUploader(), new FakeClipboard(), new ExpirySettings(), new ClipboardSettings()));
            SettingsViewModel model = new(file, live, credentials, new HotkeyBinder(new FakeGlobalHotkeys(), bar, live.Current.Hotkeys), ["discord"], probe);
            SettingsWindow window = new(model);
            window.Show();

            DateTime deadline = DateTime.UtcNow.AddSeconds(20);
            while (!model.EncodersChecked.IsCompleted && DateTime.UtcNow < deadline)
            {
                Dispatcher.UIThread.RunJobs();
                Thread.Sleep(20);
            }

            Dispatcher.UIThread.RunJobs();
            Assert.True(model.EncodersChecked.IsCompletedSuccessfully, model.EncodersChecked.Exception?.ToString() ?? "the check did not finish");
            Assert.Contains("nvidia", model.EncoderChoices.Select(choice => choice.Value));
            window.Close();
        }
        finally
        {
            if (Directory.Exists(folder))
            {
                Directory.Delete(folder, recursive: true);
            }
        }
    });
}
