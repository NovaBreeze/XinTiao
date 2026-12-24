using System;
using System.Windows;
using System.Windows.Media;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal sealed partial class IdleAct
    {
        // Cache each small decoration as a frozen drawing. Positions, periods
        // and rotations below are in cell pixels, seconds and radians.
        private const double Pi = Math.PI;
        private const string StarPath = "M0 -16Q2 -2 12 0Q2 2 0 16Q-2 2-12 0Q-2-2 0-16Z";
        private const string NotePath = "M-9 5V-13L12-18V5A7 6 0 1 1 8 0V-9L-5-6V10A7 6 0 1 1-9 5Z";
        private static readonly Drawing GoldStar = FX.Sticker(StarPath,"FFDC6B","CF792F",1.95);
        private static readonly Drawing LightStar = FX.Sticker(StarPath,"FFF8B0","CF792F",1.95);
        private static readonly Drawing AquaStar = FX.Sticker(StarPath,"F5FFF7","59BDBE",1.95);
        private static readonly Drawing BlueStar = FX.Sticker(StarPath,"FFFFFE","5FB5DB",1.95);
        private static readonly Drawing FireStar = FX.Sticker(StarPath,"FFFCA3","EFB236",1.95);
        private static readonly Drawing RedNote = FX.Sticker(NotePath,"FFA0A0","BE5055",2.1);
        private static readonly Drawing MintNote = FX.Sticker(NotePath,"92E0DD","457B91",2.1);
        private static readonly Drawing Petal = FX.Sticker("M-11 8Q-16-10 4-11L5-6 12-6Q13 8-11 8Z","FFC1BC","CC7860",2);
        private static readonly Drawing Cloud = FX.Sticker("M-20 14C-41 12-36-12-21-10C-17-26 6-30 12-16C22-19 32-9 29 0C40 12 28 21 16 16C9 27-14 26-20 14Z","FFF9EC","AE7356",2.1);

        private static Drawing Lines(string path,string color,double rim,double width)
        {
            return FX.Art(dc =>
            {
                var g=Geometry.Parse(path);
                dc.DrawGeometry(null,FX.Stroke(Brushes.White,rim),g);
                dc.DrawGeometry(null,FX.Stroke(FX.ColorBrush(color),width),g);
            });
        }

        private static readonly Drawing Rays = Lines("M-8-7L-19-17M-3-16L-6-31M-16 4L-31 2","FB9943",13,6);
        private static readonly Drawing Wind = Lines("M-36 0Q9 11 25-7C38-23 11-24 13-10M-15 12Q3 18 16 11","7DCABE",9,3.4);
        private static readonly Drawing Wave = Lines("M-9-28Q-38 0-9 28","65BFDA",11,5);
        private static readonly Drawing Question = FX.Art(dc =>
        {
            const string path="M-12-12C-12-30 16-30 12-12C10-3-2-5-2 6";
            dc.DrawDrawing(Lines(path,"C26828",15,10.5));
            dc.DrawGeometry(null,FX.Stroke(FX.ColorBrush("FFCC58"),6),Geometry.Parse(path));
            var point = new Point(-2,20);
            dc.DrawEllipse(Brushes.White,null,point,8,8);
            dc.DrawEllipse(FX.ColorBrush("FFCD63"),FX.Stroke(FX.ColorBrush("C26828"),2),point,4.5,4.5);
        });
        private static readonly Drawing Bubble = FX.Art(dc =>
        {
            var rim=new LinearGradientBrush();
            rim.MappingMode=BrushMappingMode.Absolute;
            rim.StartPoint=new Point(-18,-20);
            rim.EndPoint=new Point(18,20);
            var colors=new[]{"80D4EE","D4F7FC","FBFFFF","FFC8DF","FFF1A4"};
            for(int i=0;i<colors.Length;i++)
                rim.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString("#"+colors[i]),i/4.0));
            dc.DrawEllipse(FX.ColorBrush("6BFFFFFF"),FX.Stroke(Brushes.White,8),new Point(),20,20);
            dc.DrawEllipse(null,FX.Stroke(rim,5.5),new Point(),20,20);
            dc.DrawGeometry(null,FX.Stroke(Brushes.White,4.6),Geometry.Parse("M-15-6Q-12-15-3-15"));
            dc.DrawGeometry(null,FX.Stroke(FX.ColorBrush("FF9CB7"),2.3),Geometry.Parse("M7 16Q13 14 15 9"));
            dc.DrawEllipse(Brushes.White,null,new Point(-10,1),2.3,2.3);
            dc.DrawEllipse(Brushes.White,null,new Point(5,-13),1.9,1.9);
        });
        internal static readonly Drawing Daisy = FX.Art(dc =>
        {
            var ochre=FX.Stroke(FX.ColorBrush("CE8A48"),2);
            var cream=FX.ColorBrush("FFF9E6");
            for(int pass=0;pass<2;pass++)
            for(int j=0;j<5;j++)
            {
                var center=new Point(12*Math.Sin(2*Pi*j/5),-12*Math.Cos(2*Pi*j/5));
                if(pass==0) dc.DrawEllipse(Brushes.White,null,center,10,10);
                else dc.DrawEllipse(cream,ochre,center,7,7);
            }
            dc.DrawEllipse(FX.ColorBrush("FFC548"),FX.Stroke(FX.ColorBrush("D98438"),2),new Point(),7,7);
            dc.DrawEllipse(Brushes.White,null,new Point(-1,-2),2,2);
        });
        private static readonly Drawing PaperBird = FX.Art(dc =>
        {
            dc.DrawDrawing(FX.Sticker("M-28-8L-8-2 4-22 9-3 26-17 32-14 27-12 16 8 0 16Z","E1F5FF","6786B4",2.3));
            dc.DrawGeometry(null,FX.Stroke(FX.ColorBrush("6D98C7"),2),Geometry.Parse("M-8-2L0 16 9-3-8 3"));
        });
        private static readonly Drawing Trail = FX.Art(dc =>
            dc.DrawEllipse(FX.ColorBrush("97C6DF"),FX.Stroke(Brushes.White,2.4),new Point(),5.6,5.6));
        private static readonly Drawing Pudding = FX.Art(dc =>
        {
            dc.DrawGeometry(FX.ColorBrush("FFCB58"),FX.Stroke(FX.ColorBrush("A9542F"),2),
                Geometry.Parse("M-19 11L-13-11Q0-16 13-11L19 11Q0 20-19 11Z"));
            dc.DrawGeometry(FX.ColorBrush("B56233"),FX.Stroke(FX.ColorBrush("9C4522"),1.8),
                Geometry.Parse("M-15-5L-13-12Q0-19 13-12L15-4Q11-8 6-4Q4 6 0-2Q-6-9-15-5Z"));
            dc.DrawEllipse(FX.ColorBrush("F9756B"),FX.Stroke(FX.ColorBrush("9C422A"),1.8),new Point(0,-16),5.9,5.9);
            dc.DrawEllipse(Brushes.White,null,new Point(-1,-18),1.8,1.8);
        });
        private static readonly Brush DreamEdge = FX.ColorBrush("B47F56"), DreamFill = FX.ColorBrush("FFF8E3");
        private static readonly Drawing Glow = FX.Art(dc =>
        {
            var brush=new RadialGradientBrush(Color.FromRgb(255,251,212),Color.FromArgb(0,255,207,83));
            brush.GradientStops.Insert(1,new GradientStop(Color.FromArgb(161,255,223,113),.38));
            dc.DrawEllipse(brush,null,new Point(),1,1);
        });
        private static readonly Drawing Firefly = FX.Art(dc =>
        {
            dc.DrawEllipse(FX.ColorBrush("FFFFAE"),FX.Stroke(FX.ColorBrush("E9A644"),1.8),new Point(),5.9,5.9);
            dc.DrawEllipse(Brushes.White,null,new Point(),2.6,2.6);
        });

        private static void Glint(DrawingContext dc, double x, double y, double t, double size, Drawing star = null)
        {
            double k=.5+.5*Math.Sin(5.65*t);
            FX.Put(dc,star??GoldStar,x,y,size*(.33+.65*k),.16*Math.Sin(3*t),.35+.65*k);
        }

        private static void Emphasis(DrawingContext dc,double x,double y,double angle,double t)
        {
            double k=Math.Sin(Pi*Loop(t,1.45));
            FX.Put(dc,Rays,x,y,.68+.32*k,angle,k);
        }

        private static void Hair(DrawingContext dc,double t)
        {
            Glint(dc,193,211,t,1.05,LightStar);
            Glint(dc,111,139,t+.4,.97);
            for(int j=0;j<3;j++)
            {
                double p=Loop(t+.6*j,1.8);
                FX.Put(dc,Petal,402+28*Math.Sin(Pi*p)+18*Math.Sin(6*p+j),116+230*p,.76+.18*j,5*p+j,Math.Sin(Pi*p));
            }
        }

        private static void Peek(DrawingContext dc,double t)
        {
            double pop=Rise(t,.23,.49)+.19*Pulse(t,.39,.53,.69);
            FX.Put(dc,Question,416,101+10*(1-pop)+5*Math.Sin(t*4),1.45*pop,.27+.14*Math.Sin(t*4.5),Clamp(pop));
            Glint(dc,380,67,t+.12,.62);
            Emphasis(dc,85,173,-.59,t+.63);
        }

        private static void Hum(DrawingContext dc,double t)
        {
            for(int j=0;j<5;j++)
            {
                double p=Loop(t*.96+j*.484,2.42), side=j%2==0 ? 1 : -1;
                double x=236+side*(149+40*Math.Sin(3*p)+16*Math.Cos(7*p+j));
                FX.Put(dc,side>0?RedNote:MintNote,x,260-203*p,.78+.38*Math.Sin(Pi*p),
                    side*(.31+.26*Math.Cos(8*p)),Math.Sin(Pi*p));
            }
            Glint(dc,79,130,t,.69);
            Glint(dc,432,243,t+.52,.81);
        }

        private static void Bubbles(DrawingContext dc,double t)
        {
            for(int j=0;j<5;j++)
            {
                double p=Loop(t-.15+.51*j,2.55), r=1-(1-p)*(1-p);
                double x=194-(144+21*Math.Sin(j*4))*r+15*Math.Sin(7*p)*p;
                double y=216-(110+24*(j%3))*p-13*Math.Sin(p*4);
                FX.Put(dc,Bubble,x,y,(.59+.25*(j%3))*(.17+1.05*Rise(p,0,.42)),0,Clamp(Math.Min(6*p,4*(1-p))));
            }
            Glint(dc,289,282,t,.66,AquaStar);
            Glint(dc,77,149,t+.3,.65);
        }

        private static void Puff(DrawingContext dc,double t)
        {
            for(int side=-1;side<=1;side+=2)
            {
                double p=Loop(t+(side<0?.16:0),1.3);
                FX.Put(dc,Cloud,256+side*(145+57*p),231-49*p,.38+.37*p,side*.38,Math.Sin(Pi*p));
                Emphasis(dc,256+side*159,166,side<0?-.6:2.15,t);
            }
        }

        private static void Pinwheel(DrawingContext dc,double t)
        {
            FX.Put(dc,Wind,52,125-15*Math.Sin(3*t),.88,-.3,Math.Sin(Pi*Loop(t,1.32)));
            for(int j=0;j<3;j++)
            {
                double angle=2*Pi*Loop(t+j*.62,1.86);
                Glint(dc,90+75*Math.Cos(angle),212+73*Math.Sin(angle),t+.2*j,.56,LightStar);
            }
            Glint(dc,400,261,t,.76);
        }

        private static void Hem(DrawingContext dc,double t)
        {
            for(int j=0;j<5;j++)
            {
                double p=Loop(t+j*.48,2.4);
                Glint(dc,104+322*p,331+66*Math.Sin(p*Pi)-39*p,2*p+.2*j,.49+.32*Math.Sin(Pi*p),LightStar);
            }
            for(int j=0;j<3;j++)
            {
                double p=Loop(t+j*.67,2.01);
                FX.Put(dc,Daisy,382+50*Math.Sin(2.2*p),325-126*p,.54+.21*j,2.2*p+j,Math.Sin(Pi*p));
            }
        }

        private static void Shell(DrawingContext dc,double t)
        {
            for(int j=0;j<3;j++)
            {
                double p=Loop(t+.51*j,1.53);
                FX.Put(dc,Wave,153-107*p,215-36*p,.47+.54*p,-.11-.22*p,Math.Sin(Pi*p));
            }
            Glint(dc,158,197,t,.62);
            FX.Put(dc,Bubble,413+8*Math.Sin(t*4),247+16*Math.Sin(2*t),.53,0,.84);
            FX.Put(dc,Bubble,431+7*Math.Sin(t*3),192+12*Math.Sin(2*t),.76,0,.79);
        }

        private static void Chick(DrawingContext dc,double t)
        {
            Emphasis(dc,191,37,-.65,t+.14);
            for(int j=0;j<2;j++)
            {
                double p=Loop(t+.97*j,1.94), v=Loop(t+.96*j,1.92);
                FX.Put(dc,RedNote,296+51*p,65-54*p,.71+.25*p,.22+.34*p,Math.Sin(Pi*p));
                FX.Put(dc,FX.Heart,115+295*j+10*Math.Sin(v*6),237-66*v,.52+.3*v,(j-.5)*.5,Math.Sin(Pi*v));
            }
        }

        private static void Crane(DrawingContext dc,double t)
        {
            double p=Clamp((t-.28)/2.96);
            Glint(dc,256,270,t,.83,BlueStar);
            Glint(dc,307,278,t+.25,.67);
            for(int j=0;j<10;j++)
            {
                double z=p-j*.036;
                if(z<=0) break;
                FX.Put(dc,j==0?PaperBird:Trail,323+135*z+18*Math.Sin(z*4),273-187*z-34*Math.Sin(z*5),
                    j==0?.87:.46,-.18+.41*Math.Sin(z*4),Clamp(5*z)*(1-j/11.0));
            }
        }

        private static void Daydream(DrawingContext dc,double t)
        {
            for(int j=0;j<3;j++)
            {
                double u=Rise(t,.12+j*.17,.32+j*.17);
                var center=new Point(96-14*j,147-17*j);
                double r=(3+2*j)*u;
                dc.DrawEllipse(DreamEdge,null,center,r,r);
                dc.DrawEllipse(DreamFill,null,center,r-u,r-u);
            }
            double p=Rise(t,.58,.84)+.12*Pulse(t,.75,.91,1.16), y=75+4*Math.Sin(3*t);
            FX.Put(dc,Cloud,69,y,1.74*p,.04,Clamp(p));
            FX.Put(dc,Pudding,69,y+.4,1.07*p,0,Clamp(p));
        }

        private static void Fireflies(DrawingContext dc,double t)
        {
            double pulse=.5+.5*Math.Sin(t*4);
            FX.Put(dc,Glow,229,309,46+21*pulse,0,.46+.46*pulse);
            Glint(dc,231,307,t,.75,FireStar);
            for(int j=0;j<7;j++)
            {
                double k=Loop(t+j*.43,3.01), side=j%2==0?1:-1;
                double x=230+side*(151+39*Math.Sin(7*k+j/2.0)),y=355-k*241+11*Math.Cos(8*k+j);
                double light=Math.Sin(Pi*k)*(.64+.36*Math.Cos(8*t+j));
                FX.Put(dc,Glow,x,y,23+13*light,0,light);
                FX.Put(dc,Firefly,x,y,.47+.53*light,0,light);
            }
        }
    }
}
