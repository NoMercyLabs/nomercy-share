using System.Diagnostics;
using NoMercy.Share.Core.Capture;
using NoMercy.Share.Core.Settings;
using NoMercy.Share.Core.Sharing;

namespace NoMercy.Share.Core.ShareFile;

/// <summary>
/// Shares one file with the user's sharing settings, lists the link, and puts it on the clipboard when asked.
/// Any file type uploads; the type only names the upload. A video goes up as it is: the size cap works while recording.
/// </summary>
public sealed class ShareFileRunner(ShareFlow flow, IClipboard clipboard)
{
    public async Task<ShareFileReply> RunAsync(ShareFileRequest request, CancellationToken cancellationToken = default)
    {
        string path = request.FilePath;
        if (string.IsNullOrWhiteSpace(path))
        {
            return ShareFileReply.Failure(path, "share.file.nopath");
        }

        if (!File.Exists(path))
        {
            return ShareFileReply.Failure(path, "share.file.missing");
        }

        if (!flow.CanShare)
        {
            return ShareFileReply.Failure(path, "share.file.nohost");
        }

        ShareLink link;
        try
        {
            CaptureResult capture = new(path, ContentTypes.For(Path.GetExtension(path)), SizeBytes: new FileInfo(path).Length);
            link = await flow.UploadAsync(capture, cancellationToken: cancellationToken);
        }
        catch (Exception error) when (error is ShareUploadException or UnknownStorageProviderException)
        {
            return ShareFileReply.Failure(path, "share.file.upload", error.Message);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            return ShareFileReply.Failure(path, "share.file.unreadable", error.Message);
        }

        if (request.CopyLink)
        {
            await CopyAsync(link, cancellationToken);
        }

        return ShareFileReply.Success(link.Url.AbsoluteUri, path);
    }

    /// <summary>The upload worked, so a clipboard that is busy never turns the reply into a failure.</summary>
    private async Task CopyAsync(ShareLink link, CancellationToken cancellationToken)
    {
        try
        {
            await clipboard.SetTextAsync(link.Url.AbsoluteUri, cancellationToken);
        }
        catch (Exception error) when (error is IOException or InvalidOperationException or NotSupportedException)
        {
            Trace.TraceError("The link could not be put on the clipboard: {0}", error.Message);
        }
    }
}
