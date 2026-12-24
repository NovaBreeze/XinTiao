using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Security.Cryptography;
using System.Windows.Media;
using System.Windows.Media.Imaging;

internal static class PackageChecks
{
    private static string Hash(byte[] data)
    {
        using (var sha = SHA256.Create()) return Convert.ToBase64String(sha.ComputeHash(data));
    }

    // Decode exactly as WPF does. Compare straight BGRA including fully transparent pixels.
    private static string Png(Stream stream)
    {
        var frames = BitmapDecoder.Create(stream, BitmapCreateOptions.PreservePixelFormat |
            BitmapCreateOptions.IgnoreImageCache, BitmapCacheOption.OnLoad).Frames;
        BitmapSource image = frames.Single();
        int w = image.PixelWidth, h = image.PixelHeight;
        string metadata = w + "x" + h + " " + image.Format + " " +
            image.DpiX.ToString("R") + " " + image.DpiY.ToString("R");
        if (image.Format != PixelFormats.Bgra32)
            image = new FormatConvertedBitmap(image, PixelFormats.Bgra32, null, 0);
        byte[] pixels = new byte[w*h*4];
        image.CopyPixels(pixels, w*4, 0);
        return metadata + " " + Hash(pixels);
    }

    private static Dictionary<string,string> Index(string path)
    {
        // Load separate byte arrays because both builds share one assembly identity.
        var assembly = Assembly.Load(File.ReadAllBytes(path));
        var result = new Dictionary<string,string>();
        using (var reader = new ResourceReader(assembly.GetManifestResourceStream("XinTiao.g.resources")))
        {
            var items = reader.GetEnumerator();
            while (items.MoveNext())
            {
                string key = (string)items.Key;
                using (var stream = (Stream)items.Value)
                {
                    if (key.EndsWith(".png")) result.Add(key, Png(stream));
                    else using (var bytes = new MemoryStream())
                    {
                        stream.CopyTo(bytes);
                        result.Add(key, Hash(bytes.ToArray()));
                    }
                }
            }
        }
        return result;
    }

    [STAThread]
    public static int Main(string[] args)
    {
        var normal = Index(args[0]);
        var packed = Index(args[1]);
        foreach (var key in normal.Keys.Union(packed.Keys))
        {
            if (!normal.ContainsKey(key) || !packed.ContainsKey(key) || normal[key] != packed[key])
            {
                Console.Error.WriteLine("Resource mismatch: " + key);
                return 1;
            }
        }
        int images = normal.Keys.Count(k => k.EndsWith(".png"));
        Console.WriteLine("Matched {0} resources, including {1} PNGs.", normal.Count, images);
        return images >= 224 && normal.Keys.Count(k => k.EndsWith(".ico")) >= 3 ? 0 : 1;
    }
}
