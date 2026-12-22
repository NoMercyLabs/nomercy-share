using System.Diagnostics;
using Avalonia;
using NoMercy.Share.Core;
using NoMercy.Share.Core.NativeHost;
using NoMercy.Share.Core.Settings;
using NoMercy.Share.Core.ShareFile;
using NoMercy.Share.Platform.Windows;
using Velopack;

namespace NoMercy.Share.App;

/// <summary>NoMercy Share: the floating bar.</summary>
public static class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        if (!OperatingSystem.IsWindows())
        {
            Console.Error.WriteLine(Strings.Get("unsupported.os"));
            return 2;
        }

        // First after the platform check: it handles the installer's own starts, and installs a downloaded update before the app opens.
        // Installing closes every running copy, so a second start, or the browser starting its host, must leave the update alone.
        VelopackApp
            .Build()
            .SetAutoApplyOnStartup(
                NativeHostArguments.Origin(args) is null && ShareFileArguments.Parse(args) is null && !SingleInstance.IsRunning(ShareDefaults.InstanceName())
            )
            .OnBeforeUninstallFastCallback(_ => Uninstall.RemoveWindowsEntries())
            .Run();

        if (NativeHostArguments.Origin(args) is { } origin)
        {
            return NativeHostMain.Run(origin);
        }

        // Another program asked for a link: no window, and no single-copy lock, so it runs beside a running Share.
        if (ShareFileArguments.Parse(args) is { } shareFile)
        {
            return ShareFileMain.Run(shareFile);
        }

        // One copy per user: a second start shows the running copy's bar and ends.
        using (SingleInstance instance = new(ShareDefaults.InstanceName()))
        {
            if (!instance.IsFirst)
            {
                instance.CallFirst();
                return 0;
            }

            bool hidden = args.Contains(ShareDefaults.BackgroundArgument, StringComparer.OrdinalIgnoreCase);
            Action<Action> listen = instance.Listen;
            AppBuilder.Configure(() => new App(hidden, listen)).UsePlatformDetect().StartWithClassicDesktopLifetime(args);
        }

        // The single-copy lock is free again, so the next copy can be the first one.
        if (App.UpdateToInstall is { } updater)
        {
            updater.InstallAfterExit();
        }
        else if (App.RestartWanted && Environment.ProcessPath is { } exe)
        {
            using Process? started = Process.Start(new ProcessStartInfo(exe) { UseShellExecute = false });
        }

        return 0;
    }

    // The previewers call this by name, so it stays public.
    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>().UsePlatformDetect();
}
