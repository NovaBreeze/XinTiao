using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace XinTiao
{
    internal sealed class TapAct : IPoseEffect
    {
        // Resume starts the return cut 118 ms before the end of the 2.4 s clip.
        internal const int Duration = 2282;
        internal readonly string Line;
        internal readonly Rect Frame;
        internal readonly Point Eyes;
        private readonly double _energy;
        private readonly Action<DrawingContext, double> _paint;

        // Frame refers to the equivalent standing pose in source pixels. A common
        // foot anchor keeps height consistent across the two different sheets.
        private TapAct(string line, double energy, Rect frame, Point eyes, Action<DrawingContext, double> paint)
        {
            Line = line;
            _energy = energy;
            Frame = frame;
            Eyes = eyes;
            _paint = paint;
        }

        private static readonly Dictionary<Pose, TapAct> Reactions = new Dictionary<Pose, TapAct>
        {
            { Pose.Shy, new TapAct("嘿，被你发现啦！", .67, new Rect(-10,5,384,496), new Point(185,174), TapEffects.Shy) },
            { Pose.Peace, new TapAct("耶！一起拍张照吧。", .81, new Rect(-11,5,384,496), new Point(176,166), TapEffects.Peace) },
            { Pose.Butterfly, new TapAct("轻一点，别吓跑它。", .54, new Rect(-17,5,384,496), new Point(165,176), TapEffects.Butterfly) },
            { Pose.Blossom, new TapAct("花花都送给你！", 1, new Rect(-16,5,384,496), new Point(183,160), TapEffects.Blossom) },
            { Pose.Strawberry, new TapAct("最甜的这颗，留给你！", .72, new Rect(30,6,430,536), new Point(250,190), TapEffects.Strawberry) },
            { Pose.Paw, new TapAct("喵，碰个爪！", .90, new Rect(3,6,430,536), new Point(225,178), TapEffects.Paw) },
            { Pose.Cheer, new TapAct("加油呀，我给你撑腰！", .97, new Rect(-13,6,430,536), new Point(197,180), TapEffects.Cheer) },
            { Pose.Dandelion, new TapAct("呼——让愿望飞远一点。", .42, new Rect(26,30,430,536), new Point(230,190), TapEffects.Dandelion) },
            { Pose.Bunny, new TapAct("兔兔说，也想抱抱你。", .32, new Rect(-1,30,430,536), new Point(214,194), TapEffects.Bunny) },
            { Pose.Wish, new TapAct("许个愿吧，星星听着呢。", .79, new Rect(-13,30,430,536), new Point(216,187), TapEffects.Wish) }
        };

        internal static TapAct For(Pose pose)
        {
            TapAct act;
            return Reactions.TryGetValue(pose, out act) ? act : null;
        }

        private static double Tween(double t, double a, double b)
        {
            if (t <= a) return 0;
            if (t >= b) return 1;
            return .5 - .5 * Math.Cos(Math.PI * (t - a) / (b - a));
        }

        public Matrix Motion(double t)
        {
            return Settle(t, Frame, _energy);
        }

        internal static Matrix Settle(double t, Rect frame, double energy)
        {
            if (t >= .57) return Matrix.Identity;
            double lift = 19 * (Tween(t,.08,.23) - Tween(t,.23,.39)) + 3 * (Tween(t,.39,.475) - Tween(t,.475,.57));
            double angle = -1.95 * Tween(t,0,.19) + 2.93 * Tween(t,.19,.35) - .98 * Tween(t,.35,.54);
            double scale = 1 + energy * (-.011 * Tween(t,0,.08) + .018 * Tween(t,.08,.21) - .007 * Tween(t,.21,.385));
            double x = frame.X + frame.Width / 2, y = frame.Bottom - 15;
            var matrix = Matrix.Identity;
            matrix.ScaleAt(scale, scale, x, y);
            matrix.RotateAt(angle * energy, x, y);
            matrix.Translate(0, -lift * energy);
            return matrix;
        }

        public void Paint(DrawingContext dc, double age)
        {
            if (age < 2.23) _paint(dc, age);
        }
    }
}
