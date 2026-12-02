using System.Diagnostics;
using NoMercy.Share.Core;
using NoMercy.Share.Core.Capture;
using NoMercy.Share.Core.Settings;

namespace NoMercy.Share.Platform.Windows;

/// <summary>
/// Records a region of one monitor with ffmpeg (Desktop Duplication, else GDI), then squeezes the file under the size cap.
/// The sound switches in the settings decide whether system sound and the microphone are recorded to WAV files beside it.
/// </summary>
public sealed class FfmpegScreenRecorder(CaptureFiles files, IRegionSelector selector, Func<RecordingSettings> current) : IScreenRecorder
{
    private const string RawExtension = ".mkv";

    /// <summary>libvpx names its pass log after the -passlogfile value plus this.</summary>
    private const string PassLogSuffix = "-0.log";

    private const string SoundExtension = ".wav";

    private static readonly TimeSpan FramePoll = TimeSpan.FromMilliseconds(5);

    private FfmpegProcess? _recording;
    private RecordingSound? _sound;
    private WindowFramePump? _pump;
    private string? _ffmpeg;
    private string? _rawPath;
    private RecordingTarget _target;
    private Stopwatch _clock = new();
    private RecordingSettings _settings = current();

    public FfmpegScreenRecorder(CaptureFiles files, IRegionSelector selector, RecordingSettings settings)
        : this(files, selector, () => settings)
    {
    }

    public bool IsRecording => _recording is not null;

    public string? StartNotice { get; private set; }

    /// <summary>The sound files of the recording that runs, or of the last one; their offsets are from the first video frame.</summary>
    internal IReadOnlyList<AudioTrack> SoundTracks => _sound?.Tracks ?? [];

    public event EventHandler<string>? Failed;

    public event EventHandler<ScreenRect?>? RecordedAreaChanged;

    /// <summary>An area is dragged by the user, where Escape cancels; a window or full screen is taken as it is now.</summary>
    public async Task StartAsync(RecordingOptions options, CancellationToken cancellationToken = default)
    {
        _settings = current();
        string ffmpeg = FfmpegLocator.Find(_settings.FfmpegPath, Environment.GetEnvironmentVariable("PATH"), FfmpegLocator.NoMercyBuilds())
            ?? throw new RecordingException(Strings.Get("error.ffmpeg.missing"));
        WindowFramePump? pump = null;
        try
        {
            ScreenRect region;
            if (options.Source == CaptureKind.Window)
            {
                (region, pump) = OpenWindow();
            }
            else
            {
                region = await RegionOfAsync(options.Source, cancellationToken);
            }

            IReadOnlyList<ScreenRect> monitors;
            using (DpiScope.PerMonitor())
            {
                monitors = MonitorList.Current();
            }

            _target = RecordingTarget.For(region, monitors);
            _rawPath = files.NewPath(RawExtension);
            _ffmpeg = ffmpeg;
            ScreenRect area = _target.AreaOn(monitors);
            bool flush = _settings.Audio.Any;
            // A window is recorded from its own picture, so what covers it or hides it does not show.
            FfmpegProcess recording = await GrabAsync(ffmpeg, pump is not null
                ? FfmpegArguments.RecordFromPipe(pump.Width, pump.Height, _settings.FrameRate, _rawPath, flush)
                : await DesktopDuplicationWorksAsync(ffmpeg, cancellationToken)
                    ? FfmpegArguments.Record(_target, _settings.FrameRate, _rawPath, flush)
                    : FfmpegArguments.RecordWithGdi(area, _settings.FrameRate, _rawPath, flush), pump);

            _pump = pump;
            _recording = recording;
            // Raised before the watch starts, so the null of an early death cannot come first.
            RecordedAreaChanged?.Invoke(this, area);
            if (pump is not null)
            {
                // The border follows the window as it is dragged; a minimized window has none.
                pump.PlaceChanged += place =>
                {
                    if (_recording == recording)
                    {
                        RecordedAreaChanged?.Invoke(this, place);
                    }
                };
            }

            _ = WatchAsync(recording, _rawPath, pump);
        }
        catch
        {
            pump?.Dispose();
            throw;
        }
    }

