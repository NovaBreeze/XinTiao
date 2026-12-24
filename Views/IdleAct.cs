using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal sealed partial class IdleAct : ITimedCut
    {
        // A null card is the original break, whose pose depends on the shift.
        // Each illustration uses the exact 512px cell, foot pin and timing of
        // the approved preview. Decode it only when drawn for the first time.
        internal static ActionDeck<IdleAct> Deck(bool white)
        {
            if (white) return new ActionDeck<IdleAct>(null,
                new IdleAct("White-Idle-Hem",       3160,265,5,486,290,195,Hem),
                new IdleAct("White-Idle-Shell",     3720,254,5,486,263,178,Shell),
                new IdleAct("White-Idle-Chick",     3250,215,5,486,221,174,Chick),
                new IdleAct("White-Idle-Crane",     3650,281,10,498,276,199,Crane),
                new IdleAct("White-Idle-Daydream",  3600,228,10,498,231,161,Daydream),
                new IdleAct("White-Idle-Fireflies", 4050,227,10,498,229,199,Fireflies));
            return new ActionDeck<IdleAct>(null,
                new IdleAct("Red-Idle-Hair",     3100,265,6,481,264,172,Hair),
                new IdleAct("Red-Idle-Peek",     3000,263,6,481,237,169,Peek),
                new IdleAct("Red-Idle-Hum",      3550,232,6,481,232,171,Hum),
                new IdleAct("Red-Idle-Bubbles",  3850,266,18,503,261,184,Bubbles),
                new IdleAct("Red-Idle-Puff",     2840,255,18,503,255,183,Puff),
                new IdleAct("Red-Idle-Pinwheel", 3900,239,18,503,238,182,Pinwheel,true));
        }

        internal readonly string Key;
        internal readonly int Duration;
        // Start the return on the last downbeat. The resting cel takes over
        // with 105ms left and completes the same motion.
        internal int ReturnAt { get { return Duration - 235; } }
        private readonly double _end;
        private readonly Lazy<LayeredPose> _pose;
        private readonly Action<DrawingContext,double> _accents;
        private Drawing _blades;
        internal LayeredPose Figure { get { return _pose.Value; } }

        private IdleAct(string key, int duration, int x, int top, int bottom, int eyeX, int eyeY,
                        Action<DrawingContext,double> accents, bool rotating = false)
        {
            Key = key;
            Duration = duration;
            _end = duration * .001;
            _accents = accents;
            _pose = new Lazy<LayeredPose>(() =>
            {
                var source = PoseArt.Load(key, "Idle");
                // Match the original idle's 903px silhouette on a 918px canvas.
                double unit = (bottom-top)/903.0, width = 738*unit;
                var bounds = new Rect(x-width/2,top-4*unit,width,918*unit);
                return new LayeredPose(key,source,bounds,new Point(eyeX,eyeY),
                    rotating ? SeparatePinwheel(source) : null);
            });
        }

        private static double Clamp(double t) { return Math.Max(0,Math.Min(1,t)); }
        private static double Ease(double t) { return .5-.5*Math.Cos(Math.PI*Clamp(t)); }
        private static double Rise(double t,double a,double b) { return Ease((t-a)/(b-a)); }
        private static double Pulse(double t,double a,double b,double c) { return Rise(t,a,b)-Rise(t,b,c); }
        private static double Loop(double t,double period) { double u=t/period; return u-Math.Floor(u); }

        public bool VisibleAt(double t) { return t >= .112 && t < _end-.105; }

        public Matrix Motion(double t)
        {
            double y = 2.1*Pulse(t,0,.1,.19) - 5.4*Pulse(t,.095,.234,.434)
                     - .89*Pulse(t,.434,.51,.61) + 1.65*Pulse(t,_end-.235,_end-.113,_end);
            return new Matrix(1,0,0,1,0,y*Figure.Bounds.Height*903/(918*479));
        }

        public void Paint(DrawingContext dc, double t)
        {
            if (_blades != null)
            {
                double p=Clamp((t-.12)/3.54);
                double turns=2.16*(p-Math.Sin(2*Math.PI*p)/(2*Math.PI))+.15*Ease(p*3);
                dc.PushTransform(new RotateTransform(360*turns,93,216));
                dc.DrawDrawing(_blades);
                dc.Pop();
            }
            double opacity = Rise(t,.13,.43)*(1-Rise(t,_end-.54,_end-.13));
            if (opacity < .002) return;
            dc.PushOpacity(opacity);
            _accents(dc,t);
            dc.Pop();
        }

        // The pinwheel is part of the original cel. Separate the four blades
        // at their rivet, continuing the hair and stem behind them once.
        private Drawing SeparatePinwheel(BitmapSource source)
        {
            var cell = new Rect(0,0,512,512);
            var rotor = Geometry.Parse("M80 208Q72 181 104 174Q124 170 106 200Q134 195 136 225Q138 246 105 224Q113 254 78 258Q53 261 78 234Q48 234 48 202Q49 185 80 208Z");
            _blades = FX.Art(dc =>
            {
                dc.DrawGeometry(null,FX.Stroke(Brushes.White,19),rotor);
                dc.DrawGeometry(null,FX.Stroke(FX.ColorBrush("5E3025"),5.8),rotor);
                dc.PushClip(rotor);
                dc.DrawImage(source,cell);
                dc.Pop();
            });
            return FX.Art(dc =>
            {
                var hair = Geometry.Parse("M128 176Q129 190 122 211Q124 232 105 267Q146 258 158 223L152 199Z");
                dc.DrawGeometry(null,FX.Stroke(Brushes.White,17.5),hair);
                dc.DrawGeometry(FX.ColorBrush("583023"),FX.Stroke(FX.ColorBrush("391C16"),3.5),hair);
                var a = new Point(93,216);
                var b = new Point(117,266);
                dc.DrawLine(new Pen(Brushes.White,24),a,b);
                dc.DrawLine(new Pen(FX.ColorBrush("5A2A19"),13),a,b);
                dc.DrawLine(new Pen(FX.ColorBrush("D3894B"),7),a,b);
                var cut = Geometry.Parse("M0 159H109L119 171L125 191Q148 201 147 223Q146 240 132 246L121 256L121 261Q112 260 107 266L98 277H0Z");
                dc.PushClip(Geometry.Combine(new RectangleGeometry(cell),cut,GeometryCombineMode.Exclude,null));
                dc.DrawImage(source,cell);
                dc.Pop();
            });
        }
    }
}
