using System.Diagnostics;
using System.Runtime.InteropServices;
using NoMercy.Share.Core.Capture;

namespace NoMercy.Share.Platform.Windows;

/// <summary>
/// Pictures of one window, whatever is in front of it or whether it is minimized: PrintWindow asks the window itself for its
/// picture, at the size it had at the start. Each picture goes out as a raw BGRA frame at the frame rate, for ffmpeg's input.
/// A picture that cannot be had (the window is minimized, or refuses) repeats the last good one, so the video keeps its length.
/// When the window is closed the output ends, and ffmpeg finishes the file.
/// </summary>
internal sealed class WindowFramePump : IDisposable
{
    private readonly nint _window;
    private readonly int _frameRate;
    private readonly ScreenRect _outer;
    private readonly int _cropX;
    private readonly int _cropY;
    private readonly CancellationTokenSource _stop = new();
    private Task _loop = Task.CompletedTask;
    private volatile bool _windowClosed;

    private WindowFramePump(nint window, int frameRate, ScreenRect outer, ScreenRect visible)
    {
        _place = visible;
        _window = window;
        _frameRate = frameRate;
        _outer = outer;
        _cropX = visible.X - outer.X;
        _cropY = visible.Y - outer.Y;
        Width = visible.Width & ~1; // the encoder wants even sizes
        Height = visible.Height & ~1;
    }

    /// <summary>The frame size for the whole recording: the visible frame of the window at the start.</summary>
    public int Width { get; }

    public int Height { get; }

    /// <summary>The window's visible frame each time it moves, in physical pixels; null while minimized. Raised on the pump's thread.</summary>
    public event Action<ScreenRect?>? PlaceChanged;

    private ScreenRect? _place;

    /// <summary>True when the output ended because the window was closed.</summary>
    public bool WindowClosed => _windowClosed;

    /// <summary>Measures the window now. Call it where the thread is per-monitor DPI aware, so the sizes are physical pixels.</summary>
    public static WindowFramePump Open(nint window, int frameRate)
    {
        ScreenRect outer = WindowFinder.OuterBounds(window);
        ScreenRect visible = WindowFinder.VisibleBounds(window, outer).Intersect(outer);
        return visible.Width < 2 || visible.Height < 2
            ? throw new InvalidOperationException("The window has no size to record.")
            : new WindowFramePump(window, frameRate, outer, visible);
    }

    /// <summary>Starts writing frames. The pump closes <paramref name="output"/> when it ends, which ends the input of ffmpeg.</summary>
    public void Begin(Stream output) =>
        _loop = Task.Factory.StartNew(() => Run(output, _stop.Token), TaskCreationOptions.LongRunning);

    /// <summary>Stops the frames, ends the output and waits until that is done.</summary>
    public async Task StopAsync()
    {
        await _stop.CancelAsync();
        await _loop;
    }

    public void Dispose()
    {
        _stop.Cancel();
        _loop.Wait();
        _stop.Dispose();
    }

    private void Run(Stream output, CancellationToken stop)
    {
        using DpiScope scope = DpiScope.PerMonitor();
        using Dib dib = Dib.Create(_outer.Width, _outer.Height);
        byte[] frame = new byte[Width * Height * ScreenFrame.BytesPerPixel];
        Stopwatch clock = Stopwatch.StartNew();
        long written = 0;
        try
        {
            while (!stop.IsCancellationRequested)
            {
                if (!NativeMethods.IsWindow(_window))
                {
                    _windowClosed = true;
                    break;
                }

                long due = (long)(clock.Elapsed.TotalSeconds * _frameRate) + 1;
                if (written >= due)
                {
                    stop.WaitHandle.WaitOne(TimeSpan.FromSeconds(Math.Max(0, ((double)written / _frameRate) - clock.Elapsed.TotalSeconds)));
                    continue;
                }

                ReportPlace();
                Capture(dib, frame);
                for (; written < due; written++) // a slow picture is shown again for the frames it was late for
                {
                    output.Write(frame);
                }
            }
        }
        catch (IOException)
        {
            // ffmpeg ended and closed its input; the recorder sees the exit.
        }
        finally
        {
            output.Dispose();
        }
    }

    private void ReportPlace()
    {
        ScreenRect? place = null;
        if (!NativeMethods.IsIconic(_window))
        {
            ScreenRect outer = WindowFinder.OuterBounds(_window);
            place = WindowFinder.VisibleBounds(_window, outer).Intersect(outer);
        }

        if (place != _place)
        {
            _place = place;
            PlaceChanged?.Invoke(place);
        }
    }

    /// <summary>Takes one picture into <paramref name="frame"/>; when none can be had the frame stays as it was.</summary>
    private void Capture(Dib dib, byte[] frame)
    {
        if (NativeMethods.IsIconic(_window))
        {
            return;
        }

        dib.Clear();
        if (!NativeMethods.PrintWindow(_window, dib.Context, NativeMethods.PrintWindowRenderFullContent))
        {
            return;
        }

        DrawCursor(dib);
        dib.CopyOpaque(_cropX, _cropY, Width, Height, frame);
    }

    /// <summary>PrintWindow leaves the mouse cursor out; it is drawn where it is over the window now.</summary>
    private void DrawCursor(Dib dib)
    {
        NativeMethods.CursorInfo cursor = new() { Size = (uint)Marshal.SizeOf<NativeMethods.CursorInfo>() };
        if (!NativeMethods.GetCursorInfo(ref cursor) || cursor.Flags != NativeMethods.CursorShowing
            || !NativeMethods.GetWindowRect(_window, out NativeMethods.Rect rect)
            || cursor.Position.X < rect.Left || cursor.Position.X >= rect.Right || cursor.Position.Y < rect.Top || cursor.Position.Y >= rect.Bottom
            || !NativeMethods.GetIconInfo(cursor.Cursor, out NativeMethods.IconInfo icon))
        {
            return;
        }

        NativeMethods.DeleteObject(icon.Mask);
        NativeMethods.DeleteObject(icon.Color);
        NativeMethods.DrawIconEx(dib.Context, cursor.Position.X - rect.Left - (int)icon.HotspotX, cursor.Position.Y - rect.Top - (int)icon.HotspotY,
            cursor.Cursor, 0, 0, 0, 0, NativeMethods.DrawIconNormal);
    }
}
