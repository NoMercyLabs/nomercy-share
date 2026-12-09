using System.Buffers.Binary;
using System.Runtime.InteropServices;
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
        File.WriteAllBytes(Path.Combine(folder, "nomercy-share.ico"), Icon([.. IconSizes.Select(size => (size, IconPicture(size)))]));
        File.WriteAllBytes(Path.Combine(folder, "installer-splash.png"), Png(Splash(), 620, 300));
        File.WriteAllBytes(Path.Combine(folder, "icon-preview.png"), Png(Tile(256), 256, 256));
    }

    /// <summary>The same icon in the sizes a browser extension names in its manifest.</summary>
    public static void WriteExtensionIcons(string folder)
    {
        Directory.CreateDirectory(folder);
        foreach (int size in (int[])[16, 32, 48, 128])
        {
            File.WriteAllBytes(Path.Combine(folder, $"icon-{size}.png"), Png(Tile(size), size, size));
        }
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
        using RenderTargetBitmap bitmap = Render(control, width, height);
        using MemoryStream stream = new();
        bitmap.Save(stream);
        return stream.ToArray();
    }

    private static RenderTargetBitmap Render(Control control, int width, int height)
    {
        // The mark is a user control: it only gets its content once a window holds it.
        Window window = new() { Content = control, Background = Brushes.Transparent };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        control.Measure(new Size(width, height));
        control.Arrange(new Rect(0, 0, width, height));
        RenderTargetBitmap bitmap = new(new PixelSize(width, height));
        bitmap.Render(control);
        window.Close();
        return bitmap;
    }

    /// <summary>PNG for the 256 size only: with PNG in every size, Brave drew a plain program icon.</summary>
    private static byte[] IconPicture(int size) => size == 256 ? Png(Tile(size), size, size) : IconBitmap(size);

    /// <summary>A bitmap header, the 32 bit pixels from the bottom row up, then an empty one bit mask.</summary>
    private static byte[] IconBitmap(int size)
    {
        const int headerBytes = 40;
        int stride = size * 4;
        byte[] pixels = new byte[stride * size];
        using (RenderTargetBitmap bitmap = Render(Tile(size), size, size))
        {
            GCHandle pinned = GCHandle.Alloc(pixels, GCHandleType.Pinned);
            try
            {
                bitmap.CopyPixels(new PixelRect(0, 0, size, size), pinned.AddrOfPinnedObject(), pixels.Length, stride);
            }
            finally
            {
                pinned.Free();
            }
        }

        // The mask rows are padded to 4 bytes. All zero: the alpha channel says what shows.
        int maskBytes = (size + 31) / 32 * 4 * size;
        byte[] picture = new byte[headerBytes + pixels.Length + maskBytes];
        BinaryPrimitives.WriteInt32LittleEndian(picture, headerBytes);
        BinaryPrimitives.WriteInt32LittleEndian(picture.AsSpan(4), size);
        BinaryPrimitives.WriteInt32LittleEndian(picture.AsSpan(8), size * 2); // pixels and mask together
        BinaryPrimitives.WriteUInt16LittleEndian(picture.AsSpan(12), 1);
        BinaryPrimitives.WriteUInt16LittleEndian(picture.AsSpan(14), 32);

        for (int row = 0; row < size; row++)
        {
            Span<byte> line = picture.AsSpan(headerBytes + (size - 1 - row) * stride, stride);
            pixels.AsSpan(row * stride, stride).CopyTo(line);
            for (int at = 0; at < stride; at += 4)
                Unpremultiply(line.Slice(at, 4));
        }

        return picture;
    }

    /// <summary>The renderer multiplies each colour by its alpha; an icon bitmap stores the plain colour.</summary>
    private static void Unpremultiply(Span<byte> pixel)
    {
        int alpha = pixel[3];
        if (alpha is 0 or 255)
            return;
        for (int channel = 0; channel < 3; channel++)
            pixel[channel] = (byte)Math.Min(255, (pixel[channel] * 255 + alpha / 2) / alpha);
    }

    /// <summary>An .ico file: a 6 byte header, one 16 byte entry per size, then the pictures.</summary>
    private static byte[] Icon(IReadOnlyList<(int Size, byte[] Data)> pictures)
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
            BinaryPrimitives.WriteInt32LittleEndian(entry[8..], pictures[index].Data.Length);
            BinaryPrimitives.WriteInt32LittleEndian(entry[12..], offset);
            offset += pictures[index].Data.Length;
        }

        return [.. head, .. pictures.SelectMany(picture => picture.Data)];
    }
}
