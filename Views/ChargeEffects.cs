using System;
using System.Windows;
using System.Windows.Media;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal sealed partial class InteractionAct
    {
        private const string WishStarPath="M0-13.5 4.2-5.8 12.84-4.17 6.8 2.21 7.94 10.92 0 7.15-7.94 10.92-6.8 2.21-12.84-4.17-4.2-5.8Z";
        private const string WishHeartPath="M0 11C-23-3-9-18 0-7C9-18 23-3 0 11Z";
        private static readonly Drawing GoldWish=Wish(true),RedWish=Wish(false);
        private static readonly Point[] Constellation={
            new Point(93,117),new Point(127,68),new Point(178,48),new Point(216,30),
            new Point(266,49),new Point(316,72),new Point(346,131)
        };
        private static readonly Pen SkyRim=FX.Stroke(FX.ColorBrush("FFF2C9"),4);
        private static readonly Pen SkyLine=FX.Stroke(FX.ColorBrush("F7B746"),1.65);

        private static Drawing Wish(bool star)
        {
            return FX.Art(dc=>{
                dc.DrawDrawing(star?FX.Sticker(WishStarPath,"FFD454","C37521",1.6)
                    :FX.Sticker(WishHeartPath,"FF7E77","C45138",1.6));
                dc.DrawEllipse(Brushes.Cornsilk,null,star?new Point(-2.2,-3):new Point(-5,-5),2.2,1.5);
            });
        }

        private void DrawCharge(DrawingContext dc,double t)
        {
            if (_white) StarJar(dc,t);
            else HeartHug(dc,t);
        }

        private static void HeartHug(DrawingContext dc,double t)
        {
            for (int i=0;i<14;i++)
            {
                double u=(t-.079*i)/(1.47+.4*Seed(i+2));
                if (u<=0 || u>=1) continue;
                int side=i%2==0?1:-1;
                double dx=(70+75*Seed(i+4))*(1-Math.Pow(1-u,4))+8*Math.Sin(8*u+i)*u;
                double y=222-166*u*u-31*Math.Sin(Math.PI*u)+40*u*Math.Cos(i);
                FX.Put(dc,i%4==2?FX.Gold:RedWish,217+side*dx,y,
                    (i%3==0?1.13:.71)*(.78+.32*Math.Sin(Math.PI*u)),side*(.22+.26*Math.Sin(7*u+i)),Fade(u,.58));
            }
            double a=Bump(t,.66)+.71*Bump(t-.68,.49)+.56*Bump(t-1.48,.73);
            FX.Put(dc,HeartLight,222,218,55,0,.58*a);
            FX.Put(dc,FX.Gold,235,208,.37+.34*a,.2,.45+.54*a);
            Twinkle(dc,242,205,t-.16,1);Twinkle(dc,201,210,t-.82,-1);
            Twinkle(dc,118,111,t-1.32,-1);Twinkle(dc,307,127,t-1.52,1);
        }

        private static double Cubic(double a,double b,double c,double d,double t)
        {
            double v=1-t;
            return a*v*v*v+3*b*t*v*v+3*c*t*t*v+d*t*t*t;
        }

        private static void StarJar(DrawingContext dc,double t)
        {
            double a=.44+.26*Math.Sin(6*t)+.28*Bump(t,.8);
            FX.Put(dc,Sunlight,215,221,51,0,a);
            FX.Put(dc,GoldWish,215,221,.71+.22*Math.Sin(6*t),0,.74);
            Twinkle(dc,231,212,t-.14,1);
            double fade=1-Ramp(t,2.38,3.11);
            dc.PushOpacity(fade*.8);
            for (int i=1;i<Constellation.Length;i++)
            {
                double p=Ramp(t,.76+.12*i,1.04+.12*i);
                if (p<=0) continue;
                var start=Constellation[i-1];
                var end=start+(Constellation[i]-start)*p;
                dc.DrawLine(SkyRim,start,end);dc.DrawLine(SkyLine,start,end);
            }
            dc.Pop();
            for (int i=0;i<Constellation.Length;i++)
            {
                double p=Ramp(t,.12+i*.14,.86+i*.14);
                if (p<=0) continue;
                var end=Constellation[i];
                int side=i<3?-1:1;
                double x=Cubic(214,220+side*107,220+side*172,end.X,p);
                double y=Cubic(215,254,88,end.Y,p),k=Math.Sin(t*6+i);
                FX.Put(dc,Sunlight,x,y,22,0,.63*fade);
                FX.Put(dc,i%2==0?GoldWish:FX.Gold,x,y,(i==3?1.03:i%2!=0?.4:.68)*(.64+.26*p+.16*k),.24*k,fade);
                if (i%2==0) Twinkle(dc,end.X,end.Y+7,t-.84-i*.14,side);
            }
        }
    }
}
