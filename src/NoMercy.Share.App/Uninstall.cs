using System.Diagnostics;
using System.Runtime.Versioning;
using System.Security;
using NoMercy.Share.Core.NativeHost;
using NoMercy.Share.Core.Settings;
using NoMercy.Share.Platform.Windows;

namespace NoMercy.Share.App;

/// <summary>What an uninstall takes away besides the files: the start at sign-in and the browser registration. Settings and captures stay.</summary>
public static class Uninstall
{
    public static void RemoveWindowsEntries()
    {
        if (!OperatingSystem.IsWindows() || Environment.ProcessPath is not { } exe)
        {
            return;
        }

        Remove(exe);
    }

    [SupportedOSPlatform("windows")]
    private static void Remove(string exe)
    {
        try
        {
            new SignInStart(exe).RemoveOwn();
            new NativeHostRegistration(Path.GetDirectoryName(SettingsFile.DefaultPath())!, exe, new NativeHostSettings()).Unregister();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or SecurityException)
        {
            Trace.TraceError("The Windows entries could not be removed: {0}", error.Message);
        }
    }
}
