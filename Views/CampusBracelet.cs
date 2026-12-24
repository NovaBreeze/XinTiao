using System;
using System.Windows;
using System.Windows.Media;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal sealed partial class CampusAct
    {
        // Backpack clips draw the entire band. Other clips have a painted
        // wrist chain and attach just the moving tails in stage coordinates.
        private sealed class Chain
        {
            internal readonly Drawing Band;
            internal readonly Point Clasp;
            internal readonly double[] Beats;
            internal readonly double Angle, Length;
            internal Chain(double angle,double length,double[] beats,double x,double y)
            {
                Angle=angle; Length=length; Beats=beats;
                Clasp=new Point(x,y);
            }
            internal Chain(double angle,double length,double[] beats,params double[][] curves)
            {
                Angle=angle; Length=length; Beats=beats;
                var last=curves[curves.Length-1];
                Clasp=new Point(last[6],last[7]);
                Band=FX.Art(dc=>{
                    foreach(var p in curves)
                        Silver(dc,new Point(p[0],p[1]),new Point(p[2],p[3]),new Point(p[4],p[5]),new Point(p[6],p[7]));
                });
            }
        }

        private static class Jewelry
        {
            internal static readonly Drawing Link=FX.Art(dc=>{
                Dot(dc,0,0,2.1,null,FX.ColorBrush("DD6D423B"),1.48,1);
                Dot(dc,0,0,2.1,null,FX.ColorBrush("E3E3DF"),.94,1);
                Path(dc,"M-2 -.3 Q0 -1.8 2 -.1",null,Brushes.White,.72);
            });
            internal static readonly Drawing Pendant=FX.Art(dc=>{
                var silver=new LinearGradientBrush(Colors.White,Color.FromRgb(169,156,158),55);
                silver.GradientStops.Add(new GradientStop(Colors.White,.38));
                silver.GradientStops.Add(new GradientStop(Color.FromRgb(224,224,226),.6));
                dc.DrawGeometry(silver,FX.Stroke(FX.ColorBrush("7E5F5B"),.97),Star(5.43));
                Path(dc,"M-5 -1.7L-1.7 -2.3L0 -5.43L1.7 -2.3L5 -1.7",null,Brushes.White,.6);
            });
            internal static readonly Chain[] Chains={
                new Chain(0,1,new double[]{0,0.18,0.32,-0.063,0.77,0.054},
                    new double[]{73,481,77,490,71,503,61.2,506.3}), // Idle
                new Chain(-0.17,.87,new double[]{0.04,0.046,0.23,-0.075,0.45,0.069,0.67,-0.067},84,626), // Work
                new Chain(0,1,new double[]{0,-0.135,0.26,0.118,0.55,-0.15},77,594), // Watch
                new Chain(-0.18,1,new double[]{0,0.135,0.14,-0.11,0.34,0.072,0.62,-0.047},63,643), // Seedling
                new Chain(0,1,new double[]{0,0.24,0.104,-0.18,0.32,0.067},72,635), // Grade
                new Chain(0,1,new double[]{0.015,-0.145,0.22,0.11,0.43,-0.126,0.61,0.076},51,642), // Soda
                new Chain(0,1,new double[]{0,0.07,0.17,0.26,0.515,0.2,0.797,0.165},99,649), // Badminton
                new Chain(0.1,1,new double[]{0,0.1,0.19,-0.135,0.32,0.169,0.53,-0.086},44,630), // Taiyaki
                new Chain(0,1,new double[]{0,.13,.31,.09,.55,-.095},
                    new double[]{71,472,80,483,73,496,61,502}), // Greet
                new Chain(-.12,1,new double[]{.01,.18,.21,-.105,.41,.09},
                    new double[]{57,487,65,495,64,508,57,518}), // Heart
            };
        }

        private static Point Cubic(Point a,Point b,Point c,Point d,double t)
        {
            double u=1-t;
            return a+3*u*u*t*(b-a)+3*u*t*t*(c-a)+t*t*t*(d-a);
        }
        private static void Silver(DrawingContext dc,Point a,Point b,Point c,Point d)
        {
            int count=Math.Max(2,(int)Math.Round(((d-a).Length+.35*((b-a).Length+(d-c).Length))/4.4));
            var p=a;
            for(int k=1;k<=count;k++)
            {
                var next=Cubic(a,b,c,d,(double)k/count);
                var v=next-p;
                double angle=Math.Atan2(v.Y,v.X);
                double sx=(v.Length*.5+.21)/2.1,sy=k%2==1?1.09:.64;
                dc.PushTransform(new MatrixTransform(sx*Math.Cos(angle),sx*Math.Sin(angle),-sy*Math.Sin(angle),sy*Math.Cos(angle),
                    p.X+v.X/2,p.Y+v.Y/2));
                dc.DrawDrawing(Jewelry.Link);
                dc.Pop(); p=next;
            }
        }

        private void Bracelet(DrawingContext dc,double t)
        {
            var chain=Jewelry.Chains[Array.IndexOf(Clips,this)];
            if(chain.Band!=null) dc.DrawDrawing(chain.Band);
            for(int n=0;n<2;n++)
            {
                bool longer=n==1;
                double swing=(Backpack?.048:.028)*Math.Sin(t*Tau*2+.15*n)*Bell(t);
                for(int j=0;j<chain.Beats.Length;j+=2)
                {
                    double dt=(t-chain.Beats[j])*(Backpack && PoseId!=Pose.Idle?2.35:Duration*.001)-(longer?.029:0);
                    if(dt>0) swing+=1.48*chain.Beats[j+1]*Math.Exp(-(longer?2.94:3.82)*dt)*Math.Sin((longer?10.65:13.6)*dt);
                }
                swing*=1-LayeredPose.Ease((t-.89)/.11);
                double angle=(longer?.313:-.231)+swing+chain.Angle;
                double length=(longer?23.25:13.75)*chain.Length;
                double dx=length*Math.Sin(angle),dy=length*Math.Cos(angle),u=swing*.63+(longer?.091:-.065);
                var pin=chain.Clasp+new Vector(longer?.7:-.7,0);
                var tip=pin+new Vector(dx,dy);
                var end=tip+new Vector(4.5*Math.Sin(u),-4.5*Math.Cos(u));
                Silver(dc,pin+new Vector(0,1),pin+new Vector(dx*.55-.65*swing,dy*.22),pin+new Vector(dx*.96,dy*.57),end);
                FX.Put(dc,Jewelry.Link,end.X,end.Y-.72,.64,u+Pi/2);
                FX.Put(dc,Jewelry.Pendant,tip.X,tip.Y,longer?1:.94,u);
                double light=Math.Pow(Math.Max(0,Math.Cos(t*Tau*2.8-1.15-n*.74)),12);
                FX.Put(dc,FX.Shine,tip.X-1.85,tip.Y-1.85,.18,0,.86*light);
            }
            FX.Put(dc,Jewelry.Link,chain.Clasp.X,chain.Clasp.Y,1,-.45);
        }
    }
}
