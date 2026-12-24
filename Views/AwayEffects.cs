using System;
using System.Windows;
using System.Windows.Media;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal sealed partial class InteractionAct
    {
        private static readonly Drawing SleepMark=FX.Art(dc=>{
            var shape=Geometry.Parse("M-7-7Q0-9 7-7L-7 7Q2 6 7 7");
            dc.DrawGeometry(null,FX.Stroke(FX.ColorBrush("FFFDF6"),8.5),shape);
            dc.DrawGeometry(null,FX.Stroke(FX.ColorBrush("B66136"),5),shape);
            dc.DrawGeometry(null,FX.Stroke(FX.ColorBrush("FFC165"),2.65),shape);
        });
        private static readonly Pen SteamEdge=FX.Stroke(FX.ColorBrush("48A45F34"),5.2);
        private static readonly Pen SteamCore=FX.Stroke(FX.ColorBrush("FFF8E4"),3.12);
        private static readonly Pen HeartEdge=FX.Stroke(FX.ColorBrush("82D19156"),5.6);
        private static readonly Pen HeartCore=FX.Stroke(FX.ColorBrush("FFFCEB"),3.1);

        private void PaintAbsence(DrawingContext dc,double t)
        {
            bool rest=Kind==InteractionKind.Away;
            if (!rest || Preview) dc.PushOpacity(1-Ease(1+(t-Duration*.001)/.24));
            if (_white) Tea(dc,t,rest);
            else if (rest) Dream(dc,t);
            else WaveBack(dc,t);
            if (!rest || Preview) dc.Pop();
        }

        private static void Dream(DrawingContext dc,double t)
        {
            // Stagger three marks across the loop. No reset of the figure or caption.
            for (int j=0;j<3;j++)
            {
                double u=(t+5.25-1.6*j)%4.8/4.8;
                FX.Put(dc,SleepMark,133-55*u+7*Math.Sin(6*u+.3),159-107*u-3*Math.Sin(8*u),
                    .45+.64*Ease(u*1.5),-.23+.31*Math.Sin(6*u+.7),Fade(u,.55));
            }
            double a=.5+.5*Math.Sin(t*2*Math.PI/2.4);
            FX.Put(dc,FX.Gold,304,112,.73*(.64+.21*a),-.12,.45+.55*a);
            FX.Put(dc,FX.Gold,319,127,.73*(.46-.08*a),.15,.97-.67*a);
        }

        private static void WaveBack(DrawingContext dc,double t)
        {
            for (int i=0;i<2;i++)
            {
                double age=t-.08-i*.67;
                for (int j=0;j<3;j++) Ray(dc,126,218,-1.77+j*.61,age-.06*j);
                Twinkle(dc,117,207,age-.11,-1);
            }
            for (int j=0;j<5;j++)
            {
                double u=(t-.07-j*.31)/1.81;
                if (u<=0 || u>=1) continue;
                int s=j%2==0?1:-1;
                double x=216+s*(81+28*Math.Sin(Math.PI*.72*u)+6*Math.Cos(7*u+j));
                double y=176-119*u+13*Math.Cos(2*j);
                FX.Put(dc,j==2 || j==3?FX.Gold:FX.Heart,x,y,(j==0?.93:.58)*(.8+.31*Math.Sin(Math.PI*u)),
                    s*(.32+.19*Math.Sin(6*u+j)),Fade(u,.61));
            }
        }

        private static void Blossom(DrawingContext dc,double t,double x,double y,int sign,bool round)
        {
            double u=t/2.5;
            if (u<=0 || u>=1) return;
            FX.Put(dc,round?IdleAct.Daisy:Petal,x+sign*(10*Math.Sin(7*u)+16*u),y+61*u-22*Math.Sin(Math.PI*u),
                round?.64:.96,sign*(.33+u*3.8),Fade(u,.65));
        }

        private static void Tea(DrawingContext dc,double t,bool rest)
        {
            for (int i=0;i<2;i++)
            {
                double u=(t+3.73-i*1.4)%2.8/2.8;
                double k=1.4*Math.PI*u+i*1.1,dx=6*Math.Sin(k);
                var start=new Point((rest?260:267)+i*7+24*(1-(1-u)*(1-u)),239-(rest?33:29)*u);
                var path=new StreamGeometry();
                using (var g=path.Open())
                {
                    g.BeginFigure(start,false,false);
                    g.BezierTo(start+new Vector(11+dx,-6),start+new Vector(3+dx,-14),
                        start+new Vector(14+3*Math.Cos(k),-20),true,true);
                }
                path.Freeze();
                dc.PushOpacity(.88*Fade(u,.51));
                dc.DrawGeometry(null,SteamEdge,path);
                dc.DrawGeometry(null,SteamCore,path);
                dc.Pop();
            }
            if (rest)
            {
                Blossom(dc,(t+.55)%4.8,325,172,1,false);
                Blossom(dc,(t+2.95)%4.8,101,232,-1,false);
                double shine=Bump(t%2.4,1.64);
                FX.Put(dc,FX.Gold,251,254,.73*(.32+.22*shine),.2,shine);
                return;
            }
            SteamHeart(dc,t-.17);
            Blossom(dc,t-.12,99,139,-1,true);
            Blossom(dc,t-.5,88,124,-1,false);
            Blossom(dc,t-.67,338,194,1,false);
            Blossom(dc,t-.95,323,169,1,true);
            Twinkle(dc,275,263,t-.3,1);
            Twinkle(dc,264,142,t-1.67,1);
        }

        private static void SteamHeart(DrawingContext dc,double t)
        {
            double p=t/2.32;
            if (p<=.038 || p>=1) return;
            double sweep=2*Math.PI*Ease((p-.038)/.532);
            var path=new StreamGeometry();
            using (var g=path.Open())
            {
                for (int i=0;i<=60;i++)
                {
                    double a=Math.PI+sweep*i/60;
                    double x=16*Math.Pow(Math.Sin(a),3);
                    double y=-13*Math.Cos(a)+5*Math.Cos(2*a)+2*Math.Cos(3*a)+Math.Cos(4*a);
                    var point=new Point(287+16*p+.79*x,214-12*p-32*p*p+.79*y);
                    if (i==0) g.BeginFigure(point,false,false);
                    else g.LineTo(point,true,true);
                }
            }
            path.Freeze();
            dc.PushOpacity(Fade(p,.59));
            dc.DrawGeometry(null,HeartEdge,path);
            dc.DrawGeometry(null,HeartCore,path);
            dc.Pop();
            Twinkle(dc,306,194,t-1.1,1);
        }
    }
}
