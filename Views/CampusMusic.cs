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
            private static readonly int[] Keys={1,3,6,8,4,5,2,7,0,4,6,8,2,4,6,9};
            private static readonly int[] KeyX={686,709,734,758,781,804,826,849,872,895};
            internal static int KeyCount { get { return Keys.Length; } }
            private static readonly Drawing[] Notes={Note(Gold),Note(Ink.Rose),Note(Ink.Sky)};

            private static Drawing Note(Brush color)
            {
                return FX.Art(dc=>{
                    Outline(dc,"M-3 -30 Q11 -24 22 -19 Q31 -11 24 -2 Q21 -11 7 -12 L7 14 C6 31 -28 36 -27 19 Q-26 6 -3 7 Z",
                        color,Ink.Brown);
                    Path(dc,"M-19 18Q-16 14 -11 14",null,Ivory,4);
                });
            }

            internal void Piano(DrawingContext dc,double age,int index,bool demo)
            {
                if (age<0 || age>=1.25) return;
                int key=Keys[index],x=KeyX[key],d=key>4?1:-1;
                double a=Bell(age/.3);
                if (a>.01)
                {
                    Push(dc,x,671,1,0,a);
                    FX.Put(dc,FX.Glow,0,0,34);
                    Dot(dc,0,0,9,index%3==0?Ink.Sky:Gold,Ivory,1.8,6);
                    Pop(dc);
                    ShineAt(dc,x,659-21*Out(age/.31),13*a,1);
                    FX.Put(dc,FX.Glow,773+(index%3)*18,702,25*a);
                }
                if (demo && index%3==1) return;
                double u=age/1.25;
                FX.Put(dc,Notes[index%3],790+d*(184+115*Out(u)+20*Math.Sin(9*u)),659-316*u+15*Math.Cos(9*u),
                    .65+.31*Bell(u),.3*d+.2*Math.Sin(6*u),Span(u,.13,.73));
            }

            internal void Fanfare(DrawingContext dc,double t)
            {
                Rays(dc,986,589,-.39,(t-2.45)/.8,Gold);
            }

            private static readonly Drawing Spool=FX.Art(dc=>{
                Dot(dc,0,0,8.9,ColorOf("674334"),ColorOf("FFEBCB"),2);
                for (int i=0;i<4;i++) Dot(dc,5.7*Math.Sin(i*Pi/2),5.7*Math.Cos(i*Pi/2),2.2,Ivory);
                Dot(dc,0,0,1.7,Ivory);
            });
            private static readonly Pen LevelRim=FX.Stroke(Ivory,11), LevelPeak=FX.Stroke(Red,7), LevelBar=FX.Stroke(Ink.Rose,7);

            internal void Headphones(DrawingContext dc,double t)
            {
                FX.Put(dc,Spool,385,945,.9,t*3.7);
                FX.Put(dc,Spool,430,945,.9,t*3.7);
                for(int j=0;j<7;j++)
                {
                    int d=j%2==0?-1:1;
                    double u=(t-j*.51)/1.65;
                    if(u<=0 || u>=1) continue;
                    FX.Put(dc,Notes[(j+1)%3],(d<0?96:666)+d*(67*Out(u)+17*Math.Sin(8*u)),(d<0?676:595)-275*u,
                        1.08+.19*Bell(u),d*(.22+.16*Math.Cos(10*u)),Fade(u));
                }
                for(int d=-1;d<=1;d+=2)
                {
                    double p=(t+(d<0?.19:0))%.83/.83;
                    ShineAt(dc,d<0?155:592,d<0?691:630,19*Bell(p),.76);
                    for(int n=-2;n<=2;n++)
                    {
                        double x=(d<0?-6:784)+n*14,y=d<0?744:667,h=5+(n==0?35:20)*(1+Math.Cos(t*12+n*1.3+d))/2;
                        var upper=new Point(x,y-h);
                        var lower=new Point(x,y+h);
                        dc.DrawLine(LevelRim,upper,lower);
                        dc.DrawLine(n==0?LevelPeak:LevelBar,upper,lower);
                    }
                }
            }

            internal void Welcome(DrawingContext dc,double t)
            {
                FX.Put(dc,Spool,763,813,1.1,t*3.7);
                FX.Put(dc,Spool,811,825,1.1,t*3.7);
                for(int j=0;j<5;j++)
                {
                    double u=(t-j*.41)/1.88;
                    if(u<=0 || u>=1) continue;
                    double x=813+212*Out(u)+49*Math.Sin(u*7),y=751-508*u;
                    if(j==2) FX.Put(dc,Greetings.Heart,x,y,55*Math.Pow(Bell(u),.42)/32,.22,Fade(u));
                    else FX.Put(dc,Notes[j%3],x,y,1.43+.36*Bell(u),.21+.23*Math.Sin(u*9),Fade(u));
                    ShineAt(dc,x-48,y+75,17*Bell(u),.9);
                }
                for(int d=-1;d<=1;d+=2) ShineAt(dc,508+97*d,888,24*Bell((t+.34*d+2)%1),.83);
                Rays(dc,896,770,-.71,t/.98,Gold);
            }
        }
    }
}
