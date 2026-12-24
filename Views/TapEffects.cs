using System;
using System.Windows;
using System.Windows.Media;

namespace XinTiao
{
    // Decorations live in the same pixel coordinates and transform as their
    // painted pose. Only the small props move independently of the drawing.
    internal static class TapEffects
    {
        private static double Rise(double t, double from, double to)
        {
            return LayeredPose.Ease((t - from) / (to - from));
        }

        private static double Pulse(double t, double a, double b, double c, double d)
        {
            return Rise(t, a, b) - Rise(t, c, d);
        }

        internal static Brush ColorBrush(string hex)
        {
            var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#" + hex));
            brush.Freeze();
            return brush;
        }

        internal static Pen Stroke(Brush brush, double width)
        {
            var pen = new Pen(brush, width) { LineJoin = PenLineJoin.Round, StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
            pen.Freeze();
            return pen;
        }

        internal static Drawing Art(Action<DrawingContext> draw)
        {
            var group = new DrawingGroup();
            using (var dc = group.Open()) draw(dc);
            group.Freeze();
            return group;
        }

        private static Drawing Prop(string name, double x, double y)
        {
            var image = PoseArt.Load(name, "Taps");
            var drawing = new ImageDrawing(image, new Rect(-x, -y, image.PixelWidth, image.PixelHeight));
            drawing.Freeze();
            return drawing;
        }

        internal static Drawing Sticker(string shape, string fill, string edge, double width = 1.8)
        {
            return Art(dc =>
            {
                var path = Geometry.Parse(shape);
                dc.DrawGeometry(Brushes.White, Stroke(Brushes.White, width + 4.6), path);
                dc.DrawGeometry(ColorBrush(fill), Stroke(ColorBrush(edge), width), path);
            });
        }

        // Angles are radians here. A single matrix anchors the sticker at its pin.
        internal static void Put(DrawingContext dc, Drawing art, double x, double y, double scale = 1, double angle = 0, double opacity = 1)
        {
            if (opacity <= .001 || scale <= .001) return;
            double a = scale * Math.Cos(angle), b = scale * Math.Sin(angle);
            dc.PushTransform(new MatrixTransform(a, b, -b, a, x, y));
            if (opacity < 1) dc.PushOpacity(opacity);
            dc.DrawDrawing(art);
            if (opacity < 1) dc.Pop();
            dc.Pop();
        }

        private const string StarPath = "M0-15Q1-2 11 0Q1 2 0 15Q-1 2-11 0Q-1-2 0-15Z";
        internal static readonly Drawing Gold = Sticker(StarPath, "FFDB72", "CD782D");
        internal static readonly Drawing Blue = Sticker(StarPath, "AFF0FF", "52B5D1");
        internal static readonly Drawing Shine = Sticker(StarPath, "FFFDE7", "F2B74D");
        internal static readonly Drawing Heart = Art(dc =>
        {
            dc.DrawDrawing(Sticker("M0 14C-3 11-19-1-13-10Q-7-18 0-9Q7-18 13-10C19-1 3 11 0 14Z", "FF8987", "CE4646", 2.1));
            dc.DrawEllipse(Brushes.White, null, new Point(-7,-6), 2.7, 2.3);
        });
        internal static readonly Drawing Glow = Art(dc =>
        {
            var brush = new RadialGradientBrush(Color.FromRgb(255,251,183),Color.FromArgb(0,255,249,194));
            dc.DrawEllipse(brush, null, new Point(), 1, 1);
        });
        private static readonly Pen WhiteLine = Stroke(Brushes.White, 8), PinkLine = Stroke(ColorBrush("F38B7C"), 3),
            GoldLine = Stroke(ColorBrush("FFAE51"), 4.7);

        private static void FloatHeart(DrawingContext dc, double t, double x, double y, int side, double delay, double size, bool shy)
        {
            double p = Rise(t, delay, delay + (shy ? .87 : 1.16));
            double fade = shy ? Pulse(t-delay, 0,.13,.51,.94) : Pulse(t-delay, 0,.25,.71,1.12);
            double drift = shy ? 9 + 23*p : 22 * Math.Sin(2.7*p);
            Put(dc, Heart, x + side*drift, y - (shy ? 81 : 142)*p, size*(.75+.25*fade), side*(.21+.24*p), fade);
        }

        internal static void Shy(DrawingContext dc, double t)
        {
            double beat = Pulse(t,.14,.27,.63,1.02);
            if (beat > 0)
            {
                dc.PushOpacity(beat);
                for (int side = -1; side <= 1; side += 2)
                    for (int i = 0; i < 3; i++)
                    {
                        var a = new Point(186 + side*(153+5*Rise(t,.14,.48)), 146+13*i-5*Rise(t,.2,.9));
                        var b = a + new Vector(side*9, -5);
                        dc.DrawLine(WhiteLine, a, b);
                        dc.DrawLine(PinkLine, a, b);
                    }
                dc.Pop();
            }
            FloatHeart(dc,t,68,105,-1,.16,.80,true);
            FloatHeart(dc,t,323,150,1,.26,.84,true);
            FloatHeart(dc,t,53,133,-1,.42,.58,true);
            FloatHeart(dc,t,307,81,1,.49,.49,true);
        }

        private static void Spark(DrawingContext dc, double t, double x, double y, double dx, double dy, double scale)
        {
            double p = Rise(t,0,.7);
            Put(dc, Gold, x + dx*p, y + dy*p, scale*Pulse(t,0,.16,.21,.68));
        }

        private static class Cutouts
        {
            internal static readonly Drawing Glint = Prop("Glint",28,32);
            internal static readonly Drawing Far = Prop("WingFar",39,45), Near = Prop("WingNear",38,45);
            internal static readonly Drawing[] Petals = { Prop("Petal0",28,28), Prop("Petal1",28,28), Prop("Petal2",28,28), Prop("Petal3",28,28) };
            internal static readonly Drawing Body = Art(dc =>
            {
                var ink = ColorBrush("57291D");
                dc.DrawGeometry(null,Stroke(ink,1.3),Geometry.Parse("M58 204Q64 198 68 201M56 202Q62 195 65 198M53 207L51 215M50 210L46 216"));
                dc.DrawGeometry(ColorBrush("924934"),Stroke(ink,1.8),Geometry.Parse("M41 214Q48 211 53 204C55 199 61 200 59 204Q53 212 44 215Q41 216 41 214Z"));
                dc.DrawEllipse(Brushes.Cornsilk,null,new Point(56,203),1,.8);
            });
        }

        internal static void Peace(DrawingContext dc, double t)
        {
            double scale = Pulse(t,.13,.32,1.36,1.74) * (1 + .13*Math.Cos((t-.51)*13));
            Put(dc, Cutouts.Glint, 38,164,scale,.1*Math.Sin(t*10));
            Spark(dc,t-.21,28,124,-8,-43,.64);
            Spark(dc,t-.34,70,99,-8,-43,.42);
            Spark(dc,t-.26,314,193,9,-43,.78);
            Spark(dc,t-.38,335,157,9,-43,.46);
        }

        internal static void Butterfly(DrawingContext dc, double t)
        {
            double land = Rise(t,.12,.55), lift = Rise(t,1.87,2.22);
            double x = 46-(1-land)*25-lift*31, y = 216-(1-land)*(96+9*Math.Sin(t*12))-lift*88;
            double fade = Pulse(t,.13,.27,1.99,2.17);
            if (fade > 0)
            {
                // Wings hinge at the thorax. The feet stay pinned to the finger.
                double open = .5-.5*Math.Cos(13*(t-.84)+1.3*Math.Sin((t-.84)*5));
                double flutter = 1-(land-lift)*.78;
                dc.PushOpacity(fade);
                dc.PushTransform(new TranslateTransform(x,y));
                dc.PushTransform(new RotateTransform(-13*flutter*Math.Cos(12*t)));
                dc.PushTransform(new TranslateTransform(-47,-216));
                Put(dc,Cutouts.Far,53,205,1,-open*(9+7*flutter)*Math.PI/180);
                Put(dc,Cutouts.Near,52,205,1,open*(10+7*flutter)*Math.PI/180);
                dc.DrawDrawing(Cutouts.Body);
                dc.Pop(); dc.Pop(); dc.Pop(); dc.Pop();
            }
            Spark(dc,t-.20,5,154,-7,-24,.39);
            Spark(dc,t-.39,41,139,-7,-24,.39);
            Spark(dc,t-.55,10,194,-7,-24,.39);
            Spark(dc,t-.72,55,165,-7,-24,.39);
        }

        private static void Petal(DrawingContext dc, double t, int i, double x, double y, double sx, double sy, double delay)
        {
            if (t <= delay) return;
            double flight = Math.Max(0, 1-(t-delay)/(.57-delay));
            double fall = Rise(t,.57,1.85+.085*i), side = i < 2 ? -1 : 1;
            double fade = Pulse(t,delay,delay+.16,1.05+.08*i,1.68+.08*i);
            double dx = (sx-x)*flight + side*(17*fall+7*Math.Sin(7*fall));
            double dy = (sy-y)*flight*flight + 134*fall;
            Put(dc, Cutouts.Petals[i], x+12+dx, y+dy, .72+.28*fade, side*(1.55*fall-.6*flight), fade);
        }

        internal static void Blossom(DrawingContext dc, double t)
        {
            Petal(dc,t,0,22,133,47,175,.13);
            Petal(dc,t,1,47,93,49,174,.21);
            Petal(dc,t,2,333,120,294,193,.15);
            Petal(dc,t,3,335,166,305,200,.23);
        }

        internal static void Strawberry(DrawingContext dc, double t)
        {
            double shine = Pulse(t,.18,.4,.78,1.1);
            Put(dc,Glow,233,280,47,0,.36*shine);
            Put(dc,Shine,228+12*Rise(t,.19,.84),279,.81*shine,t*.5);
            FloatHeart(dc,t,69,281,-1,.13,.91,false);
            FloatHeart(dc,t,423,242,1,.25,1.04,false);
            FloatHeart(dc,t,84,220,-1,.42,.59,false);
            FloatHeart(dc,t,411,183,1,.52,.61,false);
            Spark(dc,t-.42,197,294,0,-15,.68);
            Spark(dc,t-.73,294,296,0,-15,.68);
            Spark(dc,t-1.07,280,251,0,-15,.68);
        }

        private static readonly Drawing Pad = Sticker(
            "M0 -4C-8 -5-17 6-14 13Q-11 18-4 15Q0 13 4 15Q11 18 14 13C17 6 8-5 0-4Z " +
            "M-11-13a5 6 0 1 0 10 0a5 6 0 1 0-10 0Z M1-13a5 6 0 1 0 10 0a5 6 0 1 0-10 0Z " +
            "M-20-4a4 5 0 1 0 8 0a4 5 0 1 0-8 0Z M12-4a4 5 0 1 0 8 0a4 5 0 1 0-8 0Z", "FFAEA0","D66755");

        private static void HighFive(DrawingContext dc, double t, int side, double x, double y)
        {
            double beat = Pulse(t,0,.1,.19,.45);
            if (beat <= 0) return;
            dc.PushOpacity(beat);
            for (int j = -1; j <= 1; j++)
            {
                double angle = .38+j*.39;
                var direction = new Vector(side*Math.Cos(angle), -Math.Sin(angle));
                Point a = new Point(x,y) + (46+10*Rise(t,0,.5))*direction;
                Point b = a + (16*beat)*direction;
                dc.DrawLine(WhiteLine,a,b);
                dc.DrawLine(GoldLine,a,b);
            }
            dc.Pop();
        }

        private static void PawPrint(DrawingContext dc, double t, double x, double y, int side, double size)
        {
            double u = Rise(t,0,.97), v = Pulse(t,0,.15,.58,.96);
            Put(dc,Pad,x+side*(17*u+9*Math.Sin(4*u)),y-76*u,size*(.7+.3*v),side*(.34+.43*u),v);
        }

        internal static void Paw(DrawingContext dc, double t)
        {
            HighFive(dc,t-.13,-1,115,205);
            HighFive(dc,t-.33,1,257,264);
            PawPrint(dc,t-.24,54,147,-1,1.04);
            PawPrint(dc,t-.43,367,228,1,1.04);
            PawPrint(dc,t-.64,101,98,-1,.74);
            PawPrint(dc,t-.83,324,176,1,.74);
        }

        private static readonly Pen CoralLine = Stroke(ColorBrush("F26951"), 5);
        private const string Strip = "M-5-10Q-3-14 4-11L6 8Q2 13-5 10Z";
        private static readonly Drawing Orange = Sticker(Strip,"FFAF41","C86A3C"),
            Pink = Sticker(Strip,"F18B76","C86A3C"), Aqua = Sticker(Strip,"68CABE","218F8E");

        private static void Confetti(DrawingContext dc, Drawing strip, double t, double x, double y)
        {
            double u = Rise(t,0,1), v = Pulse(t,0,.16,.57,1.13);
            int side = x > 200 ? 1 : -1;
            Put(dc,strip,x+side*18*u,y-56*u+37*u*u,.78+.2*v,side*(.44+u*2.4),v);
        }

        internal static void Cheer(DrawingContext dc, double t)
        {
            for (int i = 0; i < 3; i++)
            {
                double time = t-.15-i*.34;
                double v = Pulse(time,0,.11,.32,.73);
                if (v <= 0) continue;
                double r = 21 + 46*Rise(time,0,.68);
                double x = 48-r*Math.Cos(.61), dy = r*Math.Sin(.61);
                var arc = new StreamGeometry();
                using (var path = arc.Open())
                {
                    path.BeginFigure(new Point(x,211+dy),false,false);
                    path.ArcTo(new Point(x,211-dy),new Size(r,r),0,false,SweepDirection.Clockwise,true,false);
                }
                arc.Freeze();
                dc.PushOpacity(v);
                dc.DrawGeometry(null,WhiteLine,arc);
                dc.DrawGeometry(null,i == 1 ? GoldLine : CoralLine,arc);
                dc.Pop();
            }
            Confetti(dc,Orange,t-.24,29,141);
            Confetti(dc,Pink,t-.41,12,282);
            Confetti(dc,Aqua,t-.52,73,96);
            Confetti(dc,Orange,t-.19,378,171);
            Confetti(dc,Pink,t-.37,391,234);
            Confetti(dc,Aqua,t-.68,357,119);
        }

        // The second row was cut 24 pixels above the preview's local origin.
        private const double LaceTop = 24;
        private static readonly Drawing Seed = Art(dc =>
        {
            var brown = ColorBrush("C77D42");
            var stem = Geometry.Parse("M0-2Q-1 12 6 23");
            dc.DrawGeometry(null,Stroke(brown,2.7),stem);
            dc.DrawGeometry(null,Stroke(Brushes.Cornsilk,1.5),stem);
            dc.DrawEllipse(brown,Stroke(Brushes.Cornsilk,1.5),new Point(6,23),2.1,4.2);
            var tuft = new StreamGeometry();
            using (var g = tuft.Open())
            {
                for (int i = -5; i <= 5; i++)
                {
                    double a = .285*i, r = 12+Math.Cos(i*5);
                    g.BeginFigure(new Point(),false,false);
                    g.QuadraticBezierTo(new Point(6*Math.Sin(a),-6*Math.Cos(a)),new Point(r*Math.Sin(a),-r*Math.Cos(a)-2),true,false);
                }
            }
            dc.DrawGeometry(null,Stroke(brown,3.9),tuft);
            dc.DrawGeometry(null,Stroke(Brushes.FloralWhite,2.1),tuft);
            dc.DrawEllipse(Brushes.Cornsilk,null,new Point(0,-1),2.5,2.5);
        });

        private static void Drift(DrawingContext dc, double t, int i, double dx, double dy, double size)
        {
            double u = Math.Max(0,Math.Min(1,t/1.09));
            double x = 137-10*Math.Sin(i)-dx*u-12*Math.Sin(Math.PI*u);
            double y = 201-9*Math.Cos(i)-dy*u-10*Math.Sin(6*u+i*.8)*u;
            Put(dc,Seed,x,LaceTop+y,size,-.68+.48*Math.Sin(7*u+i),Pulse(u,0,.15,.67,.98));
        }

        internal static void Dandelion(DrawingContext dc, double t)
        {
            Drift(dc,t-.14,0,83,154,.88);
            Drift(dc,t-.31,1,121,68,1.03);
            Drift(dc,t-.52,2,79,194,.74);
            Drift(dc,t-.71,3,107,80,.91);
            Drift(dc,t-.91,4,74,157,.85);
            Drift(dc,t-1.1,5,114,97,.72);
            Put(dc,Glow,151,204+LaceTop,25,0,.23*Pulse(t,.18,.4,.74,1.65));
        }

        private static readonly Drawing Moon = Sticker("M8-20C-12-15-8 10 15 9Q20 9 23 6C8 34-28 21-22-5Q-17-24 8-20Z","FFDC85","C98946",2.6);
        private static readonly Drawing Lilac = Sticker(StarPath,"E0C4FA","A25EC1");
        internal static readonly Drawing Snooze = Art(dc =>
        {
            var z = Geometry.Parse("M-10-11H10L-10 12H12");
            dc.DrawGeometry(null,Stroke(Brushes.White,13),z);
            dc.DrawGeometry(null,Stroke(ColorBrush("9C74C7"),6.5),z);
        });

        internal static void Bunny(DrawingContext dc, double t)
        {
            double v = Pulse(t,.17,.54,1.36,1.95), u = Rise(t,.16,2.03);
            double x = 51+19*u, y = LaceTop+157-71*u;
            Put(dc,Moon,x,y,.75+.25*v,.09-.35*u,v);
            Put(dc,Gold,x+14,y-10,.62,0,v);
            for (int j=0; j<3; j++)
            {
                double age = t-.21-.30*j, k = Rise(age,0,1.07);
                Put(dc,Snooze,384+15*Math.Sin(4*k+j),LaceTop+198-133*k-j*11,.57+.11*j,-.17+.33*k,Pulse(age,0,.23,.65,1.18));
            }
            double glow = .5+.5*Math.Cos((t-.55)*6);
            Put(dc,Glow,181,258+LaceTop,41,0,v*(.12+.22*glow));
            Put(dc,Lilac,203,245+LaceTop,.51*v*(.5+glow),.16);
        }

        internal static void Wish(DrawingContext dc, double t)
        {
            double wave = Pulse(t,.14,.38,1.47,2.1);
            Put(dc,Glow,356,131+LaceTop,72,0,wave*(.58+.18*Math.Cos(10*t)));
            Put(dc,Shine,365,118+LaceTop,wave*(.74+.36*Math.Sin(11*t)),.19);
            for (int i=0; i<12; i++)
            {
                double u = (i+.5)/12, age = t-.14-.91*u;
                double x = 356-262*u+38*Math.Sin(4*u);
                double y = 128-137*Math.Sin(u*Math.PI*.93)-12*u;
                double size = (i%3 == 0 ? .94 : .48)*Pulse(age,0,.13,.26,.84);
                bool blue = i%3 == 1;
                Put(dc,blue ? Blue : Gold,x,LaceTop+y-(blue ? 13 : 9)*Rise(age,0,.8),size,blue ? -.25 : .25);
            }
            Spark(dc,t-.23,409,LaceTop+140,0,-19,.66);
            Spark(dc,t-.42,395,LaceTop+71,0,-19,.66);
            Spark(dc,t-.61,379,LaceTop+192,0,-19,.66);
        }
    }
}
