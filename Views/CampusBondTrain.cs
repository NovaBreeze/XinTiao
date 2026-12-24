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
            private static readonly Drawing Wheel=FX.Art(dc=>{
                Dot(dc,0,0,12,ColorOf("8B5648"),Ink.Brown);
                Dot(dc,0,0,8,ColorOf("FFC367"),Ink.Brown,2);
                LineTo(dc,0,0,0,6,Ivory,3);
                Dot(dc,0,0,3,Ink.Brown);
            });
            private static readonly Drawing Engine=FX.Art(dc=>{
                Box(dc,-61,-25,103,36,9,Red,Ivory,9);
                Box(dc,-57,-62,52,70,6,ColorOf("CD5141"));
                Box(dc,-49,-54,35,31,6,Gradient(0,-52,0,-23,"FFFEF8","FFD169"));
                Box(dc,-64,-68,64,12,6,ColorOf("436C7A"));
                Box(dc,15,-48,22,44,4,ColorOf("355965"));
                Box(dc,10,-51,32,9,4,Gold);
                Box(dc,-6,-28,59,38,7,Gradient(0,-28,0,6,"FFAD76","EF5951","CB483D"));
                for(int j=0;j<2;j++) Box(dc,5+27*j,-29,7,39,2,Gold,Ink.Brown,2);
                Box(dc,-64,6,127,9,4,ColorOf("486875"));
                FX.Put(dc,Charm,-29,-5,13.0/27,.08);
                FX.Put(dc,FX.Glow,56,-14,29,0,.68);
                Dot(dc,55,-14,9,Lemon,Ink.Brown,2);
            });
            private static readonly Brush Steam=ColorOf("DCB885");
            private static readonly Drawing Track=FX.Art(dc=>{
                var wood=ColorOf("E2B677");
                var edge=ColorOf("AB765E");
                for(int j=-10;j<=10;j++) Box(dc,j*36-7,27,14,11,3,wood,edge,1);
                LineTo(dc,-372,29,372,29,ColorOf("A96049"),5);
            });

            private static Drawing Car(Brush color,Brush cabin=null)
            {
                return FX.Art(dc=>{
                    LineTo(dc,-54,7,57,7,Ink.Brown,5);
                    if(cabin!=null)
                    {
                        Box(dc,-39,-48,78,45,8,cabin);
                        for(int d=-1;d<=1;d+=2) Box(dc,d*17-11,-40,22,21,5,Lemon,Ink.Brown,2.1);
                        Box(dc,-44,-54,88,10,5,ColorOf("435E6E"));
                    }
                    Box(dc,-44,-15,88,27,6,color,Ivory,8);
                    Box(dc,-44,-15,88,27,6,color);
                    LineTo(dc,-35,-8,35,-8,Ivory,3);
                });
            }
            private static readonly Drawing[] Cabins={Car(Ink.Blue,ColorOf("FEA08D")),Car(Ink.Mint,Ink.Mint)};
            private static readonly Drawing[] Wagons={Car(Ink.Blue),Car(Ink.Mint),Car(Ink.Rose),Car(Gold)};

            private static void Coach(DrawingContext dc,double x,double t,int j,bool reply)
            {
                dc.PushTransform(new TranslateTransform(x,1.8*Math.Cos(t*8+j)));
                // Each of the four earlier encounters rides home in its own car.
                if(reply)
                {
                    switch(j)
                    {
                        case 1: FX.Put(dc,Rotor,0,-42,.43,3*t); break;
                        case 2: FX.Put(dc,Ice,0,-49,.63,.22); break;
                        case 3: FX.Put(dc,Cup,0,-41,.62,-.24); break;
                        case 4: FX.Put(dc,Parasol,0,-43,.55,-.19); break;
                    }
                }
                dc.DrawDrawing((reply?Wagons:Cabins)[j-1]);
                FX.Put(dc,Wheel,-27,19,1,x/14);
                FX.Put(dc,Wheel,27,19,1,x/14);
                dc.Pop();
            }

            private static void Railway(DrawingContext dc,double t,bool reply)
            {
                int count=reply?Wagons.Length:Cabins.Length;
                double mid=reply?207:112,enter=Out(t/1.77),exit=1-Out((5-t)/1.5);
                double x=mid-(mid+492)*(1-enter)+(489+104*count-mid)*exit+6*Math.Sin(3*t);
                Push(dc,0,1002,1,0,Span(t/5,.08,.9));
                dc.PushClip(new RectangleGeometry(new Rect(-414,-160,828,210)));
                dc.DrawDrawing(Track);
                for(int j=count;j>=1;j--) Coach(dc,x-10-104*j,t,j,reply);
                dc.PushTransform(new TranslateTransform(x,1.5*Math.Sin(9*t)));
                dc.DrawDrawing(Engine);
                FX.Put(dc,Wheel,-42,19,1,x/14);
                FX.Put(dc,Wheel,-12,19,1,x/14);
                FX.Put(dc,Wheel,37,19,1,x/14);
                for(int j=0;j<3;j++)
                {
                    double u=(t*1.03+j/3.0)%1;
                    Push(dc,26-92*u,-62-33*u,1,0,Fade(u));
                    if(j==0) FX.Put(dc,Greetings.Pink,0,0,(12+3*u)/32,.07);
                    else Dot(dc,0,0,7+4*u,Ivory,Steam,1.7);
                    Pop(dc);
                }
                dc.Pop();
                dc.Pop();
                Pop(dc);
            }

            private static void Tickets(DrawingContext dc,double t,bool reply)
            {
                for(int j=0;j<2;j++)
                {
                    double x=j==1?1294:1248,y=j==1?580:555;
                    Flicker(dc,x,y,t,26,1.83,j*.71);
                    Rays(dc,x+25,y-29,-.83,(t-.12-1.25*j)/1.01,Gold);
                }
                for(int k=0;k<8;k++)
                {
                    int d=k%2==1?1:-1;
                    double u=(t+.471*k)%2.47/2.47;
                    double x=1031+d*(303+70*Math.Sin(u*4+k)),y=749-552*u+35*Math.Cos(k);
                    if(d>0 && y>480 && y<694) continue;
                    if(k%3==0) FX.Put(dc,Charm,x,y,19*Bell(u)/27,u*1.5,Fade(u));
                    else ShineAt(dc,x,y,21*Bell(u),Fade(u));
                }
                if(!reply) return;
                for(int i=0;i<3;i++)
                {
                    double u=(t-.35-1.02*i)/1.67;
                    HeartAt(dc,758-76*Bell(u),684-214*u,17+9*Bell(u),.19*Math.Cos(t*5),u,i==1);
                }
            }
        }
    }
}
