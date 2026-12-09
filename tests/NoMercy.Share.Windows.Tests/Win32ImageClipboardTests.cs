using System.Runtime.InteropServices;
using NoMercy.Share.Platform.Windows;

namespace NoMercy.Share.Windows.Tests;

/// <summary>A fact for the test that replaces what is on the clipboard, so it runs only when NOMERCY_SHARE_CLIPBOARD_TEST=1 asks for it.</summary>
public sealed class ClipboardFactAttribute : FactAttribute
{
    public const string OptInVariable = "NOMERCY_SHARE_CLIPBOARD_TEST";

    public ClipboardFactAttribute()
    {
        if (Environment.GetEnvironmentVariable(OptInVariable) != "1")
        {
            Skip = $"Replaces the clipboard; set {OptInVariable}=1 to run it.";
        }
        else if (!OperatingSystem.IsWindows() || !Environment.UserInteractive)
        {
            Skip = "No interactive Windows desktop on this machine.";
        }
    }
}

/// <summary>
/// Win+V history keeps its own copy of a picture at the moment it is copied. A promised (delayed) top-down bitmap came out
/// all black there, so the picture goes on at once as a bottom-up CF_DIB and as the PNG itself.
/// </summary>
public sealed partial class Win32ImageClipboardTests
{
    private const uint Dib = 8;

    [ClipboardFact]
    public void APictureGoesOnAsABottomUpBitmapAndItsPng()
    {
        // 2 x 2, top-down BGRA: top row red, blue; bottom row green, white. Alpha 0 must not make it transparent.
        byte[] pixels = [0, 0, 255, 0, 255, 0, 0, 0, 0, 255, 0, 0, 255, 255, 255, 0];
        byte[] png = [0x89, 0x50, 0x4E, 0x47, 1, 2, 3];

        using SolidWindow owner = new(new(0, 0, 1, 1), 0, 0, 0, inFront: false);
        Assert.True(Win32ImageClipboard.Set(owner.Handle, png, 2, 2, pixels, 8));

        Assert.True(OpenClipboard(0));
        try
        {
            nint dib = GetClipboardData(Dib);
            Assert.NotEqual(0, dib);
            nint data = GlobalLock(dib);
            try
            {
                Assert.Equal(40, Marshal.ReadInt32(data));
                Assert.Equal(2, Marshal.ReadInt32(data, 4));
                Assert.Equal(2, Marshal.ReadInt32(data, 8)); // positive: bottom-up
                Assert.Equal(32, Marshal.ReadInt16(data, 14));
                Assert.Equal(0, Marshal.ReadInt32(data, 16)); // BI_RGB
                byte[] stored = new byte[16];
                Marshal.Copy(data + 40, stored, 0, 16);
                // The bottom row comes first; every pixel is opaque.
                Assert.Equal([0, 255, 0, 255, 255, 255, 255, 255, 0, 0, 255, 255, 255, 0, 0, 255], stored);
            }
            finally
            {
                GlobalUnlock(dib);
            }

            nint pngHandle = GetClipboardData(RegisterClipboardFormat("PNG"));
            Assert.NotEqual(0, pngHandle);
            nint pngData = GlobalLock(pngHandle);
            try
            {
                byte[] storedPng = new byte[png.Length];
                Marshal.Copy(pngData, storedPng, 0, png.Length);
                Assert.Equal(png, storedPng);
            }
            finally
            {
                GlobalUnlock(pngHandle);
            }
        }
        finally
        {
            CloseClipboard();
        }
    }

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool OpenClipboard(nint owner);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool CloseClipboard();

    [LibraryImport("user32.dll")]
    private static partial nint GetClipboardData(uint format);

    [LibraryImport("user32.dll", EntryPoint = "RegisterClipboardFormatW", StringMarshalling = StringMarshalling.Utf16)]
    private static partial uint RegisterClipboardFormat(string name);

    [LibraryImport("kernel32.dll")]
    private static partial nint GlobalLock(nint memory);

    [LibraryImport("kernel32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GlobalUnlock(nint memory);
}
