using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using NoMercy.Share.Platform.Windows;

namespace NoMercy.Share.App;

/// <summary>
/// The clipboard through Avalonia, so every desktop shares one implementation. It lives in the app rather than
/// the platform module because it needs a window of this UI toolkit.
/// </summary>
public sealed class AvaloniaClipboard(Func<TopLevel?> owner) : Core.IClipboard
{
    // The clipboard renders the picture on demand, so the bitmap must outlive the call; the next picture replaces it.
    private Bitmap? _image;

    public async Task SetTextAsync(string text, CancellationToken cancellationToken = default)
    {
        if (owner()?.Clipboard is { } clipboard)
        {
            await clipboard.SetTextAsync(text);
        }
    }

    public async Task<string?> GetTextAsync(CancellationToken cancellationToken = default) =>
        owner()?.Clipboard is { } clipboard ? await clipboard.TryGetTextAsync() : null;

    public async Task SetImageAsync(string pngFilePath, CancellationToken cancellationToken = default)
    {
        // Avalonia only promises a top-down bitmap, which Win+V history keeps as an all-black picture.
        if (OperatingSystem.IsWindows() && await SetOnWindowsAsync(pngFilePath, cancellationToken))
        {
            return;
        }

        if (owner()?.Clipboard is { } clipboard)
        {
            Bitmap next = new(pngFilePath);
            await clipboard.SetBitmapAsync(next);
            _image?.Dispose();
            _image = next;
        }
    }

    private async Task<bool> SetOnWindowsAsync(string pngFilePath, CancellationToken cancellationToken)
    {
        nint window = owner()?.TryGetPlatformHandle()?.Handle ?? 0;
        byte[] png = await File.ReadAllBytesAsync(pngFilePath, cancellationToken);
        using Bitmap bitmap = new(new MemoryStream(png));
        bool rgba = bitmap.Format == PixelFormats.Rgba8888;
        if (window == 0 || !(rgba || bitmap.Format == PixelFormats.Bgra8888))
        {
            return false;
        }

        PixelSize size = bitmap.PixelSize;
        int stride = size.Width * 4;
        byte[] pixels = new byte[stride * size.Height];
        GCHandle pinned = GCHandle.Alloc(pixels, GCHandleType.Pinned);
        try
        {
            bitmap.CopyPixels(new PixelRect(size), pinned.AddrOfPinnedObject(), pixels.Length, stride);
        }
        finally
        {
            pinned.Free();
        }

        if (rgba)
        {
            for (int at = 0; at < pixels.Length; at += 4)
            {
                (pixels[at], pixels[at + 2]) = (pixels[at + 2], pixels[at]);
            }
        }

        return Win32ImageClipboard.Set(window, png, size.Width, size.Height, pixels, stride);
    }
}
