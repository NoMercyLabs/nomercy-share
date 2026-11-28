using NoMercy.Share.Core.Settings;
using NoMercy.Share.Core.Updates;
using Velopack;
using Velopack.Sources;

namespace NoMercy.Share.App;

/// <summary>Updates through Velopack, which also built the installer. It runs on every desktop it can package for.</summary>
public sealed class VelopackUpdater : IAppUpdater
{
    private const string GitHubPrefix = "https://github.com/";

    private readonly UpdateManager _manager;
    private VelopackAsset? _downloaded;

    public VelopackUpdater(UpdateSettings settings) =>
        _manager = settings.Source.StartsWith(GitHubPrefix, StringComparison.OrdinalIgnoreCase)
            ? new UpdateManager(new GithubSource(settings.Source, accessToken: null, prerelease: false))
            : new UpdateManager(settings.Source);

    public bool IsInstalled => _manager.IsInstalled;

    public async Task<string?> DownloadNewerAsync(CancellationToken cancellationToken = default)
    {
        if (await _manager.CheckForUpdatesAsync() is not { } newer)
        {
            return null;
        }

        await _manager.DownloadUpdatesAsync(newer, cancelToken: cancellationToken);
        _downloaded = newer.TargetFullRelease;
        return _downloaded.Version.ToString();
    }

    public void InstallAfterExit()
    {
        if (_downloaded is { } asset)
        {
            _manager.WaitExitThenApplyUpdates(asset, silent: true, restart: true);
        }
    }
}
