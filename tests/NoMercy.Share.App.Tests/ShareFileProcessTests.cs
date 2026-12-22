using System.Diagnostics;
using System.Runtime.Versioning;
using System.Text.Json;
using NoMercy.Share.Core.Settings;
using NoMercy.Share.Platform.Windows;

namespace NoMercy.Share.App.Tests;

public sealed class ShareFileProcessTests : IDisposable
{
    private readonly string _data = Path.Combine(Path.GetTempPath(), $"share-file-exe-{Guid.NewGuid():N}");

    public ShareFileProcessTests() => Directory.CreateDirectory(_data);

    public void Dispose() => Directory.Delete(_data, recursive: true);

    private static string Exe => Path.Combine(AppContext.BaseDirectory, "nomercy-share.exe");

    /// <summary>Runs the exe with a made-up data folder: no share host, so nothing can upload and no real setting is read.</summary>
    private (int ExitCode, string Output, bool Exited) Run(params string[] args) => RunWith([], args);

    private (int ExitCode, string Output, bool Exited) RunWith(Dictionary<string, string> environment, params string[] args)
    {
        ProcessStartInfo info = new(Exe)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };
        foreach (string arg in args)
        {
            info.ArgumentList.Add(arg);
        }

        info.Environment[SettingsFile.DataFolderVariable] = _data;
        foreach ((string name, string value) in environment)
        {
            info.Environment[name] = value;
        }

        using Process process = Process.Start(info)!;
        Task<string> output = process.StandardOutput.ReadToEndAsync();
        bool exited = process.WaitForExit(20000);
        if (!exited)
        {
            process.Kill();
        }

        return (exited ? process.ExitCode : -1, output.GetAwaiter().GetResult(), exited);
    }

    [Fact]
    public void WithNoShareHostTheExePrintsOneFailureLineAndExitsWithOne()
    {
        string file = Path.Combine(_data, "shot.png");
        File.WriteAllBytes(file, [1, 2, 3]);

        (int exitCode, string output, bool exited) = Run("--share", file, "--no-clipboard");

        Assert.True(exited);
        Assert.Equal(1, exitCode);
        string line = Assert.Single(output.Split('\n', StringSplitOptions.RemoveEmptyEntries));
        JsonElement reply = JsonDocument.Parse(line).RootElement;
        Assert.False(reply.GetProperty("ok").GetBoolean());
        Assert.Equal(JsonValueKind.Null, reply.GetProperty("link").ValueKind);
        Assert.Equal(file, reply.GetProperty("path").GetString());
        Assert.Contains("share host", reply.GetProperty("error").GetString());
    }

    [Fact]
    public void AMissingFileIsAFailureLineToo()
    {
        (int exitCode, string output, _) = Run("--share", Path.Combine(_data, "gone.png"));

        Assert.Equal(1, exitCode);
        Assert.Contains("does not exist", JsonDocument.Parse(output).RootElement.GetProperty("error").GetString());
    }

    [Fact]
    [SupportedOSPlatform("windows")]
    public void ItRunsBesideARunningShareThatHoldsTheSingleCopyLock()
    {
        // A lock name of its own: the test never meets a Share that runs on this PC, and the exe is told the same name.
        string lockName = $"NoMercyShareTest{Guid.NewGuid():N}";
        using SingleInstance running = new(lockName);
        Assert.True(running.IsFirst);

        (int exitCode, string output, bool exited) = RunWith(
            new Dictionary<string, string> { [ShareDefaults.SingleInstanceNameVariable] = lockName },
            "--share",
            Path.Combine(_data, "gone.png")
        );

        Assert.True(exited);
        Assert.Equal(1, exitCode);
        Assert.False(JsonDocument.Parse(output).RootElement.GetProperty("ok").GetBoolean());
    }
}
