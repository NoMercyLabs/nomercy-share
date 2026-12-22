using System.Text;
using NoMercy.Share.Core.Recent;
using NoMercy.Share.Core.ShareFile;
using NoMercy.Share.Core.Sharing;
using NoMercy.Share.Platform.Windows;

namespace NoMercy.Share.App;

/// <summary>
/// The app started to share one file: no window, no tray, and no single-copy lock, so it runs beside a running Share.
/// It prints one JSON line and ends with 0 when the link is made, 1 when it is not.
/// </summary>
internal static class ShareFileMain
{
    public static int Run(ShareFileRequest request)
    {
        ShareFileReply reply = Share(request);
        using Stream output = Console.OpenStandardOutput();
        byte[] line = new UTF8Encoding(false).GetBytes(reply.ToJsonLine() + "\n");
        output.Write(line);
        output.Flush();
        return reply.Ok ? 0 : 1;
    }

    private static ShareFileReply Share(ShareFileRequest request)
    {
        using HeadlessServices services = new();
        using Win32TextClipboard clipboard = new();
        ShareFlow flow = new(
            services.Uploader,
            clipboard,
            () => services.Settings.Expiry,
            services.Settings.Clipboard,
            new RecentLinks(RecentLinks.DefaultPath(), services.Settings.Recent)
        );
        return new ShareFileRunner(flow, clipboard).RunAsync(request).GetAwaiter().GetResult();
    }
}
