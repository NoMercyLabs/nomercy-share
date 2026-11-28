using System.Runtime.Versioning;
using Microsoft.Win32;
using NoMercy.Share.Platform.Windows;

namespace NoMercy.Share.Windows.Tests;

[SupportedOSPlatform("windows")]
public sealed class SignInStartTests : IDisposable
{
    private const string Exe = @"C:\Apps\Share\nomercy-share.exe";

    private readonly string _softwareKey = $@"Software\NoMercyShareTest\{Guid.NewGuid():N}";

    // Only this test's own key: the parent is shared, and deleting it can hit another test's key.
    public void Dispose() => Registry.CurrentUser.DeleteSubKeyTree(_softwareKey, throwOnMissingSubKey: false);

    private string? RunValue()
    {
        using RegistryKey? key = Registry.CurrentUser.OpenSubKey($@"{_softwareKey}\{SignInStart.RunKey}");
        return key?.GetValue(SignInStart.ValueName) as string;
    }

    [Fact]
    public void OnStartsTheAppHiddenAtSignIn()
    {
        Assert.True(new SignInStart(Exe, _softwareKey).Apply(true));

        Assert.Equal($"\"{Exe}\" --background", RunValue());
    }

    [Fact]
    public void ASecondApplyWithNothingChangedWritesNothing()
    {
        new SignInStart(Exe, _softwareKey).Apply(true);

        Assert.False(new SignInStart(Exe, _softwareKey).Apply(true));
    }

    [Fact]
    public void AMovedExeIsWrittenAgain()
    {
        new SignInStart(Exe, _softwareKey).Apply(true);

        Assert.True(new SignInStart(@"C:\Other\nomercy-share.exe", _softwareKey).Apply(true));
        Assert.Equal("\"C:\\Other\\nomercy-share.exe\" --background", RunValue());
    }

    [Fact]
    public void AnUninstallLeavesAnotherCopysEntryAndRemovesItsOwn()
    {
        new SignInStart(Exe, _softwareKey).Apply(true);
        string? before = RunValue();

        Assert.False(new SignInStart(@"C:\Other\nomercy-share.exe", _softwareKey).RemoveOwn());
        Assert.Equal(before, RunValue());
        Assert.True(new SignInStart(Exe, _softwareKey).RemoveOwn());
        Assert.Null(RunValue());
    }

    [Fact]
    public void OffRemovesTheEntry()
    {
        new SignInStart(Exe, _softwareKey).Apply(true);

        Assert.True(new SignInStart(Exe, _softwareKey).Apply(false));
        Assert.Null(RunValue());
        Assert.False(new SignInStart(Exe, _softwareKey).Apply(false));
    }
}
