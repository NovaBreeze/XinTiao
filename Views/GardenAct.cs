using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal sealed partial class InteractionAct
    {
        private readonly List<TrailPoint> _flight, _flowers;
        private double _lastMove=-1;
        private struct TrailPoint
        {
            internal readonly Point Position;
            internal readonly double At;
            internal readonly int Index;
            internal TrailPoint(Point point,double time,int index=0)
            {
                Position=point;
                At=time;
                Index=index;
            }
        }

        private bool _landed;
        internal bool TryLanding(double age)
        {
            if (_landed || Preview || Kind!=InteractionKind.Chase || LandingAge(age)<0) return false;
            _landed=true;
            return true;
        }
        internal bool GardenPointer { get { return Kind==InteractionKind.Chase || Kind==InteractionKind.Bloom; } }
        internal int TailMilliseconds { get { return Kind==InteractionKind.Chase ? 2850 : 2050; } }


        internal string GardenLine(double age)
        {
            if (_campus!=null)
            {
                if (Kind==InteractionKind.Chase && LandingAge(age)>=0) return "嘘，停在扇子上啦。";
                return Line;
            }
            if (Kind==InteractionKind.Chase && LandingAge(age)>=0)
                return _white ? "花上又开了一朵。" : "嘘，它停好啦！";
            return Line;
        }

        // Only the two pointer-following tap animations accept local points. Store
        // a bounded trail for drawing and drop it when the pose ends.
        internal bool Follow(Point point,double t)
        {
            if (!GardenPointer || Preview || Finished) return false;
            var trail=_flight ?? _flowers;
            if (trail.Count>0)
            {
                double distance=(trail[trail.Count-1].Position-point).Length;
                if (distance<3 || (_flowers!=null && distance<14 && t-_lastMove<.16)) return false;
            }
            if (_flight!=null) Aim(point,t);
            else Scatter(point,t);
            _lastMove=t;
            return true;
        }

        private Matrix GardenMotion(double t)
        {
            double dx=0,lift=.95*Math.Sin(t*2.65+(_white?.5:0));
            if (Kind==InteractionKind.Chase)
            {
                Point pos=ButterflyAt(t);
                double land=LandingAge(t),settle=Settled(t);
                dx=Math.Max(-1,Math.Min(1,(pos.X-216)/140))*(_white?3.2:7)*(1-.5*settle);
                lift+=Bump(t,.45)*(_white?2.6:5)+Bump(land+.24,.45)*(_white?1.6:4.4);
                if (!_white) lift+=(1-settle)*2.25*Bump(t%.69,.45);
            }
            else if (Kind==InteractionKind.Bloom)
            {
                foreach (double burst in Bursts) lift+=Bump(t-burst,.46)*(_white?2.15:4.65);
            }
            else
            {
                dx=-Bump(t,.41)*1.8;
                lift+=Bump(t,.45)*(_white?4:6);
            }
            return new Matrix(1,0,0,1,dx,-lift);
        }

        private static double Ramp(double value,double from,double to)
        {
            return Ease((value-from)/(to-from));
        }

        private static Drawing GardenGlow(Color color)
        {
            return FX.Art(dc=>{
                var fill=new RadialGradientBrush(Color.FromRgb(255,253,218),Color.FromArgb(0,color.R,color.G,color.B));
                fill.GradientStops.Add(new GradientStop(Color.FromArgb(181,color.R,color.G,color.B),.32));
                dc.DrawEllipse(fill,null,new Point(),1,1);
            });
        }

        private static readonly Drawing Sunlight=GardenGlow(Color.FromRgb(255,218,102));
        private static readonly Drawing MintLight=GardenGlow(Color.FromRgb(187,255,242));
        private static readonly Drawing HeartLight=GardenGlow(Color.FromRgb(255,160,143));
    }
}
