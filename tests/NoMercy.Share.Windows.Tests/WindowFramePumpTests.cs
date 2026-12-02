using System.Diagnostics;
using System.Globalization;
using NoMercy.Share.Core.Capture;
using NoMercy.Share.Platform.Windows;

namespace NoMercy.Share.Windows.Tests;

/// <summary>A window recording keeps the one window it started on: a cover in front, a minimize or a close does not change what is recorded.</summary>
[Collection(RecordingCollection.Name)]
public sealed class WindowFramePumpTests : IDisposable
{
    private const int FrameRate = 30;

    private const int Tolerance = 24; // the recording is lossy

    private static readonly (byte Red, byte Green, byte Blue) Window = (30, 160, 60);

    private static readonly (byte Red, byte Green, byte Blue) Cover = (200, 40, 220);

    private readonly string _folder = Path.Combine(Path.GetTempPath(), $"share-window-pump-{Guid.NewGuid():N}");

    public WindowFramePumpTests() => Directory.CreateDirectory(_folder);

    public void Dispose()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    [RecordingFact]
    public async Task AWindowWithAnotherWindowFullyInFrontIsStillRecordedAsItself()
    {
        ScreenRect bounds = SpotOnScreen();
        using SolidWindow target = new(bounds, Window.Red, Window.Green, Window.Blue, inFront: false);
        using SolidWindow cover = new(bounds, Cover.Red, Cover.Green, Cover.Blue, inFront: true);
        await Task.Delay(400);
        string pumped = Path.Combine(_folder, "pumped.mkv");
        string rectangle = Path.Combine(_folder, "rectangle.mkv");

        await RecordWindowAsync(target.Handle, pumped, TimeSpan.FromSeconds(2));
        await RecordRectangleAsync(bounds, rectangle);

        Assert.True(IsColor(CenterPixel(rectangle), Cover), "positive control: the rectangle recorder sees the cover"); // the old behavior
        Assert.True(IsColor(CenterPixel(pumped), Window), $"the window recording shows the window, got {CenterPixel(pumped)}");
    }

    [RecordingFact]
    public async Task AWindowMinimizedMidRecordingKeepsItsLengthAndItsLastPicture()
    {
        using SolidWindow target = new(SpotOnScreen(), Window.Red, Window.Green, Window.Blue, inFront: false);
        await Task.Delay(400);
        string video = Path.Combine(_folder, "minimized.mkv");

        await RecordWindowAsync(target.Handle, video, TimeSpan.FromSeconds(2), afterMilliseconds: 800, midway: target.Minimize);

        int frames = FrameCount(video);
        Assert.InRange(frames, FrameRate * 2 * 0.9, FrameRate * 2 * 1.1);
        Assert.True(IsColor(CenterPixel(video, atSeconds: 1.7), Window), $"the last picture of the window stays, got {CenterPixel(video, atSeconds: 1.7)}");
    }

    [RecordingFact]
    public async Task AWindowClosedMidRecordingEndsTheInputAndFfmpegFinishesTheFile()
    {
        using SolidWindow target = new(SpotOnScreen(), Window.Red, Window.Green, Window.Blue, inFront: false);
        await Task.Delay(400);
        string video = Path.Combine(_folder, "closed.mkv");
        using WindowFramePump pump = OpenPump(target.Handle);
        using FfmpegProcess ffmpeg = FfmpegProcess.Start(FfmpegTools.Ffmpeg()!, FfmpegArguments.RecordFromPipe(pump.Width, pump.Height, FrameRate, video));
        pump.Begin(ffmpeg.Input);
        await Task.Delay(800);

        target.Close();
        int exit = await ffmpeg.WaitAsync(TimeSpan.FromSeconds(15), CancellationToken.None);

        Assert.Equal(0, exit);
        Assert.True(pump.WindowClosed);
        Assert.InRange(FrameCount(video), FrameRate * 0.4, FrameRate * 2);
    }

    [RecordingFact]
    public async Task AWindowDraggedMidRecordingReportsItsNewPlaceSoTheBorderCanFollow()
    {
        ScreenRect start = SpotOnScreen();
        using SolidWindow target = new(start, Window.Red, Window.Green, Window.Blue, inFront: false);
        await Task.Delay(400);
        using WindowFramePump pump = OpenPump(target.Handle);
        List<ScreenRect?> places = [];
        pump.PlaceChanged += place => { lock (places) { places.Add(place); } };
        pump.Begin(Stream.Null);

        target.MoveTo(start.X + 150, start.Y + 90);
        await Task.Delay(600);
        await pump.StopAsync();

        ScreenRect? last;
        lock (places)
        {
            last = places.LastOrDefault();
        }

        ScreenRect moved;
        using (DpiScope.PerMonitor())
        {
            ScreenRect outer = WindowFinder.OuterBounds(target.Handle);
            moved = WindowFinder.VisibleBounds(target.Handle, outer).Intersect(outer);
        }

        Assert.NotNull(last);
        Assert.Equal(moved, last);
    }

