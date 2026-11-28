using NoMercy.Share.Core.Capture;
using NoMercy.Share.Core.Settings;

namespace NoMercy.Share.Core.Bar;

/// <summary>Remembers what the user started last, in the settings file.</summary>
public sealed class LastActionStore(SettingsFile file)
{
    public LastAction Load() => file.Load().Bar.LastAction;

    /// <summary>What was recorded last, or null when nothing was.</summary>
    public CaptureKind? LoadRecordSource()
    {
        BarSettings bar = file.Load().Bar;
        // A settings file from before the target was kept apart only knows it while the recording is the last action.
        return bar.LastRecordSource ?? (bar.LastAction.Task == LastActionTask.Recording ? bar.LastAction.Source : null);
    }

    public void Save(LastAction action)
    {
        ShareSettings settings = file.Load();
        CaptureKind? recorded = action.Task == LastActionTask.Recording ? action.Source : settings.Bar.LastRecordSource;
        if (recorded is null && settings.Bar.LastAction.Task == LastActionTask.Recording)
        {
            recorded = settings.Bar.LastAction.Source;
        }

        file.Save(settings with { Bar = settings.Bar with { LastAction = action, LastRecordSource = recorded } });
    }
}
