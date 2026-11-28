using System.Text.Json.Serialization;
using NoMercy.Share.Core.NativeHost;

namespace NoMercy.Share.Core.Settings;

/// <summary>Where the bar was last seen, in screen pixels.</summary>
public sealed record BarPosition(double X, double Y);

public sealed record BarSettings
{
    public BarPosition? Position { get; init; }

    /// <summary>What the bar hotkey starts again.</summary>
    public Bar.LastAction LastAction { get; init; } = new();

    /// <summary>What was recorded last, kept apart so a later screenshot does not forget it. Null before the first recording.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<Capture.CaptureKind>))]
    public Capture.CaptureKind? LastRecordSource { get; init; }

    public int NoticeSeconds { get; init; } = ShareDefaults.NoticeSeconds;

    public double FirstOpenTopMargin { get; init; } = ShareDefaults.FirstOpenTopMargin;

    /// <summary>Start hidden at sign-in, so the hotkeys always work; starting the app again shows the bar.</summary>
    public bool StartAtSignIn { get; init; } = ShareDefaults.StartAtSignIn;

    /// <summary>Shows the bar in screenshots and recordings. A window screenshot holds only that window.</summary>
    public bool ShowInCaptures { get; init; } = ShareDefaults.ShowBarInCaptures;
}

/// <summary>How an installed copy keeps itself up to date.</summary>
public sealed record UpdateSettings
{
    public bool Enabled { get; init; } = ShareDefaults.UpdatesEnabled;

    /// <summary>The hours between two looks for a newer version; it also looks at each start.</summary>
    public int CheckHours { get; init; } = ShareDefaults.UpdateCheckHours;

    /// <summary>Where releases come from: a GitHub repository address, or a folder or web address that holds packed releases.</summary>
    public string Source { get; init; } = ShareDefaults.UpdateSource;
}

/// <summary>Everything the user can set, as one file.</summary>
public sealed record ShareSettings
{
    public StorageSettings Storage { get; init; } = new();

    public ExpirySettings Expiry { get; init; } = new();

    public ClipboardSettings Clipboard { get; init; } = new();

    public DiscordSettings Discord { get; init; } = new();

    public BarSettings Bar { get; init; } = new();

    public UpdateSettings Updates { get; init; } = new();

    public CaptureSettings Capture { get; init; } = new();

    public RecordingSettings Recording { get; init; } = new();

    public HotkeySettings Hotkeys { get; init; } = new();

    public RecentSettings Recent { get; init; } = new();

    public WebCaptureSettings WebCapture { get; init; } = new();

    public NativeHostSettings NativeHost { get; init; } = new();

    /// <summary>The recording limits in force. With Discord as the provider the size cap is the smaller of its own and Discord's.</summary>
    public RecordingSettings EffectiveRecording() =>
        string.Equals(Storage.Provider, DiscordSettings.ProviderName, StringComparison.OrdinalIgnoreCase)
            ? Recording with { MaxSizeMegabytes = Math.Min(Recording.MaxSizeMegabytes, Discord.MaxUploadMegabytes) }
            : Recording;
}