    private static ScreenRect SpotOnScreen()
    {
        ScreenRect screen = Desktop.VirtualScreen();
        return new ScreenRect(screen.X + 200, screen.Y + 200, 320, 240);
    }

    private static WindowFramePump OpenPump(nint window)
    {
        using DpiScope scope = DpiScope.PerMonitor();
        return WindowFramePump.Open(window, FrameRate);
    }

    private static async Task RecordWindowAsync(nint window, string output, TimeSpan length, int afterMilliseconds = 0, Action? midway = null)
    {
        using WindowFramePump pump = OpenPump(window);
        using FfmpegProcess ffmpeg = FfmpegProcess.Start(FfmpegTools.Ffmpeg()!, FfmpegArguments.RecordFromPipe(pump.Width, pump.Height, FrameRate, output));
        pump.Begin(ffmpeg.Input);
        if (midway is not null)
        {
            await Task.Delay(afterMilliseconds);
            midway();
        }

        await Task.Delay(length - TimeSpan.FromMilliseconds(afterMilliseconds));
        await pump.StopAsync();
        Assert.Equal(0, await ffmpeg.WaitAsync(TimeSpan.FromSeconds(15), CancellationToken.None));
    }

    /// <summary>What the recorder did before: grab the screen rectangle of the window.</summary>
    private static async Task RecordRectangleAsync(ScreenRect area, string output)
    {
        using FfmpegProcess ffmpeg = FfmpegProcess.Start(FfmpegTools.Ffmpeg()!, FfmpegArguments.RecordWithGdi(area, FrameRate, output));
        await Task.Delay(1500);
        await ffmpeg.RequestStopAsync();
        Assert.Equal(0, await ffmpeg.WaitAsync(TimeSpan.FromSeconds(15), CancellationToken.None));
    }

    private static bool IsColor((byte Red, byte Green, byte Blue) pixel, (byte Red, byte Green, byte Blue) color) =>
        Math.Abs(pixel.Red - color.Red) <= Tolerance && Math.Abs(pixel.Green - color.Green) <= Tolerance && Math.Abs(pixel.Blue - color.Blue) <= Tolerance;

    /// <summary>The middle pixel of one frame, read back by ffmpeg itself.</summary>
    private static (byte Red, byte Green, byte Blue) CenterPixel(string video, double atSeconds = 0.5)
    {
        ProcessStartInfo start = new(FfmpegTools.Ffmpeg()!) { RedirectStandardOutput = true, UseShellExecute = false, CreateNoWindow = true };
        foreach (string argument in (string[])["-v", "error", "-ss", atSeconds.ToString(CultureInfo.InvariantCulture), "-i", video, "-frames:v", "1", "-f", "rawvideo", "-pix_fmt", "rgb24", "pipe:1"])
        {
            start.ArgumentList.Add(argument);
        }

        using Process process = Process.Start(start)!;
        using MemoryStream bytes = new();
        process.StandardOutput.BaseStream.CopyTo(bytes);
        process.WaitForExit();
        byte[] rgb = bytes.ToArray();
        Assert.NotEmpty(rgb);
        (int width, int height) = VideoSize(video);
        int offset = (((height / 2) * width) + (width / 2)) * 3;
        return (rgb[offset], rgb[offset + 1], rgb[offset + 2]);
    }

    private static (int Width, int Height) VideoSize(string video)
    {
        string[] size = Probe(video, "stream=width,height", "csv=s=x:p=0").Split('x');
        return (int.Parse(size[0], CultureInfo.InvariantCulture), int.Parse(size[1], CultureInfo.InvariantCulture));
    }

    private static int FrameCount(string video) =>
        int.Parse(Probe(video, "stream=nb_read_frames", "csv=p=0", "-count_frames"), CultureInfo.InvariantCulture);

    private static string Probe(string video, string entries, string format, params string[] extra)
    {
        ProcessStartInfo start = new(FfmpegTools.Ffprobe()!) { RedirectStandardOutput = true, UseShellExecute = false, CreateNoWindow = true };
        foreach (string argument in (string[])["-v", "error", "-select_streams", "v:0", .. extra, "-show_entries", entries, "-of", format, video])
        {
            start.ArgumentList.Add(argument);
        }

        using Process process = Process.Start(start)!;
        string output = process.StandardOutput.ReadToEnd().Trim();
        process.WaitForExit();
        return output;
    }
}
