using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using XinTiao;

internal static class MotionChecks
{
    private static LayeredPose Load(string name)
    {
        var source = new BitmapImage(new Uri(Path.GetFullPath(Path.Combine("Assets", "Characters", name + ".png"))));
        source.Freeze();
        return new LayeredPose(name, source);
    }

    private static int[] Frame(LayeredPose pose, double clock, double age)
    {
        var visual = new DrawingVisual();
        using (var dc = visual.RenderOpen()) pose.Paint(dc, clock, age, 0, 0);
        int width = pose.Art.PixelWidth, height = pose.Art.PixelHeight;
        var image = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
        image.Render(visual);
        int[] pixels = new int[width * height];
        image.CopyPixels(pixels, width * 4, 0);
        return pixels;
    }

    private static void CheckRegion(LayeredPose pose, int[] first, int[] second, int x, int y, int w, int h, bool moving, string label)
    {
        int differences = 0;
        for (int j = y; j < y + h; j++)
            for (int i = x; i < x + w; i++)
            {
                int index = j * pose.Art.PixelWidth + i;
                if (first[index] != second[index]) differences++;
            }
        if (moving ? differences < 180 : differences > 0)
            throw new Exception(pose.Key + " " + label + " changed pixels " + differences);
        Console.WriteLine("PASS " + pose.Key + " " + label);
    }

    [STAThread]
    private static int Main()
    {
        try { Run(); return 0; }
        catch (Exception e) { Console.Error.WriteLine(e.Message); return 1; }
    }

    private static void Run()
    {
        foreach (var dress in new[] { "Red", "White" })
        {
            var idle = Load(dress + "-Idle");
            var a = Frame(idle, .81, .58);
            var b = Frame(idle, 2.42, .58);
            CheckRegion(idle, a, b, 15, 458, 114, 158, true, "left curl swings");
            CheckRegion(idle, a, b, 503, 458, 104, 158, true, "right curl swings");
            CheckRegion(idle, a, b, 102, 666, 401, 94, true, "skirt moves");
            CheckRegion(idle, a, b, 186, 215, 238, 206, false, "face stays anchored");
            CheckRegion(idle, a, b, 187, 824, 229, 84, false, "feet stay anchored");

            var greet = Load(dress + "-Greet");
            a = Frame(greet, .5, .37);
            b = Frame(greet, .5, .67);
            CheckRegion(greet, a, b, dress == "Red" ? 40 : 371, 262, 100, 140, true, "arm articulates");
            CheckRegion(greet, a, b, 190, 122, 130, 175, false, "wave leaves face unchanged");
        }
        foreach (var name in new[] { "White-Work", "White-Reward" })
        {
            var book = Load(name);
            var a = Frame(book, 1, 0);
            var b = Frame(book, 1, 1.28);
            var c = Frame(book, 1, 1.63);
            CheckRegion(book, a, b, 246, 355, 88, 69, true, "sheet lifts on right");
            CheckRegion(book, a, c, 147, 355, 86, 69, true, "sheet rolls to left");
            CheckRegion(book, a, c, 150, 450, 170, 58, false, "cover remains in front");
            CheckRegion(book, a, Frame(book, 1, 2.15), 88, 280, 300, 224, false, "page settles");
        }
    }
}
