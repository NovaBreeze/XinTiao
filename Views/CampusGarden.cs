using System;
using System.Windows;
using System.Windows.Media;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal sealed partial class CampusAct
    {
        internal sealed partial class Reaction
        {
            internal static readonly Point Fan=new Point(164,464);

            internal static Point Flight(double t)
            {
                double u=Clamp(t/2.53),fly=1-Ease(u),lift=Out((t-4.36)/1.1);
                return new Point(Fan.X+fly*(-68-135*Math.Sin(u*Tau+.38)+88*Bell(u))-177*lift,
                    Fan.Y-291*fly+fly*104*Math.Sin(u*8.4)-155*lift);
            }

            private static readonly Drawing Wing=FX.Art(dc=>{
                Outline(dc,"M1 0 C-43 -2 -54 33 -31 34 C-14 36 -2 24 1 0Z",ColorOf("FFABB6"),ColorOf("88496E"));
                Outline(dc,"M-1 8 C-67 -3 -75 -65 -40 -51 C-22 -46 -4 -26 -1 8Z",
                    Gradient(0,-47,-12,2,"C7ADFF","FFB1CB","FFD9AA"),ColorOf("824D80"));
                Dot(dc,-38,-31,8,Ivory);
                Dot(dc,-25,-16,4,ColorOf("FFFBE4"));
                Dot(dc,-25,21,5,ColorOf("FFFAAC"));
                Path(dc,"M-2 -8 Q-6 -26 -17 -26",null,ColorOf("613442"),3);
            });
            private static readonly Drawing Body=FX.Art(dc=>{
                var brown=ColorOf("68364F");
                Dot(dc,0,3,5,brown,null,0,14);
                Dot(dc,0,-10,6,brown);
            });

            internal void Butterfly(DrawingContext dc,double t,Point p,double rest,double landing,bool following)
            {
                if (!following)
                {
                    for(int i=1;i<=9;i++)
                    {
                        double a=t-i*.081;
                        if (a<=0 || a>=2.23) continue;
                        Point dot=Flight(a);
                        Dot(dc,dot.X,dot.Y,5.5-i*.4,i%2==1?Gold:Ink.Rose,Ivory,1);
                    }
                }
                double phase=t*19.4-12*(following?Math.Max(0,landing):Math.Min(2,Math.Max(0,t-2.38)));
                double width=.26+.74*(.5+.5*Math.Cos(phase));
                Push(dc,p.X,p.Y,1.19*(following?1:Span(t/5,.08,.93)),-.12+.38*(1-rest)*Math.Sin(5*t),1);
                for(int d=-1;d<=1;d+=2)
                {
                    dc.PushTransform(new ScaleTransform(d*width,1));
                    dc.DrawDrawing(Wing);
                    dc.Pop();
                }
                dc.DrawDrawing(Body);
                Pop(dc);
                Flicker(dc,p.X-66,p.Y-18,t,20,1.43,.22);
                Flicker(dc,p.X+60,p.Y-57,t,16,1.8,.89);
                Rays(dc,111,447,-2.58,(landing+.17)/.74,Gold);
            }

            private static readonly Drawing Petal=FX.Art(dc=>
                Outline(dc,"M0 1 Q-24 -16 -7 -35 L0 -29 L7 -35 Q24 -16 0 1Z",
                    Gradient(0,-34,3,-3,"FFF6ED","FFB5BD","F96D87"),ColorOf("D47278"),2.1));

            private static readonly Drawing Sakura=FX.Art(dc=>{
                for(int j=0;j<5;j++) FX.Put(dc,Petal,0,0,1,j*Tau/5);
                Dot(dc,0,0,6,Gold,Warm,1.6);
                for(int j=0;j<5;j++) Dot(dc,Math.Sin(Tau*j/5)*9,Math.Cos(Tau*j/5)*9,2.4,Lemon);
            });

            internal void Envelope(DrawingContext dc,double t)
            {
                // Fan out first, so the blossoms rise alongside the face, clear of the eyes.
                for(int j=0;j<22;j++)
                {
                    double d=j%2==0?-1:1,u=(t-j*.085)/2.07;
                    if(u<=0 || u>=1) continue;
                    double x=1046+d*(Out(1.68*u)*(328+61*Math.Sin(1.99*j))+36*Math.Sin(10*u+j)*Out(u*3));
                    double y=658-4*Bell(u*.84)*(61+34*Math.Cos(j*2.37))*Ease((Math.Abs(x-1046)-92)/174)+373*u*u;
                    FX.Put(dc,j%3==0?Sakura:Petal,x,y,.66+.39*Math.Sin(j*2.31),d*(u*5+j),Span(u,.09,.64));
                    if(j%3==0) ShineAt(dc,x+28*d,y+47,17*Bell(u),1);
                }
                Flicker(dc,1049,716,t,22,1.29,.21);
            }

            internal void Scatter(DrawingContext dc,Point p,double age,int index)
            {
                double u=age/1.21;
                if(u<=0 || u>=1) return;
                FX.Put(dc,index%3==0?Sakura:Petal,p.X+38*Math.Sin(4*u+index),p.Y-44*Bell(u)+187*u*u,
                    .88,index+4*u,Span(u,.07,.67));
            }

            internal void Medal(DrawingContext dc,double t)
            {
                double u=t-.06;
                if(u<=0) return;
                double a=Span(u/3.12,.11,.71);
                FX.Put(dc,FX.Glow,1511,592,113,0,.66);
                FX.Put(dc,Charm,1511,592,(26+6*Bell(u/.81))/27,0,.89*a);
                for(int i=0;i<10;i++)
                {
                    double angle=Tau*i/10-.76,r=56+Out(u/.66)*(42+24*Math.Cos(i*5.22))+Math.Sin(5*u+i)*8;
                    double x=1511+r*Math.Cos(angle),y=592+r*Math.Sin(angle);
                    if(i%3==1) FX.Put(dc,Charm,x,y,(13+8*Bell(u/.71))*a/27,.35*Math.Sin(4*u+i));
                    else ShineAt(dc,x,y,(12+8*Math.Sin(7*u+i))*a,1);
                }
                for(int j=0;j<6;j++)
                {
                    double v=(u-j*.195)/1.84;
                    if(v>0 && v<1) FX.Put(dc,Charm,1553+96*Bell(v)-190*v,525-404*v,21*Fade(v)/27,v*3);
                }
            }
        }
    }
}
