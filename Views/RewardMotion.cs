using System;
using System.Windows;
using System.Windows.Media;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal sealed partial class RewardAct
    {
        // Keep the original eyes, fingers and joints in a single drawing. The
        // same short impulse as a tap moves the whole cel and the gift together.
        public Matrix Motion(double age)
        {
            return TapAct.For(Stance).Motion(age);
        }

        private static double Rise(double t, double start, double end)
        {
            return LayeredPose.Ease((t-start)/(end-start));
        }

        private static double Pulse(double t, double start, double peak, double end)
        {
            return Rise(t,start,peak) - Rise(t,peak,end);
        }

        // Anchor points are in the respective source drawings, not screen pixels.
        private Point Anchor(double t)
        {
            switch (Stance)
            {
                case Pose.Shy: return new Point(31,197);
                case Pose.Peace: return new Point(331,195);
                case Pose.Blossom: return new Point(40,94);
                default:
                    if (_kind == ActionKind.Fly)
                    {
                        double flight = Rise(t,.62,_length-.48);
                        return new Point(32-25*Math.Sin(flight*Math.PI),155-83*flight);
                    }
                    return new Point(33,154);
            }
        }

        public void Paint(DrawingContext dc, double t)
        {
            double enter = Rise(t,.14,.41), exit = Rise(t,_length-.47,_length-.10);
            double alpha = Rise(t,.14,.30)*(1-exit);
            if (alpha <= 0) return;
            dc.PushOpacity(alpha);
            if (_kind == ActionKind.Music || _kind == ActionKind.Shades)
            {
                // Accessories settle directly into place. No flight across the face.
                dc.PushTransform(new TranslateTransform(0,-8*(1-enter)-4*exit));
                if (_kind == ActionKind.Music) FX.Put(dc,Headset,184,174,1,.267);
                else
                {
                    dc.PushTransform(new RotateTransform(15,176,166));
                    dc.DrawImage(_item,new Rect(90,80,172,172));
                    dc.Pop();
                }
                dc.Pop();
            }
            else
            {
                double pop = Pulse(t,.24,.41,.62);
                double scale = (.61+.39*enter+.065*pop)*(1-.16*exit);
                Point p = Anchor(t);
                double angle = -7*(1-enter);
                p.Y += 15*(1-enter)-12*exit-3*pop-3*Math.Sin(3.4*(t-.41));
                if (_gift != null) _gift.Move(t,ref p,ref angle,ref scale);
                else switch (_kind)
                {
                    case ActionKind.Play: angle += 3.5*Math.Sin(6*t); break;
                    case ActionKind.Smell: case ActionKind.TryOn: angle += 5*Math.Sin(3*t); break;
                    case ActionKind.Inspect: angle += 3*Math.Sin(2.8*t); break;
                    case ActionKind.Toast: angle += 9*Pulse(t,.55,1.05,1.85); break;
                    case ActionKind.Fly: angle -= 7*Math.Sin(t*3); break;
                    case ActionKind.Cuddle: scale *= 1+.034*Math.Sin(4.6*t); break;
                }
                double size = Stance == Pose.Blossom ? 110 : Stance == Pose.Butterfly ? 107 : 114;
                if (_gift != null) size += 6;
                FX.Put(dc,FX.Glow,p.X,p.Y,size*.76,0,.25+.28*pop);
                dc.PushTransform(new TranslateTransform(p.X,p.Y));
                dc.PushTransform(new RotateTransform(angle));
                dc.PushTransform(new ScaleTransform(scale*size/64,scale*size/64));
                dc.DrawImage(_item,new Rect(-32,-32,64,64));
                if (_gift != null) _gift.Detail(dc,t);
                else if (_kind == ActionKind.Read) Page(dc,t);
                dc.Pop(); dc.Pop(); dc.Pop();
                if (_gift == null) LocalEffects(dc,p,t);
            }
            Accents(dc,t);
            dc.Pop();
        }

        private static readonly Drawing Note = FX.Sticker("M-9 6V-12L12-17V5A6 5 0 1 1 8 0V-9L-5-6V10A6 5 0 1 1-9 6Z","FF958E","C04D54");
        private static readonly Drawing MintNote = FX.Sticker("M-4 4V-16Q3-15 10-9L8-3L0-7V8A7 6 0 1 1-4 4Z","8EE2DB","387E91");
        private static readonly Drawing Petal = FX.Sticker("M-9 11Q-15-11 6-12L7-6L13-7Q14 6-9 11Z","FFB7C4","D45B69");
        private static readonly Drawing Pixel = FX.Sticker("M-12-4H-4V-12H4V-4H12V4H4V12H-4V4H-12Z","BDA5FA","8055AA");
        private static readonly Drawing Bubble = FX.Art(dc =>
        {
            dc.DrawEllipse(FX.ColorBrush("AFEBF9"),FX.Stroke(Brushes.White,6),new Point(),9,9);
            dc.DrawEllipse(null,FX.Stroke(FX.ColorBrush("56A9C7"),1.7),new Point(),9,9);
            dc.DrawEllipse(Brushes.White,null,new Point(-3,-3),2.8,2.2);
        });
        private static readonly Drawing Steam = FX.Art(dc =>
        {
            var curl = Geometry.Parse("M0 10C-15-4 12-8 0-24");
            dc.DrawGeometry(null,FX.Stroke(FX.ColorBrush("E9A46B"),6),curl);
            dc.DrawGeometry(null,FX.Stroke(Brushes.FloralWhite,3.6),curl);
        });

        private static readonly Drawing Headset = FX.Art(dc =>
        {
            var band = Geometry.Parse("M-107 14C-150-210 150-210 107 14");
            var edge = FX.Stroke(FX.ColorBrush("6F3021"),3.4);
            var shine = FX.Stroke(Brushes.White,3);
            dc.DrawGeometry(null,FX.Stroke(Brushes.White,20),band);
            dc.DrawGeometry(null,FX.Stroke(edge.Brush,14),band);
            dc.DrawGeometry(null,FX.Stroke(FX.ColorBrush("FFCE65"),8),band);
            var pink = new LinearGradientBrush(Colors.LightPink,Colors.Salmon,90);
            var red = new LinearGradientBrush(Colors.Salmon,Colors.Firebrick,90);
            for (int side=-1; side<=1; side+=2)
            {
                dc.PushTransform(new ScaleTransform(side,1));
                var shell = new Rect(105,-20,33,66);
                var pad = new Rect(91,-26,23,79);
                var border = FX.Stroke(Brushes.White,10);
                dc.DrawRoundedRectangle(Brushes.White,border,shell,15,15);
                dc.DrawRoundedRectangle(Brushes.White,border,pad,11,11);
                dc.DrawRoundedRectangle(pink,edge,shell,15,15);
                dc.DrawRoundedRectangle(red,edge,pad,11,11);
                dc.DrawLine(shine,new Point(99,-13),new Point(99,-4));
                dc.Pop();
            }
        });

        private static readonly Pen PaperEdge = FX.Stroke(FX.ColorBrush("DA8955"),1.3);
        private static void Page(DrawingContext dc, double t)
        {
            double p = Rise(t,1.05,1.98);
            if (p <= 0 || p >= 1) return;
            double width = 23*Math.Cos(Math.PI*p), curl = 9*Math.Sin(Math.PI*p);
            var sheet = new StreamGeometry();
            using (var path = sheet.Open())
            {
                path.BeginFigure(new Point(0,-18),true,true);
                path.QuadraticBezierTo(new Point(width*.5,-26-curl),new Point(width,-21-curl),true,true);
                path.LineTo(new Point(width,16-curl),true,true);
                path.QuadraticBezierTo(new Point(width*.6,14-curl),new Point(0,21),true,true);
            }
            dc.PushOpacity(Rise(p,0,.10)*(1-Rise(p,.9,1)));
            dc.DrawGeometry(Brushes.FloralWhite,PaperEdge,sheet);
            dc.Pop();
        }

        private void LocalEffects(DrawingContext dc, Point item, double t)
        {
            double a = t-.33;
            if (a <= 0) return;
            if (_kind == ActionKind.Sip || _kind == ActionKind.Warm || _kind == ActionKind.Toast)
            {
                bool warm = _kind == ActionKind.Warm || Name == "咖啡";
                for (int i=0; i<3; i++)
                {
                    double p = (a-i*.29)/(warm ? 1.55 : 1.26);
                    if (p <= 0) continue;
                    p -= Math.Floor(p);
                    double k = Math.Sin(Math.PI*p);
                    double x = item.X+(i-1)*20+6*Math.Sin(6*p+i);
                    double y = item.Y-(warm ? 43 : 50)-51*p;
                    FX.Put(dc,warm ? Steam : Bubble,x,y,(i==1 ? .84 : .59)*k,.19*Math.Sin(6*p+i),k);
                }
            }
            else if (_kind == ActionKind.Fly)
            {
                for (int i=0; i<4; i++)
                {
                    double p = (a-i*.18)/1.2;
                    if (p <= 0) continue;
                    p -= Math.Floor(p);
                    FX.Put(dc,i%2==0 ? FX.Blue : FX.Gold,item.X+14*Math.Sin(4*p+i),item.Y+50+48*p,.49*Math.Sin(Math.PI*p));
                }
            }
            else
            {
                double flash = Pulse(a,0,.18,.58) + Pulse(a,1.13,1.46,1.89);
                FX.Put(dc,FX.Shine,item.X+33,item.Y-33,flash);
                FX.Put(dc,FX.Gold,item.X-38,item.Y+30,.68*Pulse(a,.3,.59,1.05));
                if (_kind == ActionKind.Inspect && Name == "台灯")
                    FX.Put(dc,FX.Glow,item.X,item.Y-16,57,0,.40+.12*Math.Sin(t*4));
            }
        }

        private Drawing Mark(int i)
        {
            if (i >= 4) return FX.Gold;
            if (_gift != null) return _gift.Mark(i);
            switch (_kind)
            {
                case ActionKind.Music: return i%2 == 0 ? Note : MintNote;
                case ActionKind.Smell: return Petal;
                case ActionKind.Cuddle: return FX.Heart;
                case ActionKind.Bite: return i%2 == 0 ? FX.Heart : FX.Gold;
                case ActionKind.TryOn: return i%2 == 0 ? FX.Heart : FX.Shine;
                case ActionKind.Play: return i%2 == 0 ? Pixel : FX.Blue;
                case ActionKind.Sip: return i%2 == 0 && Name != "咖啡" ? Bubble : FX.Gold;
                case ActionKind.Read: case ActionKind.Fly: return i%2 == 0 ? FX.Blue : FX.Gold;
                default: return FX.Gold;
            }
        }

        private void Accents(DrawingContext dc, double t)
        {
            // Keep the opposite side alive without crossing the face or speech bubble.
            bool falling = _gift != null ? _gift.Falling : _kind == ActionKind.Smell;
            bool worn = _kind == ActionKind.Music || _kind == ActionKind.Shades;
            bool party = _special || Stance == Pose.Blossom;
            double side = Stance == Pose.Peace ? -1 : 1;
            for (int i=0; i<(party ? 7 : 4); i++)
            {
                double age = t-.29-i*.22;
                if (age <= 0) continue;
                double phase = (age%2.26)/1.65;
                if (phase >= 1) continue;
                double sign = (worn || falling || i>=4) && i%2==1 ? -side : side;
                double x = 181+sign*(155+19*Math.Sin(phase*3.8+i*3.3));
                double y = 149+(i*71)%182 - 82*phase;
                if (falling) y = 52+(i*53)%130+160*phase;
                if (i>=4) y = 97+(i-4)*84-58*phase;
                double k = Math.Sin(Math.PI*phase);
                double rotation = sign*(falling ? 4*phase : .24*Math.Sin(phase*6+i));
                FX.Put(dc,Mark(i),x,y,k*(i%3==0 ? 1 : .71),rotation);
            }
            if (_kind == ActionKind.Shades)
            {
                double glint = Pulse(t,.54,.85,1.22)+Pulse(t,2.18,2.45,2.85);
                FX.Put(dc,FX.Shine,217,168,glint);
            }
        }
    }
}