    /// <summary>The window to record, found now: its rectangle for the border and the pump that takes its pictures.</summary>
    private (ScreenRect Region, WindowFramePump Pump) OpenWindow()
    {
        using DpiScope scope = DpiScope.PerMonitor();
        try
        {
            nint window = WindowFinder.FindTarget();
            return (WindowFinder.VisibleBounds(window, WindowFinder.OuterBounds(window)), WindowFramePump.Open(window, _settings.FrameRate));
        }
        catch (InvalidOperationException error)
        {
            throw new RecordingException(error.Message);
        }
    }

    /// <summary>Desktop Duplication cannot start over Remote Desktop, among other places; the recording then uses GDI.</summary>
    private async Task<bool> DesktopDuplicationWorksAsync(string ffmpeg, CancellationToken cancellationToken)
    {
        using FfmpegProcess probe = FfmpegProcess.Start(ffmpeg, FfmpegArguments.ProbeDesktopDuplication(_target, _settings.FrameRate));
        bool works = await probe.WaitAsync(TimeSpan.FromSeconds(_settings.StopTimeoutSeconds), cancellationToken) == 0;
        if (!works)
        {
            Trace.TraceWarning("Desktop Duplication did not start, recording with GDI: {0}", probe.LastLine);
        }

        return works;
    }

    /// <summary>Starts one grab with its sound; a grab that quits at once leaves no file and throws ffmpeg's reason.</summary>
    private async Task<FfmpegProcess> GrabAsync(string ffmpeg, IReadOnlyList<string> arguments, WindowFramePump? pump)
    {
        FfmpegProcess recording = FfmpegProcess.Start(ffmpeg, arguments);
        pump?.Begin(recording.Input);
        _clock = Stopwatch.StartNew();
        _sound = null;
        StartNotice = null;
        if (_settings.Audio.Any)
        {
            long firstFrame = await FirstFrameAsync(recording, _rawPath!);
            _sound = RecordingSound.Start(_settings.Audio, () => files.NewPath(SoundExtension), firstFrame);
            StartNotice = _sound.Notice;
        }

        if (!await recording.ExitsWithinAsync(TimeSpan.FromMilliseconds(_settings.StartupCheckMilliseconds)))
        {
            return recording;
        }

        using (recording)
        {
            DeleteQuietly(_rawPath!);
            await DiscardSoundAsync();
            throw recording.EndedByItself();
        }
    }

    private async Task<ScreenRect> RegionOfAsync(CaptureKind source, CancellationToken cancellationToken)
    {
        if (source == CaptureKind.Region)
        {
            ScreenFrame frozen = await Task.Run(WindowsScreenCapture.FrozenVirtualScreen, cancellationToken);
            return await selector.SelectAsync(frozen, cancellationToken) is { IsEmpty: false } area
                ? area
                : throw new OperationCanceledException("The region selection was cancelled.");
        }

        using DpiScope scope = DpiScope.PerMonitor();
        return GdiScreen.CursorMonitor();
    }

    /// <summary>The moment ffmpeg has written its first bytes, which it does when the first frame arrives; at the wait limit it is just now.</summary>
    private async Task<long> FirstFrameAsync(FfmpegProcess recording, string raw)
    {
        TimeSpan limit = TimeSpan.FromMilliseconds(_settings.FirstFrameWaitMilliseconds);
        while (!recording.HasExited && _clock.Elapsed < limit && new FileInfo(raw) is not { Exists: true, Length: > 0 })
        {
            await Task.Delay(FramePoll);
        }

        return Stopwatch.GetTimestamp();
    }

    private async Task DiscardSoundAsync()
    {
        RecordingSound? sound = Interlocked.Exchange(ref _sound, null);
        if (sound is not null)
        {
            await sound.DiscardAsync();
        }
    }

    /// <summary>Ends the recording state when ffmpeg quits without a stop: the half-written file goes and <see cref="Failed"/> says why.</summary>
    private async Task WatchAsync(FfmpegProcess recording, string raw, WindowFramePump? pump)
    {
        await recording.ExitedAsync();
        if (pump is { WindowClosed: true } && recording.ExitCode == 0)
        {
            return; // the window was closed: the file is finished, and the stop that follows squeezes it as usual
        }

        if (Interlocked.CompareExchange(ref _recording, null, recording) != recording)
        {
            return; // StopAsync took the recording and reads the exit itself
        }

        RecordedAreaChanged?.Invoke(this, null);
        string reason = recording.EndedByItself().Message;
        recording.Dispose();
        pump?.Dispose();
        DeleteQuietly(raw);
        await DiscardSoundAsync();
        Failed?.Invoke(this, reason);
    }

