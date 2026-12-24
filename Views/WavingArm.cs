using System;
using System.Windows;
using System.Windows.Media;

namespace XinTiao
{
    // The two original greetings have different shoulders and opposite waving hands.
    // The face, hairline, earrings and dress straps stay in the original cel.
    internal static class WavingArm
    {
        internal static readonly Geometry RedOpening = Geometry.Parse(
            "M-8 140 H96 V190 Q68 240 87 252 Q122 246 126 289 Q177 333 221 356 L188 404 Q140 375 94 325 L81 339 54 342 H-8Z");
        internal static readonly Geometry WhiteOpening = Geometry.Parse(
            "M288 419 L324 391 L371 492 Q413 493 411 530 Q408 543 380 544 L338 539 Q297 471 288 419Z");
        private static readonly Brush Ink = Brush("#602D21"), Cheek = Brush("#FFA282");
        private static readonly Pen Outline = Stroke(Ink, 4.5);
        private static readonly Pen Detail = Stroke(Cheek, 3.1);
        private static readonly Pen Gleam = Stroke(Brush("#FFFAF2"), 3);
        private static readonly Pen Ray = Stroke(Brush("#FF9226"), 10);
        private static readonly Pen RayLight = Stroke(Brush("#FFCA69"), 4);
        private static readonly Pen Rim = Stroke(Brushes.White, 22);
        private static readonly Geometry RedEdge = Geometry.Parse("M-30 0 H83 L98 355 H-30Z");
        private static readonly Geometry WhiteEdge = Geometry.Parse("M460 260 H550 V520 H476Z");
        private static readonly Drawing RedBack = HairPlate(true);
        private static readonly Drawing WhiteBack = HairPlate(false);

