using NoMercy.Share.Core.Recent;
using NoMercy.Share.Core.Settings;
using NoMercy.Share.Core.ShareFile;
using NoMercy.Share.Core.Sharing;

namespace NoMercy.Share.Core.Tests;

public sealed class ShareFileRunnerTests : IDisposable
{
    private const string Secret = "made-up-secret-key-0000";

    private readonly string _folder = Path.Combine(Path.GetTempPath(), $"share-file-{Guid.NewGuid():N}");
    private readonly FakeUploader _uploader = new();
    private readonly FakeClipboard _clipboard = new();

    public ShareFileRunnerTests() => Directory.CreateDirectory(_folder);

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    private RecentLinks Recent => new(Path.Combine(_folder, "recent.json"), new RecentSettings());

    private ShareFileRunner Runner() => new(new ShareFlow(_uploader, _clipboard, new ExpirySettings(), new ClipboardSettings(), Recent), _clipboard);

    private string MadeUpFile(string name)
    {
        string path = Path.Combine(_folder, name);
        File.WriteAllBytes(path, [1, 2, 3, 4]);
        return path;
    }

    [Fact]
    public async Task AnUploadGivesTheLinkTheFilePathAndNoError()
    {
        string path = MadeUpFile("shot.png");

        ShareFileReply reply = await Runner().RunAsync(new ShareFileRequest(path, CopyLink: true));

        Assert.Equal(new ShareFileReply(true, "https://share.example.test/abc", path, null), reply);
        Assert.Equal(path, Assert.Single(_uploader.Uploads).File);
    }

    [Fact]
    public async Task TheLinkIsListedAsARecentLinkWithTheFileType()
    {
        await Runner().RunAsync(new ShareFileRequest(MadeUpFile("shot.png"), CopyLink: true));

        RecentLink recent = Assert.Single(Recent.Load());
        Assert.Equal("https://share.example.test/abc", recent.Url);
        Assert.Equal("image/png", recent.ContentType);
        Assert.Equal(RecentKind.Image, recent.Kind);
    }

    [Fact]
    public async Task AVideoIsUploadedAsItIsAndListedAsAVideo()
    {
        string path = MadeUpFile("clip.mp4");

        ShareFileReply reply = await Runner().RunAsync(new ShareFileRequest(path, CopyLink: true));

        Assert.True(reply.Ok);
        Assert.Equal(path, Assert.Single(_uploader.Uploads).File);
        RecentLink recent = Assert.Single(Recent.Load());
        Assert.Equal("video/mp4", recent.ContentType);
        Assert.Equal(RecentKind.Video, recent.Kind);
    }

    [Fact]
    public async Task AFileTypeThisAppDoesNotKnowIsStillUploaded()
    {
        ShareFileReply reply = await Runner().RunAsync(new ShareFileRequest(MadeUpFile("notes.xyz"), CopyLink: true));

        Assert.True(reply.Ok);
        Assert.Equal("application/octet-stream", Assert.Single(Recent.Load()).ContentType);
    }

    [Fact]
    public async Task TheLinkGoesOnTheClipboardByDefault()
    {
        await Runner().RunAsync(new ShareFileRequest(MadeUpFile("shot.png"), CopyLink: true));

        Assert.Equal(["https://share.example.test/abc"], _clipboard.Texts);
        Assert.Empty(_clipboard.Images);
    }

    [Fact]
    public async Task TheNoClipboardRequestLeavesTheClipboardAlone()
    {
        ShareFileReply reply = await Runner().RunAsync(new ShareFileRequest(MadeUpFile("shot.png"), CopyLink: false));

        Assert.True(reply.Ok);
        Assert.Empty(_clipboard.Texts);
        Assert.Empty(_clipboard.Images);
    }

    [Fact]
    public async Task AMissingFileFailsWithoutUploading()
    {
        string path = Path.Combine(_folder, "gone.png");

        ShareFileReply reply = await Runner().RunAsync(new ShareFileRequest(path, CopyLink: true));

        Assert.Equal(ShareFileReply.Failure(path, "share.file.missing"), reply);
        Assert.Empty(_uploader.Uploads);
    }

    [Fact]
    public async Task NoPathFailsWithoutUploading()
    {
        ShareFileReply reply = await Runner().RunAsync(new ShareFileRequest(string.Empty, CopyLink: true));

        Assert.Equal(ShareFileReply.Failure(string.Empty, "share.file.nopath"), reply);
        Assert.Empty(_uploader.Uploads);
    }

    [Fact]
    public async Task NoShareHostFailsWithoutUploadingOrTouchingTheClipboard()
    {
        _uploader.IsConfigured = false;
        string path = MadeUpFile("shot.png");

        ShareFileReply reply = await Runner().RunAsync(new ShareFileRequest(path, CopyLink: true));

        Assert.Equal(ShareFileReply.Failure(path, "share.file.nohost"), reply);
        Assert.Empty(_uploader.Uploads);
        Assert.Empty(_clipboard.Texts);
        Assert.Empty(_clipboard.Images);
    }

    [Fact]
    public async Task AFailedUploadGivesTheHostsReasonAndNothingElse()
    {
        _uploader.Throws = new ShareUploadException("The host said no.", new InvalidOperationException(Secret));
        string path = MadeUpFile("shot.png");

        ShareFileReply reply = await Runner().RunAsync(new ShareFileRequest(path, CopyLink: true));

        Assert.Equal(ShareFileReply.Failure(path, "share.file.upload", "The host said no."), reply);
        Assert.DoesNotContain(Secret, reply.ToJsonLine());
        Assert.Empty(Recent.Load());
        Assert.Empty(_clipboard.Texts);
    }

    [Fact]
    public async Task AnUnreadableFileGivesAPlainReason()
    {
        string path = MadeUpFile("shot.png");
        _uploader.Throws = new IOException("made up sharing violation");

        ShareFileReply reply = await Runner().RunAsync(new ShareFileRequest(path, CopyLink: true));

        Assert.Equal(ShareFileReply.Failure(path, "share.file.unreadable", "made up sharing violation"), reply);
    }

    [Fact]
    public async Task AClipboardThatFailsStillReturnsTheLink()
    {
        _clipboard.Throws = new IOException("made up clipboard busy");

        ShareFileReply reply = await Runner().RunAsync(new ShareFileRequest(MadeUpFile("shot.png"), CopyLink: true));

        Assert.True(reply.Ok);
        Assert.Equal("https://share.example.test/abc", reply.Link);
    }
}
