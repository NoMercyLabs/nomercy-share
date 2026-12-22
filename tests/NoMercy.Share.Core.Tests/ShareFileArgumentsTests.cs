using NoMercy.Share.Core.Settings;
using NoMercy.Share.Core.ShareFile;

namespace NoMercy.Share.Core.Tests;

public sealed class ShareFileArgumentsTests
{
    [Fact]
    public void AStartWithNoShareArgumentIsNotAShareStart()
    {
        Assert.Null(ShareFileArguments.Parse([ShareDefaults.BackgroundArgument]));
        Assert.Null(ShareFileArguments.Parse([]));
    }

    [Fact]
    public void TheShareArgumentCarriesTheFilePathAndCopiesTheLink()
    {
        ShareFileRequest? request = ShareFileArguments.Parse([ShareDefaults.ShareArgument, "C:\\made up\\shot.png"]);

        Assert.Equal(new ShareFileRequest("C:\\made up\\shot.png", CopyLink: true), request);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TheNoClipboardArgumentTurnsTheCopyOffInEitherOrder(bool first)
    {
        string[] args = first
            ? [ShareDefaults.NoClipboardArgument, ShareDefaults.ShareArgument, "shot.png"]
            : [ShareDefaults.ShareArgument, "shot.png", ShareDefaults.NoClipboardArgument];

        Assert.Equal(new ShareFileRequest("shot.png", CopyLink: false), ShareFileArguments.Parse(args));
    }

    [Fact]
    public void TheShareArgumentWithNoPathGivesAnEmptyPath()
    {
        Assert.Equal(new ShareFileRequest(string.Empty, CopyLink: true), ShareFileArguments.Parse(["--SHARE"]));
    }
}
