using System;
using System.Windows;
using System.Windows.Media;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal sealed partial class InteractionAct
    {
        private static readonly Drawing CoralWing=Wing("993D40","FA8179","FFCE73");
        private static readonly Drawing MintWing=Wing("306D76","60CFCE","BAF6D8");
        private static readonly Drawing CoralBody=ButterflyBody("993D40");
        private static readonly Drawing MintBody=ButterflyBody("306D76");
        private static readonly Drawing MintDot=FX.Art(dc=>dc.DrawEllipse(FX.ColorBrush("9BE8DB"),
            FX.Stroke(FX.ColorBrush("589F97"),1.2),new Point(),3.3,3.3));

        private static Drawing Wing(string border,string middle,string pale)
        {
            return FX.Art(dc=>{
                dc.DrawDrawing(FX.Sticker("M0 2C9-1 20 5 14 12C8 20 3 11 0 4Z",pale,border,1.65));
                dc.DrawEllipse(FX.ColorBrush(middle),null,new Point(9,8),3.4,3.2);
                dc.DrawEllipse(Brushes.Cornsilk,null,new Point(9.4,7),1.4,1.4);
                dc.DrawDrawing(FX.Sticker("M.4 1.8C2-10 15-26 21-18C25-13 23-4 16 1Q9 6 .4 1.8Z",middle,border,1.8));
                dc.DrawGeometry(FX.ColorBrush(pale),null,Geometry.Parse("M4 0Q8-13 15-13Q17-8 4 0Z"));
                dc.DrawEllipse(Brushes.Cornsilk,null,new Point(18,-9.7),1.8,2.3);
                dc.DrawEllipse(Brushes.Cornsilk,null,new Point(17,-15.9),2.25,2.05);
                dc.DrawGeometry(null,FX.Stroke(Brushes.Cornsilk,1.6),Geometry.Parse("M2 1Q12-2 15-6"));
            });
        }

        private static Drawing ButterflyBody(string border)
        {
            return FX.Art(dc=>{
                var outline=FX.Stroke(FX.ColorBrush(border),1.5);
                var antennae=Geometry.Parse("M-5-11Q0-10 0-4Q0-11 5-11");
                dc.DrawGeometry(null,FX.Stroke(Brushes.FloralWhite,3.5),antennae);
                dc.DrawGeometry(null,outline,antennae);
                dc.DrawEllipse(FX.ColorBrush("FFC06D"),outline,new Point(0,2),2,8);
                dc.DrawEllipse(FX.ColorBrush("84402A"),null,new Point(0,-5),3,3);
            });
        }

        private static void Butterfly(DrawingContext dc,bool white,double width)
        {
            for (int s=-1;s<=1;s+=2)
            {
                dc.PushTransform(new ScaleTransform(s*width,1+.04*(width-1)));
                dc.DrawDrawing(white?MintWing:CoralWing);
                dc.Pop();
            }
            dc.DrawDrawing(white?MintBody:CoralBody);
        }

        private double _entered;
        private Point _origin;
        private Point Perch
        {
            get
            {
                if (_campus!=null) return _campus.ToStage(CampusAct.Reaction.Fan);
                return _white ? new Point(295,163) : new Point(130,134);
            }
        }

        private void Aim(Point point,double t)
        {
            if (_flight.Count==0 || t-_lastMove>.46)
            {
                _origin=ButterflyAt(t);
                _entered=t;
                _flight.Clear();
            }
            _flight.Add(new TrailPoint(point,t));
            while (_flight.Count>2 && (_flight[1].At<t-.7 || _flight.Count>32)) _flight.RemoveAt(0);
        }

        private double LandingAge(double t) { return _lastMove<0?t-(_campus!=null?2.53:3.48):t-_lastMove-1.55; }
        private double Settled(double t)
        {
            if (_lastMove>=0) return Ramp(t-_lastMove,.38,1.55);
            return _campus!=null ? Ramp(t,2.1,2.48)*(1-Ramp(t,4.15,4.6)) : Ramp(t,2.95,3.48);
        }

        private Point ScriptedFlight(double t)
        {
            if (_campus!=null) return _campus.ToStage(CampusAct.Reaction.Flight(t));
            double a=Math.Min(1,t/2.05);
            double start=_white?57:373,end=_white?361:71,high=_white?103:128;
            if (t<2.05)
                return new Point(start+(end-start)*Ease(a),43+high*(2*a-1)*(2*a-1)+13*Math.Sin(4*Math.PI*a+.5));
            var target=Perch;
            double b=Ramp(t,2,3.48);
            return new Point(target.X+(_white?1:-1)*((_white?66:59)*(1-b)+30*Math.Sin(2*Math.PI*b)),
                (43+high+13*Math.Sin(.5))*(1-b)+target.Y*b-74*Math.Sin(Math.PI*b)+25*Math.Sin(2*Math.PI*b));
        }

        // A short delay gives the butterfly a floating follow-through. Once the
        // pointer pauses, arc back to the net or flower on the current drawing.
        private Point ButterflyAt(double t)
        {
            if (_flight.Count==0) return ScriptedFlight(t);
            if (t<_entered) return _origin;
            int i=_flight.Count-1;
            double sample=t-.09;
            while (i>0 && _flight[i].At>sample) i--;
            var p=_flight[i].Position;
            if (i+1<_flight.Count)
            {
                var next=_flight[i+1];
                double a=Math.Max(0,sample-_flight[i].At)/Math.Max(.001,next.At-_flight[i].At);
                p+=(next.Position-p)*a;
            }
            double u=Settled(t),curve=Math.Sin(Math.PI*u);
            p+=(Perch-p)*u;
            p.X+=(_white?27:-27)*curve;
            p.Y+=-56*curve+6*Math.Sin(t*13)*(1-u);
            double across=Ramp(113-Math.Abs(p.X-216),0,60)*Ramp(p.Y,57,103)*(1-Ramp(p.Y,198,269));
            // Avoid the eyes in flight, but land at the exact prop anchor.
            p.Y-=.83*(p.Y-57)*across*(1-u);
            double entry=Ease((t-_entered)/.28);
            p=_origin+(p-_origin)*entry;
            p.Y-=23*Math.Sin(Math.PI*entry);
            return new Point(Math.Min(398,Math.Max(34,p.X)),Math.Min(356,Math.Max(31,p.Y)));
        }

        private void DrawChase(DrawingContext dc,double t)
        {
            var body=GardenMotion(t);
            double settle=Settled(t),land=LandingAge(t);
            // Cancel the figure's translation for the airborne trail. When it
            // lands, the butterfly shares the tiny breathing motion of the prop.
            dc.PushTransform(new TranslateTransform(-body.OffsetX,-body.OffsetY));
            for (int i=1;i<13;i++)
            {
                double h=t-.032*i;
                if (h<0 || (_flight.Count>0 && h<_entered)) continue;
                double a=(1-i/13.0)*(1-Settled(h));
                if (a<.04) continue;
                Point dot=ButterflyAt(h);
                FX.Put(dc,i%4==0?FX.Gold:_white?MintDot:Glimmer,dot.X,dot.Y+4*Math.Sin(i+t*4),.35+.35*a,.26*i,.9*a);
            }
            var pos=ButterflyAt(t);
            double x=pos.X+body.OffsetX*settle,y=pos.Y+body.OffsetY*settle;
            if (land>=0)
            {
                FX.Put(dc,_white?MintLight:Sunlight,x,y+9,37,0,.32+.25*Math.Sin(5*t));
                Twinkle(dc,x,y-12,land,_white?1:-1);
                FX.Put(dc,FX.Gold,x+(_white?27:-27),y-10,.4+.1*Math.Sin(t*6),-.13,.53+.46*Math.Sin(t*6));
            }
            double scale=(_white?1.06:1.14)-.29*settle;
            double angle=(_white?.25:-.25)+.22*Math.Sin(6*t)*(1-settle);
            double cos=scale*Math.Cos(angle),sin=scale*Math.Sin(angle);
            dc.PushTransform(new MatrixTransform(cos,sin,-sin,cos,x,y));
            Butterfly(dc,_white,.27+.73*(.5+.5*Math.Cos(24*t-15*Math.Max(0,land)+(_white?1:0))));
            dc.Pop();dc.Pop();
        }
    }
}
