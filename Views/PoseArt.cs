using System;
using System.Windows.Media.Imaging;

namespace XinTiao
{
    internal enum Pose
    {
        Idle, Greet, Work, Heart, Reward, Rest,
        Shy, Peace, Butterfly, Blossom, Strawberry, Paw, Cheer, Dandelion, Bunny, Wish,
        Chase, Bloom,
        Watch, Seedling, Grade, Soda, Badminton, Taiyaki, Stand,
        PaperPlane, BubbleGum, ChalkCat, WalkReply, KiteReply, WakeReply
    }

    // Both the desktop and the offline reward reel use the packaged drawings.
    internal static class PoseArt
    {
        internal static BitmapSource Load(string name, string folder = "Characters", int decodeWidth = 0)
        {
            var image = new BitmapImage();
            image.BeginInit();
            if (decodeWidth > 0) image.DecodePixelWidth = decodeWidth;
            image.UriSource = new Uri("pack://application:,,,/XinTiao;component/Assets/" + folder + "/" + name + ".png");
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.EndInit();
            image.Freeze();
            return image;
        }

        internal static LayeredPose Create(string key, TapAct tap)
        {
            if (tap == null) return new LayeredPose(key, Load(key));
            return new LayeredPose(key, TapHair.Shade(key, Load(key, "Taps")), tap.Frame, tap.Eyes);
        }
    }
}
