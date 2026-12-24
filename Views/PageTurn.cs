using System;
using System.Windows;
using System.Windows.Media;

namespace XinTiao
{
    // A curled sheet projected into the opening above the two painted book covers.
    internal sealed class PageTurn
    {
        internal const double Period = 5.6;
        private const double Start = .79, Duration = 1.17;
        internal const double End = Start + Duration;
        private readonly Point _spine;
        private readonly double _width, _rise, _height;
        private readonly Geometry _aboveCover;
        private static readonly Pen Edge = new Pen(new SolidColorBrush(Color.FromRgb(158, 86, 48)), 1.85) { LineJoin = PenLineJoin.Round };
        private static readonly Pen Lines = new Pen(new SolidColorBrush(Color.FromArgb(121, 194, 119, 65)), 1.45)
            { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };

        internal PageTurn(bool big)
        {
            _spine = big ? new Point(232, 440) : new Point(242, 438);
            _width = big ? 119 : 67;
            _rise = big ? 57 : 26;
            _height = big ? 77 : 59;
            _aboveCover = Geometry.Parse(big
                ? "M85 280 H390 V406 Q320 407 246 445 Q231 450 217 445 Q164 408 85 391Z"
                : "M158 334 H326 V418 Q290 423 249 444 Q243 447 235 444 Q191 422 158 419Z");
            _aboveCover.Freeze();
        }

        // u measures distance from the binding, v runs from back to front.
        // The leading corner flexes before the near edge catches up.
        private Point Sheet(double u, double v, double angle)
        {
            double bend = Math.Sin(angle);
            double theta = angle + (.60 - .23 * u - .64 * v) * bend;
            double dx = u * Math.Cos(theta);
            double y = v * _width * .53 - _rise * Math.Abs(dx) * (1.55 - .55 * u)
                     - _height * (u * Math.Sin(theta) + .14 * Math.Sin(u * Math.PI) * bend);
            return new Point(_spine.X + _width * dx, _spine.Y + y);
        }

        private StreamGeometry Surface(double angle)
        {
            var path = new StreamGeometry();
            using (var ctx = path.Open())
            {
                ctx.BeginFigure(Sheet(0, 0, angle), true, true);
                for (int i = 1; i <= 12; i++) ctx.LineTo(Sheet(i / 12.0, 0, angle), true, true);
                for (int i = 1; i <= 10; i++) ctx.LineTo(Sheet(1, i / 10.0, angle), true, true);
                for (int i = 1; i <= 12; i++) ctx.LineTo(Sheet(1 - i / 12.0, 1, angle), true, true);
            }
            path.Freeze();
            return path;
        }

        internal void Paint(DrawingContext dc, double age)
        {
            double elapsed = age % Period - Start;
            if (elapsed < 0 || elapsed >= Duration) return;
            double p = elapsed / Duration;
            double angle = Math.PI * LayeredPose.Ease(p);
            double opacity = LayeredPose.Ease(p / .14) * LayeredPose.Ease((1 - p) / .14);
            dc.PushClip(_aboveCover);
            dc.PushOpacity(opacity);
            double shade = Math.Sin(angle);
            var paper = new LinearGradientBrush(Color.FromRgb(255, 249, 224), Color.FromRgb(245, 194, 141), angle < Math.PI / 2 ? 65 : 115);
            paper.GradientStops.Add(new GradientStop(Colors.White, .26 + .19 * shade));
            paper.GradientStops.Add(new GradientStop(Color.FromRgb(255, 235, 203), .73));
            Geometry page = Surface(angle);
            dc.PushTransform(new TranslateTransform(1.9, 3.1));
            dc.DrawGeometry(new SolidColorBrush(Color.FromArgb(56, 95, 42, 18)), null, page);
            dc.Pop();
            dc.DrawGeometry(paper, Edge, page);
            for (int i = 0; i < 4; i++)
            {
                double v = .15 + i * .155;
                Point a = Sheet(.16, v, angle);
                for (int j = 1; j <= 5; j++)
                {
                    Point b = Sheet(.16 + (i == 3 ? .087 : .133) * j, v, angle);
                    dc.DrawLine(Lines, a, b);
                    a = b;
                }
            }
            dc.Pop();
            dc.Pop();
        }
    }
}
