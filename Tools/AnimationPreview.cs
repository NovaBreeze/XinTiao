using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using XinTiao;

// Offline pose reel. The live desktop and this preview share the same drawing code.
internal static class AnimationPreview
{
    private const int Width = 708, Height = 308, Frames = 124;
    private static readonly Dictionary<string, LayeredPose> Poses = new Dictionary<string, LayeredPose>();
    private static readonly byte[] Lookup = new byte[64*64*64];

    private static BitmapImage Load(string name)
    {
        var image = new BitmapImage(new Uri(Path.GetFullPath("Assets/Characters/" + name + ".png")));
        image.Freeze();
        return image;
    }

    private static LayeredPose Pose(string name)
    {
        if (!Poses.ContainsKey(name)) Poses[name] = new LayeredPose(name, Load(name));
        return Poses[name];
    }

    private static void Draw(DrawingContext dc, double t, int slot, string[] sequence, double[] starts)
    {
        int index = 0;
        while (index + 1 < starts.Length && starts[index + 1] <= t) index++;
        double age = t - starts[index];
        int before = (index + sequence.Length - 1) % sequence.Length;
        var target = Pose(sequence[index]);
        var previous = index == 0 || age >= .32 ? null : Pose(sequence[before]);
        double x = 118 + slot * 236;
        double phase = t + slot * 1.51;
        double h = 256 + 1.72 * Math.Sin(phase * 2.02);
        dc.PushTransform(new TranslateTransform(x - 108, 282 - h));
        PetFigure.Draw(dc, new Size(216, h), target, previous, phase, age, t - starts[before], 0, 0);
        dc.Pop();
    }

    private static RenderTargetBitmap Render(int frame)
    {
        double t = ((frame + 26) % Frames) / 20.0;
        var visual = new DrawingVisual();
        RenderOptions.SetBitmapScalingMode(visual, BitmapScalingMode.HighQuality);
        using (var dc = visual.RenderOpen())
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(253, 235, 217)), null, new Rect(0, 0, Width, Height));
            for (int i = 0; i < 3; i++)
                dc.DrawEllipse(new RadialGradientBrush(Color.FromArgb(39, 132, 72, 36), Color.FromArgb(0, 132, 72, 36)), null, new Point(118 + i * 236, 282), 73, 9);
            Draw(dc, t, 0, new[] {"Red-Idle","Red-Greet","Red-Idle","Red-Heart","Red-Idle"}, new[] {0, .27, 2.55, 3.37, 5.31});
            Draw(dc, t, 1, new[] {"White-Idle","Red-Idle","White-Idle"}, new[] {0, 1.93, 4.65});
            Draw(dc, t, 2, new[] {"White-Work","White-Greet","White-Work"}, new[] {0, 2.69, 5.48});
        }
        var image = new RenderTargetBitmap(Width, Height, 96, 96, PixelFormats.Pbgra32);
        image.Render(visual);
        image.Freeze();
        return image;
    }

    internal static void WriteFrame(Stream output, int frame, BitmapPalette palette, byte[] last, BitmapSource image)
    {
        // Map to one stable palette. No error diffusion in the stationary backdrop.
        int width=image.PixelWidth, height=image.PixelHeight;
        var pixels = new int[width * height];
        image.CopyPixels(pixels, width * 4, 0);
        var indices = new byte[pixels.Length];
        for (int i = 0; i < pixels.Length; i++)
        {
            int c = pixels[i];
            int r = (c >> 16) & 255, g = (c >> 8) & 255, b = c & 255;
            int cell = (r >> 2) * 4096 + (g >> 2) * 64 + (b >> 2);
            if (Lookup[cell] == 0)
            {
                int best = int.MaxValue;
                for (int k = 1; k < palette.Colors.Count; k++)
                {
                    Color entry = palette.Colors[k];
                    int dr = r - entry.R, dg = g - entry.G, db = b - entry.B;
                    int diff = dr*dr + dg*dg + db*db;
                    if (diff < best) { Lookup[cell] = (byte)k; best = diff; }
                }
            }
            if (last[i] != Lookup[cell]) indices[i] = last[i] = Lookup[cell];
        }
        var indexed = BitmapSource.Create(width, height, 96, 96, PixelFormats.Indexed8, palette, indices, width);
        var encoder = new GifBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(indexed));
        using (var stream = new MemoryStream())
        {
            encoder.Save(stream);
            var bytes = stream.ToArray();
            int start = 13 + ((bytes[10] & 128) != 0 ? 6 << (bytes[10] & 7) : 0);
            if (bytes[start] != 0x2c) throw new InvalidDataException("Missing image descriptor");
            if (frame == 0)
            {
                output.Write(bytes, 0, start);
                var loop = new byte[] { 0x21,0xff,11,78,69,84,83,67,65,80,69,50,46,48,3,1,0,0,0 };
                output.Write(loop, 0, loop.Length);
            }
            // WIC drops per-frame metadata on some Windows releases. Set 50 ms,
            // leave the previous cel in place and skip unchanged pixels (index 0).
            var control = new byte[] { 0x21,0xf9,4,5,5,0,0,0 };
            output.Write(control, 0, control.Length);
            output.Write(bytes, start, bytes.Length - start - 1);
        }
    }

    [STAThread]
    private static int Main()
    {
        try
        {
            string folder = Directory.CreateDirectory("designs/第二阶段").FullName;
            var colors = new List<Color> { Colors.Magenta, Color.FromRgb(253,235,217) };
            colors.AddRange(new BitmapPalette(Render(57), 254).Colors);
            var palette = new BitmapPalette(colors);
            using (var output = File.Create(Path.Combine(folder, "动作预览.gif")))
            {
                var last = new byte[Width * Height];
                for (int i = 0; i < Frames; i++) WriteFrame(output, i, palette, last, Render(i));
                output.WriteByte(0x3b);
            }
            return 0;
        }
        catch (Exception e) { Console.Error.WriteLine(e.Message); return 1; }
    }
}
