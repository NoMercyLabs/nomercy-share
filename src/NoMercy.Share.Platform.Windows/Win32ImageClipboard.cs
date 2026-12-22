using System.Runtime.InteropServices;

namespace NoMercy.Share.Platform.Windows;

/// <summary>
/// Puts a picture on the Windows clipboard at once, as a bottom-up 32-bit CF_DIB and as the PNG file itself. Win+V history
/// keeps its own copy at the moment of the copy; a promised top-down bitmap came out all black there.
/// </summary>
public static partial class Win32ImageClipboard
{
    private const uint Dib = 8;
    private const uint UnicodeText = 13;
    private const uint Moveable = 0x0002;
    private const int HeaderBytes = 40;
    private const int OpenTries = 10;
    private static readonly TimeSpan OpenRetryDelay = TimeSpan.FromMilliseconds(20);

    /// <param name="owner">A window of this app: without an owner, Windows refuses the data after emptying the clipboard.</param>
    /// <param name="png">The PNG file, for programs that paste PNG with its transparency.</param>
    /// <param name="bgraTopDown">The pixels, 4 bytes each (blue, green, red, alpha), top row first.</param>
    /// <returns>False when another program held the clipboard or memory ran out.</returns>
    public static bool Set(nint owner, byte[] png, int width, int height, ReadOnlySpan<byte> bgraTopDown, int stride)
    {
        byte[] dib = BottomUpDib(width, height, bgraTopDown, stride);
        if (owner == 0 || !Open(owner))
        {
            return false;
        }

        try
        {
            return EmptyClipboard() && Put(Dib, dib) && Put(RegisterClipboardFormat("PNG"), png);
        }
        finally
        {
            CloseClipboard();
        }
    }

    /// <summary>Puts plain text on the clipboard, as CF_UNICODETEXT. The text stays after the owner window is gone.</summary>
    /// <returns>False when another program held the clipboard or memory ran out.</returns>
    public static bool SetText(nint owner, string text)
    {
        byte[] bytes = new byte[(text.Length + 1) * sizeof(char)];
        System.Text.Encoding.Unicode.GetBytes(text, bytes);
        if (owner == 0 || !Open(owner))
        {
            return false;
        }

        try
        {
            return EmptyClipboard() && Put(UnicodeText, bytes);
        }
        finally
        {
            CloseClipboard();
        }
    }

    /// <summary>A BITMAPINFOHEADER with a positive height, then the rows bottom first; every pixel opaque.</summary>
    private static byte[] BottomUpDib(int width, int height, ReadOnlySpan<byte> bgraTopDown, int stride)
    {
        int rowBytes = width * 4;
        byte[] dib = new byte[HeaderBytes + rowBytes * height];
        Span<byte> header = dib.AsSpan(0, HeaderBytes);
        BitConverter.TryWriteBytes(header, HeaderBytes);
        BitConverter.TryWriteBytes(header[4..], width);
        BitConverter.TryWriteBytes(header[8..], height);
        BitConverter.TryWriteBytes(header[12..], (short)1);
        BitConverter.TryWriteBytes(header[14..], (short)32);
        BitConverter.TryWriteBytes(header[20..], rowBytes * height);
        for (int row = 0; row < height; row++)
        {
            Span<byte> target = dib.AsSpan(HeaderBytes + (height - 1 - row) * rowBytes, rowBytes);
            bgraTopDown.Slice(row * stride, rowBytes).CopyTo(target);
            for (int alpha = 3; alpha < rowBytes; alpha += 4)
            {
                target[alpha] = 255;
            }
        }

        return dib;
    }

    // Another program may hold the clipboard for a moment.
    private static bool Open(nint owner)
    {
        for (int attempt = 0; attempt < OpenTries; attempt++)
        {
            if (OpenClipboard(owner))
            {
                return true;
            }

            Thread.Sleep(OpenRetryDelay);
        }

        return false;
    }

    private static bool Put(uint format, byte[] bytes)
    {
        nint memory = GlobalAlloc(Moveable, (nuint)bytes.Length);
        if (memory == 0)
        {
            return false;
        }

        nint target = GlobalLock(memory);
        Marshal.Copy(bytes, 0, target, bytes.Length);
        GlobalUnlock(memory);
        if (SetClipboardData(format, memory) != 0)
        {
            return true; // the clipboard owns the memory now
        }

        GlobalFree(memory);
        return false;
    }

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool OpenClipboard(nint owner);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool CloseClipboard();

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool EmptyClipboard();

    [LibraryImport("user32.dll")]
    private static partial nint SetClipboardData(uint format, nint memory);

    [LibraryImport("user32.dll", EntryPoint = "RegisterClipboardFormatW", StringMarshalling = StringMarshalling.Utf16)]
    private static partial uint RegisterClipboardFormat(string name);

    [LibraryImport("kernel32.dll")]
    private static partial nint GlobalAlloc(uint flags, nuint bytes);

    [LibraryImport("kernel32.dll")]
    private static partial nint GlobalLock(nint memory);

    [LibraryImport("kernel32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GlobalUnlock(nint memory);

    [LibraryImport("kernel32.dll")]
    private static partial nint GlobalFree(nint memory);
}
