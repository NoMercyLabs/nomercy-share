using NoMercy.Share.Core.Settings;
using NoMercy.Share.Core.Updates;

namespace NoMercy.Share.Core.Tests;

/// <summary>GitHub's API gives one address 60 anonymous requests an hour; release files have no such limit.</summary>
public sealed class UpdateFeedTests
{
    [Theory]
    [InlineData("https://github.com/example-org/example-app")]
    [InlineData("https://github.com/example-org/example-app/")]
    public void AGitHubRepositoryIsReadFromTheFilesOfItsLatestRelease(string source) =>
        Assert.Equal("https://github.com/example-org/example-app/releases/latest/download", UpdateFeed.Address(source));

    [Theory]
    [InlineData("https://updates.example.com/share")]
    [InlineData(@"D:\releases")]
    public void AnyOtherSourceIsReadAsItIsWritten(string source) => Assert.Equal(source, UpdateFeed.Address(source));

    [Fact]
    public void TheDefaultSourceNeverAsksTheApi() =>
        Assert.EndsWith("/releases/latest/download", UpdateFeed.Address(new UpdateSettings().Source));
}