        private static Brush Brush(string color)
        {
            var b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));
            b.Freeze();
            return b;
        }

        private static Pen Stroke(Brush b, double width)
        {
            var p = new Pen(b, width) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round };
            p.Freeze();
            return p;
        }

        // Small, normally occluded areas exposed when an arm leaves the source drawing.
        private static Drawing HairPlate(bool red)
        {
            var back = new DrawingGroup();
            using (DrawingContext dc = back.Open())
            {
                dc.PushClip(red ? RedOpening : WhiteOpening);
                if (red)
                {
                    dc.DrawGeometry(Brush("#49271C"), Stroke(Brushes.White, 28), Geometry.Parse(
                        "M143 140 Q55 220 99 291 Q109 306 68 351 L229 420 V300Z"));
                    dc.DrawGeometry(Brush("#522D21"), Stroke(Brush("#361C14"), 4), Geometry.Parse(
                        "M143 140 Q55 220 99 291 Q109 306 68 351 L229 420 V300Z"));
                    dc.DrawGeometry(Brush("#734436"), null, Geometry.Parse(
                        "M119 202 Q45 258 123 306 Q85 267 119 202 M120 277 Q135 318 91 361 Q155 335 120 277"));
                    dc.DrawGeometry(Brush("#381D15"), null, Geometry.Parse("M160 300 Q118 376 140 409 L218 416 220 368Z"));
                }
                else
                {
                    dc.DrawRectangle(Brush("#47251B"), null, new Rect(282, 380, 140, 176));
                    dc.DrawGeometry(Brush("#5F3326"), null, Geometry.Parse(
                        "M382 366 Q430 477 318 501 Q383 471 382 366 M427 424 Q419 518 327 515 Q403 492 427 424"));
                    dc.DrawGeometry(Brush("#818532"), Outline, Geometry.Parse("M321 511 L430 520 V562 H330Z"));
                    dc.DrawGeometry(Brush("#FFEFDF"), Outline, Geometry.Parse(
                        "M268 394 L291 396 Q300 446 347 478 Q373 497 367 512 Q391 515 382 546 L262 594Z"));
                    dc.DrawGeometry(Brush("#FFE2C8"), Stroke(Brush("#F0BE9F"), 3), Geometry.Parse(
                        "M289 446 Q345 463 358 518 Q347 497 331 500 Q325 467 289 446"));
                    dc.DrawGeometry(Brush("#FFF8EB"), Stroke(Brush("#FFDABF"), 3), Geometry.Parse(
                        "M300 492 Q337 500 341 523 Q357 511 371 529 Q384 526 382 546 H322Z"));
                    dc.DrawGeometry(null, Outline, Geometry.Parse("M365 502 Q386 519 375 524 Q390 529 381 545"));
                    for (int n = 0; n < 5; n++)
                        dc.DrawEllipse(Brush("#FBD0AE"), null, new Point(345+5*Math.Cos(n*1.257), 503+5*Math.Sin(n*1.257)),2.2,2.2);
                }
                dc.Pop();
            }
            back.Freeze();
            return back;
        }

        private static Vector Axis(double degrees)
        {
            double angle = degrees * Math.PI / 180;
            return new Vector(Math.Cos(angle), Math.Sin(angle));
        }

        internal static void Paint(DrawingContext dc, bool red, double age)
        {
            dc.DrawDrawing(red ? RedBack : WhiteBack);
            double rise = LayeredPose.Ease(age / .38) * (1 - LayeredPose.Ease((age - 1.50) / .47));
            double swing = Math.Sin(2 * Math.PI * (age - .16) / .60) * LayeredPose.Ease(age / .25) * (1 - LayeredPose.Ease((age - 1.45) / .52));
            double follow = Math.Sin(2 * Math.PI * (age - .22) / .60) * rise;
            Point shoulder = red ? new Point(202, 378) : new Point(305, 408);
            Vector upper = Axis(red ? 207 + 6 * swing : 54 - 39 * rise + 5 * swing);
            Vector lower = Axis(red ? 220 + 11 * rise + 23 * follow : 49 - 109 * rise + 22 * follow);
            Point elbow = shoulder + upper * (red ? 72 : 69);
            Point palm = elbow + lower * (red ? 73 : 72);

            // The strap fixes the shoulder seam; the elbow and hand describe separate arcs.
            Vector seam = red ? new Vector(13, -20) : new Vector(-17, 13);
            Vector normal = new Vector(-lower.Y, lower.X);
            Vector mid = upper + lower;
            mid.Normalize();
            Vector width = new Vector(-mid.Y, mid.X) * 21.5;
            Point wrist = palm - lower * 11;
            var shape = new StreamGeometry();
            using (var path = shape.Open())
            {
                path.BeginFigure(shoulder + seam, true, true);
                path.BezierTo(shoulder + seam + upper * 23, elbow + width - mid * 19, elbow + width, true, true);
                path.QuadraticBezierTo(elbow + width + mid * 16, wrist + normal * 22, true, true);
                path.BezierTo(palm + normal * 36 + lower * 5, palm + normal * 34 + lower * 30, palm + lower * 30, true, true);
                path.BezierTo(palm + lower * 30 - normal * 34, palm - normal * 36, wrist - normal * 22, true, true);
                path.QuadraticBezierTo(elbow - width + mid * 18, elbow - width, true, true);
                path.BezierTo(elbow - width - mid * 19, shoulder - seam + upper * 23, shoulder - seam, true, true);
                path.QuadraticBezierTo(shoulder + (red ? new Vector(-2, -4) : new Vector(-18, -10)), shoulder + seam, true, true);
            }
            var skin = new LinearGradientBrush(Color.FromRgb(255, 206, 181), Color.FromRgb(255, 238, 224), shoulder, palm);
            skin.MappingMode = BrushMappingMode.Absolute;
            skin.GradientStops.Add(new GradientStop(Color.FromRgb(255, 230, 213), .28));
            dc.PushClip(red ? RedEdge : WhiteEdge);
            dc.DrawGeometry(null, Rim, shape);
            dc.Pop();
            dc.DrawGeometry(skin, Outline, shape);
            dc.DrawLine(Detail, wrist + normal * 20, wrist + normal * 17 - lower * 6);
            dc.DrawLine(Gleam, palm + lower * 21 + normal * 4, palm + lower * 19 + normal * 10);
            if (rise <= .01) return;
            dc.PushOpacity(rise);
            for (int i = -1; i <= 1; i++)
            {
                Vector ray = Axis((red ? 218 : -43) + i * 23 + 7 * follow);
                Point start = palm + ray * (53 + 3 * swing);
                Point end = start + ray * (i == 0 ? 24 : 16);
                dc.DrawLine(Rim, start, end);
                dc.DrawLine(Ray, start, end);
                dc.DrawLine(RayLight, start, end);
            }
            dc.Pop();
        }
    }
}
