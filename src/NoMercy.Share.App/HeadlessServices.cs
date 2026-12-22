using Microsoft.Extensions.DependencyInjection;
using NoMercy.Share.Core;
using NoMercy.Share.Core.Settings;
using NoMercy.Share.Core.Sharing;
using NoMercy.Share.Platform.Windows;
using NoMercy.Share.Storage.Discord;
using NoMercy.Share.Storage.S3;

namespace NoMercy.Share.App;

/// <summary>The services a start with no window needs: the user's settings and credential, and the storage hosts.</summary>
internal sealed class HeadlessServices : IDisposable
{
    private readonly ServiceProvider _provider;

    public HeadlessServices()
    {
        Settings = new SettingsFile(SettingsFile.DefaultPath()).Load();
        ServiceCollection services = new();
        services.AddSingleton(new LiveSettings(Settings));
        services.AddSingleton<ICredentialStore, WindowsCredentialStore>();
        services.AddS3Storage();
        services.AddDiscordStorage();
        _provider = services.BuildServiceProvider();
    }

    public ShareSettings Settings { get; }

    /// <summary>The uploader for the storage the settings name. Throws when the provider is unknown.</summary>
    public IShareUploader Uploader() => ShareUploaderSelector.Select(_provider.GetServices<IShareUploader>(), Settings.Storage);

    public void Dispose() => _provider.Dispose();
}
