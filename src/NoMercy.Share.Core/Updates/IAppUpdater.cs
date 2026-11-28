namespace NoMercy.Share.Core.Updates;

/// <summary>Gets newer versions of the app. The installer technology sits behind this.</summary>
public interface IAppUpdater
{
    /// <summary>False for a copy the installer did not put there, such as a build from source: it cannot update itself.</summary>
    bool IsInstalled { get; }

    /// <summary>Downloads a newer version when there is one. Its version number, or null when the app is up to date.</summary>
    Task<string?> DownloadNewerAsync(CancellationToken cancellationToken = default);

    /// <summary>Installs the downloaded version once this process has ended, then starts the app again.</summary>
    void InstallAfterExit();
}
