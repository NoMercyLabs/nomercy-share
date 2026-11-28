using System.Buffers.Binary;
using Avalonia.Platform;

namespace NoMercy.Share.App.Tests;

/// <summary>Brave's download list drew a plain program icon when every size in the app icon was stored as PNG.</summary>
public sealed class AppIconTests
{
    private const int BitmapHeaderBytes = 40;

    [Fact]
    public void OnlyTheLargestSizeOfTheAppIconIsStoredAsPng() => HeadlessApp.Run(() =>
    {
        using Stream asset = AssetLoader.Open(new Uri("avares://nomercy-share/Assets/brand/nomercy-share.ico"));
        using MemoryStream copy = new();
        asset.CopyTo(copy);
        byte[] icon = copy.ToArray();

        List<string> stored = [];
        for (int index = 0; index < BinaryPrimitives.ReadUInt16LittleEndian(icon.AsSpan(4)); index++)
        {
            ReadOnlySpan<byte> entry = icon.AsSpan(6 + index * 16, 16);
            int size = entry[0] == 0 ? 256 : entry[0];
            ReadOnlySpan<byte> picture = icon.AsSpan(BinaryPrimitives.ReadInt32LittleEndian(entry[12..]));
            string kind = BinaryPrimitives.ReadInt32LittleEndian(picture) == BitmapHeaderBytes ? "bitmap" : "png";
            stored.Add($"{size} {kind}");
        }

        Assert.Equal(
            ["16 bitmap", "20 bitmap", "24 bitmap", "32 bitmap", "40 bitmap", "48 bitmap", "64 bitmap", "128 bitmap", "256 png"],
            stored);
    });
}
