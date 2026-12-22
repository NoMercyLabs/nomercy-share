using System.Runtime.InteropServices;
using NoMercy.Share.Core;

namespace NoMercy.Share.Platform.Windows;

/// <summary>
/// The clipboard for a start with no window: it puts text on it, owned by a hidden message-only window of the built-in
/// STATIC class. It can only set text; the headless share start needs nothing more.
/// </summary>
public sealed class Win32TextClipboard : IClipboard, IDisposable
{
    private static readonly nint ClassName = Marshal.StringToHGlobalUni("STATIC");

    private readonly nint _window = NativeMethods.CreateWindow(
        0,
        ClassName,
        0,
        0,
        0,
        0,
        0,
        0,
        NativeMethods.MessageOnlyParent,
        0,
        NativeMethods.GetModuleHandle(0),
        0
    );

    public Task SetTextAsync(string text, CancellationToken cancellationToken = default) =>
        Win32ImageClipboard.SetText(_window, text) ? Task.CompletedTask : Task.FromException(new IOException("The clipboard is held by another program."));

    public Task<string?> GetTextAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();

    public Task SetImageAsync(string pngFilePath, CancellationToken cancellationToken = default) => throw new NotSupportedException();

    public void Dispose()
    {
        if (_window != 0)
        {
            NativeMethods.DestroyWindow(_window);
        }
    }
}