    private static void DeleteQuietly(string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (IOException)
        {
            // A file that cannot go now is left for the user; the failure notice matters more.
        }
    }

    /// <summary>Stops the recording, squeezes it to an mp4 and removes the raw file. A failure keeps the raw file and says why.</summary>
    public async Task<CaptureResult> StopAsync(CancellationToken cancellationToken = default)
    {
        FfmpegProcess recording = Interlocked.Exchange(ref _recording, null) ?? throw new InvalidOperationException("No recording is running.");
        RecordedAreaChanged?.Invoke(this, null);
        string raw = _rawPath!;
        double seconds = _clock.Elapsed.TotalSeconds;
        RecordingSound? sound = _sound;
        WindowFramePump? pump = Interlocked.Exchange(ref _pump, null);
        (int width, int height) = pump is null ? (_target.Width, _target.Height) : (pump.Width, pump.Height);
        using (recording)
        {
            if (pump is null)
            {
                await recording.RequestStopAsync();
            }
            else
            {
                await pump.StopAsync(); // closing ffmpeg's input is its end of file
                pump.Dispose();
            }

            Task soundStopped = sound?.StopAsync() ?? Task.CompletedTask; // an idle loopback takes seconds to notice the stop
            int exit = await recording.WaitAsync(TimeSpan.FromSeconds(_settings.StopTimeoutSeconds), cancellationToken);
            await soundStopped;
            if (exit != 0)
            {
                throw recording.Failure(exit);
            }
        }

        IReadOnlyList<AudioTrack> tracks = sound?.Tracks ?? [];
        VideoPlan plan = VideoBudget.Plan(seconds, width, height, _settings, includeAudio: tracks.Count > 0);
        VideoEncoder encoder = VideoEncoder.From(_settings);
        string output = files.NewPath(encoder.Extension);
        EncodePass? study = encoder.IsTwoPass ? new EncodePass(1, Path.ChangeExtension(raw, null) + "-pass") : null;
        try
        {
            if (study is { } first && await EncodeAsync(raw, output, plan, [], encoder, first, cancellationToken) is { } studyFailure)
            {
                throw studyFailure;
            }

            // A retry keeps the picture, so pass 1's study still holds; only pass 2 runs again.
            SqueezeOutcome outcome = await SizeCapRetry.RunAsync(plan, _settings, async attempt =>
            {
                await SqueezeAsync(raw, output, attempt, tracks, encoder, study is { } log ? log with { Number = 2 } : null, cancellationToken);
                return new FileInfo(output).Length;
            });

            File.Delete(raw);
            sound?.Delete();
            long capBytes = (long)(_settings.MaxSizeMegabytes * 1024 * 1024);
            return new CaptureResult(output, encoder.ContentType, outcome.Plan.Width, outcome.Plan.Height, outcome.Bytes, capBytes);
        }
        finally
        {
            if (study is { } log)
            {
                DeleteQuietly(log.LogPath + PassLogSuffix);
            }
        }
    }

    /// <summary>One squeeze with the chosen encoder. A GPU encode that fails is done again on the CPU, so a driver problem never loses the recording. A retry writes over the file of the pass before it.</summary>
    private async Task SqueezeAsync(string raw, string output, VideoPlan plan, IReadOnlyList<AudioTrack> tracks, VideoEncoder encoder, EncodePass? pass, CancellationToken cancellationToken)
    {
        if (await EncodeAsync(raw, output, plan, tracks, encoder, pass, cancellationToken) is { } failure)
        {
            if (encoder.IsCpu || await EncodeAsync(raw, output, plan, tracks, encoder.OnCpu(), pass, cancellationToken) is not null)
            {
                throw failure;
            }
        }
    }

    /// <summary>One encode; null when it worked, else the failure that says why.</summary>
    private async Task<RecordingException?> EncodeAsync(string raw, string output, VideoPlan plan, IReadOnlyList<AudioTrack> tracks, VideoEncoder encoder, EncodePass? pass, CancellationToken cancellationToken)
    {
        using FfmpegProcess squeeze = FfmpegProcess.Start(_ffmpeg!, FfmpegArguments.Compress(raw, output, plan, tracks, _settings.AudioBitrateKbps, encoder, pass));
        int exit = await squeeze.WaitAsync(TimeSpan.FromSeconds(_settings.CompressTimeoutSeconds), cancellationToken);
        return exit == 0 ? null : squeeze.Failure(exit);
    }
}
