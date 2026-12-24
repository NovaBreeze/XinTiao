using System;
using System.Windows;
using System.Windows.Media;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal sealed partial class CampusAct
    {
        internal sealed partial class BondScene
        {
            private static readonly Drawing Cup=FX.Art(dc=>{
                Outline(dc,"M-38 -45L-29 40Q0 53 29 40L38 -45Z",Gradient(-35,0,33,0,"FF8C7D","FFD3BB","F37D77"),Ink.Brown,3.5);
                Dot(dc,0,-44,41,ColorOf("FFDDCC"),Ivory,11,12);
                Dot(dc,0,-44,41,ColorOf("FFA591"),Ink.Brown,3.2,12);
                Path(dc,"M-33 -44Q0 -54 33 -44",null,ColorOf("D26259"),4);
                FX.Put(dc,Charm,0,0,17.0/27,.1);
            });
            private static readonly Pen ThreadInk=FX.Stroke(ColorOf("CD7448"),4.6);

            private static Point OnThread(Point a,Point b,Point c,Point d,double u)
            {
                double v=1-u;
                return new Point(v*v*v*a.X+3*u*v*v*b.X+3*u*u*v*c.X+u*u*u*d.X,
                                 v*v*v*a.Y+3*u*v*v*b.Y+3*u*u*v*c.Y+u*u*u*d.Y);
            }

            private static void Telephone(DrawingContext dc,double t,bool reply)
            {
                double x=1664+14*Math.Cos(4*t),y=754+8*Math.Sin(5*t);
                Point a=new Point(1584,427),b=new Point(1782,422+42*Math.Sin(t*3)),
                    c=new Point(1453,659+23*Math.Sin(t*4)),d=new Point(x-27,y-34);
                var line=new StreamGeometry();
                using(var path=line.Open())
                {
                    path.BeginFigure(a,false,false);
                    path.BezierTo(b,c,d,true,true);
                }
                line.Freeze();
                dc.DrawGeometry(null,BreezeRim,line);
                dc.DrawGeometry(null,ThreadInk,line);
                Dot(dc,a.X,a.Y,6,Gold,Ink.Brown,2);

                // Two short pulses, then one with a tail. The answer travels back along the same string.
                for(int k=0;k<2;k++)
                {
                    double start=k==0 ? .14 : 2.36;
                    for(int j=0;j<3;j++)
                    {
                        double u=(t-start-j*.31)/1.51;
                        if(u<=0 || u>=1) continue;
                        Point p=OnThread(a,b,c,d,reply?1-u:u);
                        if(j<2)
                        {
                            Dot(dc,p.X,p.Y,10*Fade(u),reply?Ink.Rose:Gold,Ivory);
                            continue;
                        }
                        for(int i=1;i<=6;i++)
                        {
                            double v=Clamp(u-i*.026);
                            Point tail=OnThread(a,b,c,d,reply?1-v:v);
                            Dot(dc,tail.X,tail.Y,10-i*.94,reply?Ink.Coral:Ink.Mint,Ivory,2);
                        }
                        if(reply) HeartAt(dc,p.X,p.Y,19,.15,u,false);
                        else FX.Put(dc,Charm,p.X,p.Y,17.0/27,.23,Fade(u));
                    }
                    double h=(t-start+(reply ? .12:-1.31))/.92;
                    Rays(dc,reply?1574:x+33,reply?360:y+47,reply?-.95:.87,h,reply?Ink.Coral:Gold);
                }
                FX.Put(dc,Cup,x,y,1.09,Pi-.68-.05*Math.Sin(4*t));
                if(reply)
                {
                    for(int j=0;j<2;j++)
                    {
                        double u=(t-1.25-j*1.12)/1.75;
                        HeartAt(dc,1606+74*Bell(u),332-149*u,20+12*Bell(u),.19*Math.Cos(5*u),u,j==1);
                    }
                }
                Flicker(dc,1532,423,t,15,1.71,.18);
            }

            private static readonly Drawing Parasol=FX.Art(dc=>{
                Path(dc,"M0 -41V46Q12 68 20 45",null,Ink.Brown,7);
                Outline(dc,"M-61 2Q-53 -45 0 -46Q52 -45 61 2Q45 -10 30 4Q0 -9 -30 4Q-45 -9 -61 2Z",
                    Gradient(0,-44,0,0,"D8FFFF","83C5ED"),Ink.Brown);
                Path(dc,"M-30 2Q-29 -30 0 -46Q29 -30 30 2",null,Ink.Teal,2.7);
                Path(dc,"M-61 2Q-45 -9 -30 4Q0 -9 30 4Q45 -10 61 2",null,Red,5.6);
                Dot(dc,0,-47,6,Red,Ink.Brown,2);
            });
            private static readonly Drawing Duck=FX.Art(dc=>{
                Outline(dc,"M-35 5Q-59 -21 -58 -5Q-56 37 -4 34Q38 33 36 5C72 -56 6 -74 -13 -52Q-39 -36 -27 -7Z",
                    Gradient(0,-51,0,31,"FFF49E","FFC139"),Ink.Brown,3.3);
                Dot(dc,25,-28,4.6,Ink.Brown);
                Dot(dc,26,-30,1.5,Ivory);
                Dot(dc,12,-16,7,Ink.Rose,null,0,4);
                Path(dc,"M42 -23Q75 -19 43 -12Q38 -18 42 -23Z",ColorOf("FF8D45"),Ink.Brown);
                Path(dc,"M-32 -28Q-31 -78 14 -65Q33 -62 39 -42L55 -39Q26 -36 -32 -28Z",Ink.Mint,Ink.Brown,3.3);
                Dot(dc,-3,-66,6,Ink.Mint,Ink.Brown,2);
                Path(dc,"M-31 4Q-20 19 -7 10",null,ColorOf("D87B29"));
            });
            private static readonly Drawing Drop=FX.Art(dc=>{
                Outline(dc,"M0 -16Q-19 6 -7 13Q0 18 7 13Q19 6 0 -16Z",Gradient(0,-12,0,15,"BDF3FF","75BADE"),ColorOf("4A8DB6"),1.7);
                Dot(dc,-4,5,2.6,Ivory);
            });
            private static readonly Brush Pool=ColorOf("3877C2E9"),Ripple=ColorOf("75BFDF"),
                DuckFeet=ColorOf("FF9841"),DuckShadow=ColorOf("386DABC3");
            private static readonly int[] Puddles={111,195,705};

            private static void Shower(DrawingContext dc,double t,bool reply)
            {
                for(int i=0;i<28;i++)
                {
                    double u=(t+.274*i)%1.62/1.62;
                    double x=(i%2==1?715+(i*71)%155:3-(i*39)%99)-46*u,y=30+1071*u+43*Math.Cos(3*i);
                    if(reply && x<175 && y>827) continue;
                    FX.Put(dc,Drop,x,y,.35+.42*(i%4)/3,.17,.82*Fade(u));
                }
                foreach(int x in Puddles)
                {
                    Dot(dc,x,1100,62,Pool,null,0,10);
                    double p=(t+x*.03)%1.46/1.46;
                    Dot(dc,x,1098,4+53*p,null,Ripple,2*Bell(p),2+p*7);
                }
                for(int j=0;j<3;j++)
                {
                    double u=(t-.16-j*1.46)/1.28;
                    if(u<0 || u>=1) continue;
                    if(u<.7) FX.Put(dc,Drop,668-55*Ease(u/.7),270+408*Math.Pow(u/.7,1.6),.94,.17,Ease(u/.09));
                    else
                    {
                        double p=(u-.7)/.3;
                        for(int d=-1;d<=1;d+=2) FX.Put(dc,Drop,613+d*43*Out(p),678-44*Bell(p),.65-.3*p,.17,1-p);
                        ShineAt(dc,613,669,22*Bell(p),1);
                    }
                }
                Flicker(dc,162,291,t,15,1.78,.51);
                Flicker(dc,549,198,t,18,1.96,.27);
                if(!reply) return;
                double phase=Clamp(t/5),dx=-48+212*Out(t/1.69);
                double dy=1055-12*Math.Abs(Math.Sin(10*t))*(1-Ease((t-1.32)/.93))-4*Math.Cos(4*t);
                Push(dc,dx,dy,1+.034*Math.Sin(16*phase),-.06*Math.Cos(11*phase),Span(phase,.04,.9));
                Dot(dc,0,36,59,DuckShadow,null,0,7);
                for(int d=-1;d<=1;d+=2) Dot(dc,d*16,30+(d*Math.Sin(33*phase)+1)*3,12,DuckFeet,Ink.Brown,3,5);
                dc.DrawDrawing(Duck);
                Pop(dc);
                for(int j=0;j<2;j++)
                {
                    double h=(t-1.06-1.35*j)/1.83;
                    HeartAt(dc,dx+21+22*Math.Sin(6*h),dy-87-139*h,19+9*Bell(h),.19,h,j==1);
                }
                Rays(dc,dx-48,dy-52,-2.32,(t-1.23)/.82,Gold);
            }
        }
    }
}
