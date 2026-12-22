using NoMercy.Share.Core.Settings;

namespace NoMercy.Share.Core.ShareFile;

/// <summary>Tells whether the app was started to share one file, and which file.</summary>
public static class ShareFileArguments
{
    /// <summary>The request in the start arguments; null when this is not a share-a-file start.</summary>
    public static ShareFileRequest? Parse(string[] args)
    {
        int at = Array.FindIndex(args, arg => arg.Equals(ShareDefaults.ShareArgument, StringComparison.OrdinalIgnoreCase));
        if (at < 0)
        {
            return null;
        }

        string path = at + 1 < args.Length && !IsNoClipboard(args[at + 1]) ? args[at + 1] : string.Empty;
        return new ShareFileRequest(path, CopyLink: !args.Any(IsNoClipboard));
    }

    private static bool IsNoClipboard(string arg) => arg.Equals(ShareDefaults.NoClipboardArgument, StringComparison.OrdinalIgnoreCase);
}
