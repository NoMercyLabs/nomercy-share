using NoMercy.Share.Core.ShareFile;

namespace NoMercy.Share.Core.Tests;

public sealed class ShareFileReplyTests
{
    [Fact]
    public void ASuccessIsOneLineWithTheFourFieldsInOrder()
    {
        string line = ShareFileReply.Success("https://share.example.test/abc", "C:\\made up\\shot.png").ToJsonLine();

        Assert.Equal("""{"ok":true,"link":"https://share.example.test/abc","path":"C:\\made up\\shot.png","error":null}""", line);
    }

    [Fact]
    public void AFailureIsOneLineWithANullLinkAndThePlainReason()
    {
        string line = ShareFileReply.Failure("shot.png", "share.file.missing").ToJsonLine();

        Assert.Equal($$"""{"ok":false,"link":null,"path":"shot.png","error":"{{Strings.Get("share.file.missing")}}"}""", line);
        Assert.DoesNotContain('\n', line);
    }
}
