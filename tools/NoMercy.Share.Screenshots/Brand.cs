using System.Buffers.Binary;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using NoMercy.Share.App;

namespace NoMercy.Share.Screenshots;

/// <summary>The app icon and the installer picture, drawn from the same NoMercy mark the bar shows.</summary>
public static class Brand
{
    private static readonly int[] IconSizes = [16, 20, 24, 32, 40, 48, 64, 128, 256];

    private static readonly IBrush Surface = new SolidColorBrush(Color.Parse("#171717"));

    public static void Write(string folder)
    {
        Directory.CreateDirectory(folder);
        File.WriteAllBytes(Path.Combine(folder, "nomercy-share.ico"), Icon([.. IconSizes.Select(size => (size, Png(Tile(size), size, size)))]));
        File.WriteAllBytes(Path.Combine(folder, "installer-splash.png"), Png(Splash(), 620, 300));
        File.WriteAllBytes(Path.Combine(folder, "icon-preview.png"), Png(Tile(256), 256, 256));
    }

    private static NoMercyMark Mark(double size)
    {
        NoMercyMark mark = new() { Width = size, Height = size };
        // The bar tints the mark softly; on its own dark tile it is white.
        mark.Resources["Nm-Text-Muted-Brush"] = Brushes.White;
        return mark;
    }

    private static Border Tile(int size) => new()
    {
        Width = size,
        Height = size,
        Background = Surface,
        CornerRadius = new CornerRadius(size * 0.22),
        Child = Mark(size * 0.66)
    };

    private static Border Splash()
    {
        StackPanel row = new()
        {
            Orientation = Orientation.Horizontal,
            Spacing = 28,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        row.Children.Add(Mark(96));
        StackPanel words = new() { VerticalAlignment = VerticalAlignment.Center, Spacing = 6 };
        words.Children.Add(new TextBlock { Text = "NoMercy Share", Foreground = Brushes.White, FontSize = 38, FontWeight = FontWeight.SemiBold });
        words.Children.Add(new TextBlock { Text = "by NoMercy Labs", Foreground = new SolidColorBrush(Color.Parse("#A3A3A3")), FontSize = 17 });
        row.Children.Add(words);
        return new Border { Width = 620, Height = 300, Background = Surface, Child = row };
    }

    private static byte[] Png(Control control, int width, int height)
    {
        // The mark is a user control: it only gets its content once a window holds it.
        Window window = new() { Content = control, Background = Brushes.Transparent };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        control.Measure(new Size(width, height));
        control.Arrange(new Rect(0, 0, width, height));
        using RenderTargetBitmap bitmap = new(new PixelSize(width, height));
        bitmap.Render(control);
        using MemoryStream stream = new();
        bitmap.Save(stream);
        window.Close();
        return stream.ToArray();
    }

    /// <summary>An .ico whose entries are PNG pictures: a 6 byte header, one 16 byte entry per size, then the pictures.</summary>
    private static byte[] Icon(IReadOnlyList<(int Size, byte[] Png)> pictures)
    {
        byte[] head = new byte[6 + pictures.Count * 16];
        BinaryPrimitives.WriteUInt16LittleEndian(head.AsSpan(2), 1);
        BinaryPrimitives.WriteUInt16LittleEndian(head.AsSpan(4), (ushort)pictures.Count);
        int offset = head.Length;
        for (int index = 0; index < pictures.Count; index++)
        {
            Span<byte> entry = head.AsSpan(6 + index * 16, 16);
            entry[0] = entry[1] = (byte)(pictures[index].Size % 256); // 0 means 256
            BinaryPrimitives.WriteUInt16LittleEndian(entry[4..], 1);
            BinaryPrimitives.WriteUInt16LittleEndian(entry[6..], 32);
            BinaryPrimitives.WriteInt32LittleEndian(entry[8..], pictures[index].Png.Length);
            BinaryPrimitives.WriteInt32LittleEndian(entry[12..], offset);
            offset += pictures[index].Png.Length;
        }

        return [.. head, .. pictures.SelectMany(picture => picture.Png)];
    }
}
