using System.Runtime.InteropServices;
using NoMercy.Share.Core.Capture;

namespace NoMercy.Share.Windows.Tests;

/// <summary>A borderless window of one made-up solid color, on its own thread with its own message loop, for tests that need a known picture on screen.</summary>
internal sealed partial class SolidWindow : IDisposable
{
    private const uint PopupVisible = 0x80000000 | 0x10000000;
    private const uint NoActivate = 0x08000000;
    private const uint Topmost = 0x00000008;
    private const uint MinimizeCommand = 6;
    private const uint NoSizeNoZOrderNoActivate = 0x0001 | 0x0004 | 0x0010;
    private const uint CloseMessage = 0x0010;
    private const uint RemoveMessage = 1;

    private static int _classCount;

    private readonly Thread _thread;
    private readonly ManualResetEventSlim _ready = new();
    private volatile bool _stop;

    /// <param name="red">Color parts, 0 to 255.</param>
    public SolidWindow(ScreenRect bounds, byte red, byte green, byte blue, bool inFront)
    {
        _thread = new Thread(() => Run(bounds, red | (uint)(green << 8) | (uint)(blue << 16), inFront)) { IsBackground = true };
        _thread.Start();
        _ready.Wait();
    }

    public nint Handle { get; private set; }

    public void Minimize() => ShowWindow(Handle, MinimizeCommand);

    /// <summary>The way a user drags it: same size, new place.</summary>
    public void MoveTo(int x, int y) => SetWindowPos(Handle, 0, x, y, 0, 0, NoSizeNoZOrderNoActivate);

    /// <summary>The way a user closes it: the window is destroyed by its own thread.</summary>
    public void Close() => PostMessage(Handle, CloseMessage, 0, 0);

    public void Dispose()
    {
        _stop = true;
        _thread.Join();
        _ready.Dispose();
    }

    private void Run(ScreenRect bounds, uint colorRef, bool inFront)
    {
        string className = $"NoMercyShareTestSolid{Interlocked.Increment(ref _classCount)}";
        nint name = Marshal.StringToHGlobalUni(className);
        nint defaultProc = NativeLibrary.GetExport(NativeLibrary.Load("user32.dll"), "DefWindowProcW");
        WindowClass windowClass = new()
        {
            Size = (uint)Marshal.SizeOf<WindowClass>(),
            WindowProc = defaultProc,
            Background = CreateSolidBrush(colorRef),
            ClassName = name
        };
        RegisterClassEx(in windowClass);
        Handle = CreateWindowEx(NoActivate | (inFront ? Topmost : 0), name, 0, PopupVisible, bounds.X, bounds.Y, bounds.Width, bounds.Height, 0, 0, 0, 0);
        _ready.Set();
        while (!_stop)
        {
            while (PeekMessage(out Message message, 0, 0, 0, RemoveMessage))
            {
                DispatchMessage(in message);
            }

            Thread.Sleep(5);
        }

        DestroyWindow(Handle);
        Marshal.FreeHGlobal(name);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct WindowClass
    {
        public uint Size;
        public uint Style;
        public nint WindowProc;
        public int ClassExtra;
        public int WindowExtra;
        public nint Instance;
        public nint Icon;
        public nint Cursor;
        public nint Background;
        public nint MenuName;
        public nint ClassName;
        public nint SmallIcon;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Message
    {
        public nint Window;
        public uint Id;
        public nint WParam;
        public nint LParam;
        public uint Time;
        public int X;
        public int Y;
    }

    [LibraryImport("gdi32.dll")]
    private static partial nint CreateSolidBrush(uint color);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SetWindowPos(nint window, nint insertAfter, int x, int y, int width, int height, uint flags);

    [LibraryImport("user32.dll", EntryPoint = "RegisterClassExW")]
    private static partial ushort RegisterClassEx(in WindowClass windowClass);

    [LibraryImport("user32.dll", EntryPoint = "CreateWindowExW")]
    private static partial nint CreateWindowEx(uint extendedStyle, nint className, nint windowName, uint style, int x, int y, int width, int height, nint parent, nint menu, nint instance, nint parameter);

    [LibraryImport("user32.dll", EntryPoint = "PeekMessageW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool PeekMessage(out Message message, nint window, uint min, uint max, uint remove);

    [LibraryImport("user32.dll", EntryPoint = "DispatchMessageW")]
    private static partial nint DispatchMessage(in Message message);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool DestroyWindow(nint window);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool ShowWindow(nint window, uint command);

    [LibraryImport("user32.dll", EntryPoint = "PostMessageW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool PostMessage(nint window, uint message, nint wParam, nint lParam);
}
