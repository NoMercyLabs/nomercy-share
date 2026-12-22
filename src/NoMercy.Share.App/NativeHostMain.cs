using NoMercy.Share.Core.Capture;
using NoMercy.Share.Core.NativeHost;
using NoMercy.Share.Core.Recent;
using NoMercy.Share.Core.Settings;

namespace NoMercy.Share.App;

/// <summary>The app as a native messaging host: no window, no hotkeys, no tray. It answers one message from the extension and ends.</summary>
internal static class NativeHostMain
{
    public static int Run(string origin)
    {
        using HeadlessServices services = new();
        ShareSettings settings = services.Settings;
        NativeShareRequestHandler handler = new(
            settings.NativeHost,
            new CaptureFiles(settings.Capture, Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), () => DateTimeOffset.UtcNow),
            services.Uploader,
            () => settings.Expiry,
            new RecentLinks(RecentLinks.DefaultPath(), settings.Recent)
        );
        NativeHostRunner runner = new(new NativeMessageCodec(settings.NativeHost), handler);
        runner.RunAsync(origin, Console.OpenStandardInput(), Console.OpenStandardOutput()).GetAwaiter().GetResult();
        return 0;
    }
}
