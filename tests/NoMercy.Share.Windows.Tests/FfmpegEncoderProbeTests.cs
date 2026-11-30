using System.Diagnostics;
using NoMercy.Share.Core.Capture;
using NoMercy.Share.Core.Settings;
using NoMercy.Share.Platform.Windows;

namespace NoMercy.Share.Windows.Tests;

public sealed class FfmpegEncoderProbeTests
{
    private static bool HasNvidiaGpu()
    {
        try
        {
            using Process? smi = Process.Start(new ProcessStartInfo("nvidia-smi", "-L") { RedirectStandardOutput = true, UseShellExecute = false });
            return smi is not null && smi.StandardOutput.ReadToEnd().Contains("GPU", StringComparison.Ordinal);
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return false;
        }
    }

    [Fact]
    public async Task An_nvidia_gpu_is_offered_for_h264_where_one_is_present()
    {
        if (!OperatingSystem.IsWindows() || !HasNvidiaGpu()
            || FfmpegLocator.Find(string.Empty, Environment.GetEnvironmentVariable("PATH"), FfmpegLocator.NoMercyBuilds()) is null)
        {
            return; // no NVIDIA GPU or no ffmpeg on this machine
        }

        FfmpegEncoderProbe probe = new(() => new RecordingSettings());

        IReadOnlyList<string> working = await probe.WorkingFamiliesAsync("h264");

        Assert.Contains("nvidia", working);
    }

    [Fact]
    public async Task A_failed_check_is_tried_again_the_next_time()
    {
        string? ffmpeg = FfmpegLocator.Find(string.Empty, Environment.GetEnvironmentVariable("PATH"), FfmpegLocator.NoMercyBuilds());
        if (!OperatingSystem.IsWindows() || !HasNvidiaGpu() || ffmpeg is null)
        {
            return; // no NVIDIA GPU or no ffmpeg on this machine
        }

        RecordingSettings settings = new() { FfmpegPath = Path.Combine(Path.GetTempPath(), "no-ffmpeg-here.exe") };
        FfmpegEncoderProbe probe = new(() => settings);
        Assert.Equal(["cpu"], await probe.WorkingFamiliesAsync("h264")); // the GPU was not reachable this time

        settings = settings with { FfmpegPath = ffmpeg };

        Assert.Contains("nvidia", await probe.WorkingFamiliesAsync("h264"));
    }
}
