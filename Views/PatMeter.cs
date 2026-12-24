using System;
using System.Windows;
using System.Windows.Media;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    // The approved artwork uses an 84 x 168 arc on a 280 x 312 portrait stage.
    // Keep this layer independent of the sprite's breath, tilt and hit testing.
    public sealed class PatMeter : FrameworkElement
    {
        private const double Scale = 280*.23/84;
        private static readonly Brush Paper = FX.ColorBrush("FFF6E5");
        private static readonly Brush Highlight = FX.ColorBrush("FFF1AD");
        private static readonly Pen Sticker = FX.Stroke(FX.ColorBrush("FFFEFA"),5);
        private static readonly Pen Edge = FX.Stroke(FX.ColorBrush("94502F"),1.65);
        private static readonly Pen Shine = FX.Stroke(FX.ColorBrush("BFFFFFFF"),1.6);
        private static readonly Brush Track = Gradient("F3D1AF","FFE8CE","F8D9BC");
        private static readonly Brush Sherbet = MakeFill();
        private static readonly Drawing Heart = MakeHeart();
        private static readonly Drawing Glint = FX.Art(dc=>dc.DrawGeometry(Brushes.FloralWhite,null,
            Geometry.Parse("M0 -6Q.5 -1 5 0Q.6 .7 0 6Q-.5 .8 -5 0Q-.7 -.8 0 -6Z")));

        private double _value, _age, _bend;
        private bool _full, _campus;

        private static Brush Gradient(string top,string middle,string bottom)
        {
            var brush=new LinearGradientBrush(Tint(top),Tint(bottom),90);
            brush.GradientStops.Add(new GradientStop(Tint(middle),.5));
            brush.Freeze();
            return brush;
        }

        private static Color Tint(string hex)
        {
            return ((SolidColorBrush)FX.ColorBrush(hex)).Color;
        }

        private static Brush MakeFill()
        {
            var brush=new LinearGradientBrush(Tint("E94F53"),Tint("FFDA6B"),new Point(0,157),new Point(0,20));
            brush.MappingMode=BrushMappingMode.Absolute;
            brush.GradientStops.Add(new GradientStop(Tint("FF745F"),.36));
            brush.GradientStops.Add(new GradientStop(Tint("FF9957"),.72));
            brush.Freeze();
            return brush;
        }

        private static Drawing MakeHeart()
        {
            return FX.Art(dc=>{
                var heart=Geometry.Parse("M0 12.9 C-3.9 10 -15 3 -14.5 -5 Q-14 -12.8 -6.5 -12 Q-2 -11.9 0 -8.2 Q2 -12.1 6.5 -12 Q14 -12.5 14.5 -5 C15.1 2.9 4 10 0 12.9Z");
                dc.DrawGeometry(Paper,FX.Stroke(Brushes.FloralWhite,6),heart);
                dc.DrawGeometry(Gradient("FFAAA1","FF746C","E74643"),FX.Stroke(FX.ColorBrush("923D2A"),1.85),heart);
                dc.DrawGeometry(null,FX.Stroke(Brushes.White,2.7),Geometry.Parse("M-10 -4 Q-10 -8.6 -6 -8.2"));
                dc.DrawEllipse(Brushes.MistyRose,null,new Point(-9.2,.2),1.15,1.15);
                dc.DrawGeometry(null,FX.Stroke(FX.ColorBrush("A6F8494E"),1.5),Geometry.Parse("M3.5 6Q10 1.6 11 -3"));
            });
        }

        internal void Show(double value,double age,bool full,bool campus)
        {
            // No need to rebuild the strip during the stationary grace period.
            if (IsVisible && age>.8 && _age>.8 && Math.Abs(value/100-_value)<.0001 && _campus==campus) return;
            _value=value/100;
            _age=age;
            _full=full;
            _campus=campus;
            double k=Math.Min(1,age/.45);
            _bend=2.2*_value+6.4*Math.Sin(k*2*Math.PI)*(1-k)*(1-k);
            Visibility=Visibility.Visible;
            InvalidateVisual();
        }

        private struct Section
        {
            internal Point Center;
            internal Vector Normal;
            internal double Radius;

            internal Section(double t,double bend)
            {
                double s=1-t,a=5-bend,b=2-bend;
                Center=new Point(45*s*s*s+3*a*t*s*s+3*b*s*t*t+55*t*t*t,
                    155*s*s*s+318*t*s*s+153*s*t*t+19*t*t*t);
                Normal=new Vector(49*s*s+110*s*t+32*t*t,(a-45)*s*s+2*(b-a)*s*t+(55-b)*t*t);
                Normal.Normalize();
                Radius=2.1+5.85*t*t*(1.5-.5*t);
            }

            internal Point Side(double width) { return Center+Normal*width; }
            internal Point Tip(double length) { return Center+new Vector(Normal.Y,-Normal.X)*length; }
        }

        // Build both edges along the curve normal so the fill follows the arc even
        // while it flexes. Close each end with a small rounded cap.
        private StreamGeometry Strip(double until,double extra)
        {
            int count=Math.Max(1,(int)Math.Ceiling(32*until));
            var geometry=new StreamGeometry();
            using (var g=geometry.Open())
            {
                var start=new Section(0,_bend);
                g.BeginFigure(start.Side(-start.Radius-extra),true,true);
                for(int i=1;i<=count;i++)
                {
                    var p=new Section(until*i/count,_bend);
                    g.LineTo(p.Side(-p.Radius-extra),true,true);
                }
                var end=new Section(until,_bend);
                g.QuadraticBezierTo(end.Tip(3.4),end.Side(end.Radius+extra),true,true);
                for(int i=count-1;i>=0;i--)
                {
                    var p=new Section(until*i/count,_bend);
                    g.LineTo(p.Side(p.Radius+extra),true,true);
                }
                g.QuadraticBezierTo(start.Tip(-(start.Radius+extra)*1.75),start.Side(-start.Radius-extra),true,true);
            }
            geometry.Freeze();
            return geometry;
        }

        private void Spark(DrawingContext dc,Point p,double delay,double dx,double dy,double scale)
        {
            double u=(_age-delay)/.65;
            if (u<=0 || u>=1) return;
            double a=Math.Sin(Math.PI*u);
            FX.Put(dc,Glint,p.X+dx*u,p.Y+dy*u,scale*a,.14*u,a);
        }

        protected override void OnRender(DrawingContext dc)
        {
            double fade=_full?Math.Max(0,Math.Min(1,(_age*1000-PatCharge.PopMilliseconds)/PatCharge.FadeMilliseconds)):0;
            dc.PushOpacity(1-fade);
            dc.PushTransform(new TranslateTransform(280*(_campus?.037:.076),312*(_campus?.156:.212)-5*fade));
            dc.PushTransform(new ScaleTransform(Scale,Scale));
            var frame=Strip(1,2.8);
            dc.DrawGeometry(Paper,Sticker,frame);
            dc.DrawGeometry(Paper,Edge,frame);
            dc.DrawGeometry(Track,null,Strip(1,0));
            if (_value>0) dc.DrawGeometry(Sherbet,null,Strip(_value,0));
            var gleam=new StreamGeometry();
            using(var g=gleam.Open())
            {
                for(int i=0;i<=24;i++)
                {
                    var p=new Section(.065+.93*i/24,_bend);
                    var point=p.Side(-.6*p.Radius);
                    if (i==0) g.BeginFigure(point,false,false);
                    else g.LineTo(point,true,true);
                }
            }
            gleam.Freeze();
            dc.DrawGeometry(null,Shine,gleam);
            var tip=new Section(_value,_bend);
            double angle=Math.Atan2(tip.Normal.Y,tip.Normal.X);
            double light=Math.Min(1,Math.Min(_value*25,(1-_value)*24));
            if (light>0)
            {
                FX.Put(dc,FX.Glow,tip.Center.X,tip.Center.Y,13,0,.68*light);
                dc.PushTransform(new RotateTransform(angle*180/Math.PI,tip.Center.X,tip.Center.Y));
                dc.PushOpacity(light);
                dc.DrawEllipse(Highlight,null,tip.Center,tip.Radius+.1,1.65);
                FX.Put(dc,Glint,tip.Center.X,tip.Center.Y);
                dc.Pop();dc.Pop();
            }
            double pop=_full?Math.Sin(Math.PI*Math.Min(1,_age/.43)):0;
            FX.Put(dc,Heart,55,19,1+.28*pop,(32+12*pop)*Math.PI/180);
            Spark(dc,tip.Center,.055,_full?-24:-14,_full?-21:-16,_full?1.65:1.1);
            Spark(dc,tip.Center,.11,_full?15:8,_full?-31:-21,_full?1.25:.75);
            dc.Pop();dc.Pop();dc.Pop();
        }
    }
}
