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
            private static void Curve(DrawingContext dc,double x,double y,double r,double start,double sweep,Brush color,double width)
            {
                dc.PushTransform(new TranslateTransform(x,y));
                Arc(dc,r,start,sweep,FX.Stroke(Ivory,width+4),FX.Stroke(color,width));
                dc.Pop();
            }

            private static readonly Drawing Print=FX.Art(dc=>{
                var rim=ColorOf("AC5045");
                Outline(dc,"M-23 3 C-31 11 -26 28 -14 25 Q0 21 14 25 C26 28 31 11 23 3 Q0 -28 -23 3 Z",
                    Gradient(0,-8,1,26,"FFC4B4","FF8385"),rim,2.7);
                for(double i=-1.5;i<2;i++)
                {
                    double x=i*19,y=Math.Abs(i)>1?-10:-24;
                    Dot(dc,x,y,12,Ivory,null,0,14);
                    Dot(dc,x,y,8,Ink.Rose,rim,2.6,10);
                }
                Dot(dc,-11,6,3,Ivory);
            });

            internal void Paw(DrawingContext dc,double age,int index)
            {
                double u=age/1.58,d=index%2==0?-1:1;
                if (u<0 || u>=1) return;
                double x=340+d*(233+85*Out(u)),y=502-276*u-40*Bell(u);
                FX.Put(dc,Print,x,y,.65+.49*Bell(u)+.3*Bell(u*4),d*(.34+.2*Math.Sin(Tau*u)),Fade(u));
                ShineAt(dc,x-52*d,y+31,18*Bell(u),1);
                double h=u*2.26;
                if(h>=1) return;
                Push(dc,223,65,1,-.21,Span(h,.13,.65));
                double a=Pi*1.22+.5*h;
                Curve(dc,5,75,122,a,.71,Ink.Rose,8);
                ShineAt(dc,5+122*Math.Cos(a+.71),75+122*Math.Sin(a+.71),20*Bell(h),1);
                Pop(dc);
                Rays(dc,d<0?240:454,562,d<0?Pi:0,h,Ink.Rose);
            }

            private static readonly Drawing Fruit=FX.Art(dc=>{
                Outline(dc,"M-5 -26 Q-51 -20 -52 -57 Q-14 -64 -5 -26 M0 -26 Q14 -74 48 -58 Q43 -26 0 -26",
                    ColorOf("93CF81"),ColorOf("578447"));
                Outline(dc,"M0 -34 C-66 -62 -67 27 0 44 C62 30 66 -54 0 -34Z",
                    Gradient(0,-35,0,42,"FFF3CF","FFB3A5","FF7278"),ColorOf("B75251"),3.4);
                Path(dc,"M0 -34 Q13 -28 11 -11",null,ColorOf("FF9286"),3);
                for(int d=-1;d<=1;d+=2)
                {
                    Dot(dc,17*d,1,3.4,Ink.Brown,null,0,5);
                    Dot(dc,26*d,10,7,ColorOf("FF7975"),null,0,3);
                }
                Path(dc,"M-5 6 Q1 12 6 6",null,Ink.Brown,2.7);
                Dot(dc,-25,-19,6,Ivory,null,0,4);
            });
            private static readonly Pen RippleRim=FX.Stroke(Ivory,8),Ripple=FX.Stroke(Ink.Rose,4);

            internal void Peach(DrawingContext dc,double t)
            {
                double u=Out((t-.05)/.62);
                for(int j=0;j<2;j++)
                {
                    double a=(t-.06-j*.26)/.74;
                    if (a<=0 || a>=1) continue;
                    double r=11+Out(a)*34;
                    dc.PushOpacity(.84*Bell(a));
                    dc.DrawEllipse(null,RippleRim,new Point(883,471),r,r);
                    dc.DrawEllipse(null,Ripple,new Point(883,471),r,r);
                    dc.Pop();
                }
                double x=904+201*u+6*Math.Sin(8*t),y=461-151*u-43*Bell(u)+13*Math.Sin(6*t);
                FX.Put(dc,Fruit,x,y,(.38+.74*u+.27*Bell(u))*Span(t/2.15,.1,.84),.22*Math.Sin(t*6));
                Rays(dc,x+24,y-33,-.7,(t-.3)/.85,Gold);
                Flicker(dc,x+55,y+33,t,19,1,.26);
            }

            private static readonly Drawing Bird=FX.Art(dc=>{
                var rim=ColorOf("38728A");
                Outline(dc,"M-30 7 L-69 0 L-60 23 L-66 33 L-24 32Z",Ink.Aqua,rim);
                Outline(dc,"M-41 9 C-40 -52 23 -57 35 -13 C58 59 -43 56 -41 9Z",
                    Gradient(0,-40,0,30,"82D7EE","B6E5ED","FFFCF2"),rim);
                Dot(dc,16,-10,5,Ink.Brown);
                Dot(dc,17,-12,1.9,Ivory);
                Dot(dc,13,3,9,Ink.Rose,null,0,5);
            });
            private static readonly Drawing Plumage=FX.Art(dc=>
                Outline(dc,"M8 2 Q-31 -34 -40 -9 Q-37 13 -6 16 Q10 16 8 2",Ink.Sky,ColorOf("38728A")));
            private static readonly Drawing Beak=FX.Art(dc=>Path(dc,"M33 -5 L55 -9 L40 0 L54 9 L32 7Z",Gold,Warm,2.6));

            internal void Listen(DrawingContext dc,double t)
            {
                double u=Span(t/2.24,.18,.8),x=1037-65*(1-u),y=421+12*Math.Cos(10*t)-18*Bell(t/2.24);
                Push(dc,x,y,u,-.05+.09*Math.Cos(10*t),1);
                dc.DrawDrawing(Bird);
                dc.PushTransform(new ScaleTransform(1,(8+6*Math.Sin(20*t))/9));
                dc.DrawDrawing(Beak);
                dc.Pop();
                FX.Put(dc,Plumage,-23,9,1,.4+.5*Math.Cos(28*t));
                Pop(dc);
                for(int i=0;i<3;i++)
                {
                    double p=(t-.2-i*.43)/.77;
                    if (p<=0 || p>=1) continue;
                    Push(dc,x+64+46*p,y,1,.23,Bell(p));
                    Curve(dc,0,0,14+p*15,-.73,1.46,Ink.Aqua,7);
                    Pop(dc);
                }
                FX.Put(dc,Notes[1],990,y-75,.78,-.12,.95*u);
                ShineAt(dc,992,y+79,17*u,1);
            }

            internal void Bear(DrawingContext dc,double t)
            {
                for(int j=0;j<4;j++)
                {
                    double u=(t-.11-.39*j)/1.22,s=j%2==0?-1:1;
                    if(u<0 || u>=1) continue;
                    FX.Put(dc,j==1?Greetings.Heart:Greetings.Pink,269+s*(118+197*Out(u)),621-319*u-28*Bell(u),
                        (22+13*Bell(u))/32,s*.23+.17*Math.Sin(u*Tau),Fade(u));
                }
                for(int i=0;i<3;i++)
                {
                    double u=(t-.03-.88*i)/.79;
                    if(u<0 || u>1) continue;
                    for(int d=-1;d<=1;d+=2)
                    {
                        Push(dc,265+d*(182-26*Bell(u)),587,1,0,Bell(u));
                        for(int j=0;j<2;j++) Curve(dc,28*d,0,33+20*j,(d<0?Pi:0)-.63,1.26,Ink.Rose,6);
                        Pop(dc);
                    }
                    FX.Put(dc,FX.Glow,267,587,57*Bell(u)+1,0,.5);
                    ShineAt(dc,289,570,19*Bell(u),1);
                }
            }
        }
    }
}
