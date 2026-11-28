using System.Diagnostics;
using NoMercy.Share.Core.Settings;

namespace NoMercy.Share.Core.Updates;

/// <summary>Looks for a newer version and downloads it. A downloaded version installs itself at the next start, so the user never has to act.</summary>
public sealed class UpdateFlow(IAppUpdater updater, UpdateSettings settings)
{
    private bool _checking;
    private string? _ready;

    /// <summary>Raised once for each downloaded version, with its number.</summary>
    public event EventHandler<string>? Ready;

    /// <summary>One look for a newer version. Never throws: without a network the next look tries again.</summary>
    public async Task CheckAsync(CancellationToken cancellationToken = default)
    {
        if (!settings.Enabled || !updater.IsInstalled || _checking)
        {
            return;
        }

        _checking = true;
        try
        {
            string? version = await updater.DownloadNewerAsync(cancellationToken);
            if (version is not null && version != _ready)
            {
                _ready = version;
                Ready?.Invoke(this, version);
            }
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            Trace.TraceWarning("Looking for an update failed: {0}", error.Message);
        }
        finally
        {
            _checking = false;
        }
    }
}
