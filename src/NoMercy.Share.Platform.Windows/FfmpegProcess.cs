using System.Diagnostics;
using NoMercy.Share.Core;
using NoMercy.Share.Core.Capture;

namespace NoMercy.Share.Platform.Windows;

/// <summary>
/// One ffmpeg run. The arguments go in as a list, never as a command line string. It keeps the last line ffmpeg wrote
/// to its error output, which is where ffmpeg says why it failed.
/// </summary>
internal sealed class FfmpegProcess : IDisposable
{
    private readonly Process _process;
    private string _lastLine = string.Empty;

    private FfmpegProcess(Process process) => _process = process;

    public bool HasExited => _process.HasExited;

    public int ExitCode => _process.ExitCode;

    /// <summary>ffmpeg's input as raw bytes, for frames piped in. Closing it ends the input like an end of file.</summary>
    public Stream Input => _process.StandardInput.BaseStream;

    /// <summary>The last non-blank line ffmpeg wrote to its error output.</summary>
    public string LastLine => Volatile.Read(ref _lastLine);

    public static FfmpegProcess Start(string ffmpegPath, IReadOnlyList<string> arguments)
    {
        ProcessStartInfo start = new(ffmpegPath)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true,
            RedirectStandardError = true
        };
        foreach (string argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }

        Process process = new() { StartInfo = start };
        FfmpegProcess run = new(process);
        process.ErrorDataReceived += (_, line) =>
        {
            if (!string.IsNullOrWhiteSpace(line.Data))
            {
                Volatile.Write(ref run._lastLine, line.Data.Trim());
            }
        };
        process.Start();
        process.BeginErrorReadLine();
        return run;
    }

    /// <summary>Asks ffmpeg to finish the file: "q" on its input is its own stop key.</summary>
    public async Task RequestStopAsync()
    {
        try
        {
            await _process.StandardInput.WriteAsync('q');
            await _process.StandardInput.FlushAsync();
            _process.StandardInput.Close();
        }
        catch (IOException)
        {
            // ffmpeg already ended, so there is nothing left to tell it.
        }
    }

    /// <summary>Waits for the exit and returns its code. When the deadline passes the process tree is killed and a <see cref="RecordingException"/> says so.</summary>
    public async Task<int> WaitAsync(TimeSpan deadline, CancellationToken cancellationToken)
    {
        using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(deadline);
        try
        {
            await _process.WaitForExitAsync(timeout.Token);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            _process.Kill(entireProcessTree: true);
            throw new RecordingException(Strings.Get("error.ffmpeg.timeout"));
        }

        _process.WaitForExit(); // lets the last error lines arrive
        return _process.ExitCode;
    }

    /// <summary>Completes when ffmpeg has ended, however it ended. The last error lines have arrived by then.</summary>
    public async Task ExitedAsync()
    {
        await _process.WaitForExitAsync();
        _process.WaitForExit();
    }

    /// <summary>True when ffmpeg ended inside the window.</summary>
    public async Task<bool> ExitsWithinAsync(TimeSpan window)
    {
        Task exited = ExitedAsync();
        return await Task.WhenAny(exited, Task.Delay(window)) == exited;
    }

    /// <summary>Why ffmpeg ended by itself: its last error line, or the exit code when it wrote none.</summary>
    public RecordingException EndedByItself() =>
        LastLine.Length > 0 ? new RecordingException(LastLine) : Failure(_process.ExitCode);

    /// <summary>The failure message for an exit code that is not 0.</summary>
    public RecordingException Failure(int exitCode) => new(Strings.Get("error.ffmpeg.exited", exitCode, LastLine));

    public void Dispose()
    {
        if (!_process.HasExited)
        {
            _process.Kill(entireProcessTree: true);
        }

        _process.Dispose();
    }
}
