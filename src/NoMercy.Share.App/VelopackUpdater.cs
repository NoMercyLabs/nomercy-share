using NoMercy.Share.Core.Settings;
using NoMercy.Share.Core.Updates;
using Velopack;

namespace NoMercy.Share.App;

/// <summary>Updates through Velopack, which also built the installer. It runs on every desktop it can package for.</summary>
public sealed class VelopackUpdater(UpdateSettings settings) : IAppUpdater
{
    private readonly UpdateManager _manager = new(UpdateFeed.Address(settings.Source));
    private VelopackAsset? _downloaded;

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
