using NoMercy.Share.Core.Settings;
using NoMercy.Share.Core.Updates;

namespace NoMercy.Share.Core.Tests;

public sealed class UpdateFlowTests
{
    [Theory]
    [InlineData(true, true, 1)]
    [InlineData(false, true, 0)]
    [InlineData(true, false, 0)]
    public async Task OnlyAnInstalledCopyWithUpdatesOnLooksForOne(bool enabled, bool installed, int looks)
    {
        FakeUpdater updater = new() { IsInstalled = installed, Newer = "1.1.0" };

        await new UpdateFlow(updater, new UpdateSettings { Enabled = enabled }).CheckAsync();

        Assert.Equal(looks, updater.Looks);
    }

    [Fact]
    public async Task ADownloadedVersionIsAnnouncedOnceAlsoWhenLaterLooksFindItAgain()
    {
        FakeUpdater updater = new() { Newer = "1.1.0" };
        UpdateFlow flow = new(updater, new UpdateSettings());
        List<string> told = [];
        flow.Ready += (_, version) => told.Add(version);

        await flow.CheckAsync();
        await flow.CheckAsync();
        updater.Newer = "1.2.0";
        await flow.CheckAsync();

        Assert.Equal(["1.1.0", "1.2.0"], told);
    }

    [Fact]
    public async Task AFailedLookSaysNothingAndTheNextOneStillWorks()
    {
        FakeUpdater updater = new() { Throws = new HttpRequestException("offline") };
        UpdateFlow flow = new(updater, new UpdateSettings());
        List<string> told = [];
        flow.Ready += (_, version) => told.Add(version);

        await flow.CheckAsync();
        updater.Throws = null;
        updater.Newer = "1.1.0";
        await flow.CheckAsync();

        Assert.Equal(["1.1.0"], told);
    }

    private sealed class FakeUpdater : IAppUpdater
    {
        public bool IsInstalled { get; set; } = true;

        public string? Newer { get; set; }

        public Exception? Throws { get; set; }

        public int Looks { get; private set; }

        public Task<string?> DownloadNewerAsync(CancellationToken cancellationToken = default)
        {
            Looks++;
            return Throws is null ? Task.FromResult(Newer) : Task.FromException<string?>(Throws);
        }

        public void InstallAfterExit()
        {
        }
    }
}
