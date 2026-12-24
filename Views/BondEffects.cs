using System;
using System.Windows;
using System.Windows.Media;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal sealed partial class BondAct
    {
        private const double Pi=Math.PI, Tau=2*Pi;
        private static double Clamp(double x) { return Math.Min(1,Math.Max(0,x)); }
        private static double Ease(double x) { return .5-.5*Math.Cos(Pi*Clamp(x)); }
        private static double Ramp(double x,double a,double b) { return Ease((x-a)/(b-a)); }
        private static double Life(double u,double end=.7) { return Ramp(u,0,.13)*(1-Ramp(u,end,1)); }
        private static Drawing Shape(string path,string color,string rim)
        {
            return FX.Art(dc=>dc.DrawGeometry(FX.ColorBrush(color),FX.Stroke(FX.ColorBrush(rim),1.35),Geometry.Parse(path)));
        }

        private static readonly Drawing Star=Shape("M0,-12 Q1,-1 8,0 Q1,1 0,12 Q-1,1 -8,0 Q-1,-1 0,-12Z","FFDC65","C57521");
        private static readonly Drawing Heart=FX.Art(dc=>{
            dc.DrawDrawing(Shape("M0,10 C-23,-5 -7,-17 0,-7 C8,-17 22,-5 0,10Z","FD7267","B13E31"));
            dc.DrawEllipse(Brushes.Bisque,null,new Point(-4.5,-5),2.6,1.6);
        });
        private static readonly Drawing Dot=FX.Art(dc=>dc.DrawEllipse(FX.ColorBrush("FFE184"),FX.Stroke(FX.ColorBrush("C56B20"),1),new Point(),3.2,3.2));
        private static readonly Drawing Pink=FX.Art(dc=>dc.DrawEllipse(FX.ColorBrush("FF8A6F"),FX.Stroke(FX.ColorBrush("C54735"),1),new Point(),2.9,2.9));
        private static readonly Drawing Note=Shape("M-1,3 L-1,-11 Q3,-8 8,-8 V-5 Q5,-5 1,-7 V6 C1,11 -9,12 -9,6 Q-9,2 -1,3Z","FF8169","8C3F2D");
        private static readonly Drawing Leaf=Shape("M-8,0 Q-2,-9 9,0 Q0,9 -8,0Z","FFFAED","DFB779");
        private static readonly Drawing Crescent=Shape("M3,-12 C-17,-9 -14,17 5,12 Q10,11 12,6 C-1,8 -4,-7 3,-12Z","FFDB68","B06624");
        private static readonly Drawing Daisy=FX.Art(dc=>{
            for (int i=0;i<5;i++)
            {
                dc.PushTransform(new RotateTransform(i*72));
                dc.DrawEllipse(Brushes.FloralWhite,FX.Stroke(FX.ColorBrush("BE803C"),1.15),new Point(0,-7),4.7,6.2);
                dc.Pop();
            }
            FX.Put(dc,Dot,0,0,1.35);
        });
        private static readonly Drawing Mail=FX.Art(dc=>{
            dc.DrawRoundedRectangle(Brushes.Cornsilk,FX.Stroke(FX.ColorBrush("AA682D"),1.6),new Rect(-21,-13,42,26),3,3);
            dc.DrawDrawing(Shape("M-20,-12 L0,1 20,-12Z","DBE6C2","AA682D"));
            FX.Put(dc,Heart,0,1,.54);
        });
        private static readonly Drawing Berry=FX.Art(dc=>{
            dc.DrawDrawing(Shape("M0,12 C-9,8 -17,-10 -1,-8 C17,-12 10,6 0,12Z","F46554","AE3722"));
            dc.DrawDrawing(Shape("M-8,-7 Q-6,-13 -2,-9 Q0,-18 2,-9 Q9,-13 8,-7 Q0,-4 -8,-7Z","B7D67A","68833A"));
            foreach (var p in new[]{new Point(-5,-2),new Point(1,-1),new Point(-2,5),new Point(5,3)})
                dc.DrawEllipse(Brushes.LemonChiffon,null,p,.95,1.45);
        });
        private static readonly Pen WaveRim=FX.Stroke(FX.ColorBrush("A55322"),4);
        private static readonly Pen WaveLight=FX.Stroke(FX.ColorBrush("FFDB69"),2.2);
        private static readonly Pen Staff=FX.Stroke(FX.ColorBrush("BFDAA25C"),1.44);
        private static readonly Pen StringLight=FX.Stroke(FX.ColorBrush("FFF094"),2);
        private static readonly Pen Tail=FX.Stroke(FX.ColorBrush("FFAC46"),1.4);
        private static readonly Drawing Comet=FX.Art(dc=>{
            var trail=new LinearGradientBrush(Color.FromRgb(255,190,82),Color.FromArgb(0,255,222,105),new Point(0,1),new Point(1,0));
            dc.DrawLine(FX.Stroke(trail,3.4),new Point(),new Point(65,-45));
        });

        private static void Pop(DrawingContext dc,double x,double y,double u,double s=1,Drawing art=null)
        {
            if (u<=0 || u>=1) return;
            FX.Put(dc,art??Star,x,y,s*(.4+.75*Math.Sin(Pi*u)),.26*Math.Sin(Pi*u),Life(u,.5));
        }

        private static void Twinkles(DrawingContext dc,double x,double y,double age,int side)
        {
            for (int i=0;i<3;i++)
            {
                double u=(age-.055*i)/.5, angle=-1.4+.73*i;
                if (u<=0 || u>=1) continue;
                double distance=7+15*(1-Math.Pow(1-u,3));
                FX.Put(dc,i==1?Star:Dot,x+side*distance*Math.Cos(angle),y+distance*Math.Sin(angle),
                    .42+.17*Math.Sin(Pi*u),angle+1.4,Life(u,.3));
            }
        }

        private static void Ring(DrawingContext dc,double x,double y,double t,int side,double length=1)
        {
            for (int i=0;i<3;i++)
            {
                double u=(t-i*.17)/.72;
                if (u<=0 || u>=1) continue;
                double r=(22+u*31)*length;
                var arc=new StreamGeometry();
                using (var p=arc.Open())
                {
                    p.BeginFigure(new Point(x+side*r*.913,y-r*.408),false,false);
                    p.QuadraticBezierTo(new Point(x+side*r*1.087,y),new Point(x+side*r*.913,y+r*.408),true,true);
                }
                arc.Freeze();
                dc.PushOpacity(Life(u,.46));
                dc.DrawGeometry(null,WaveRim,arc);
                dc.DrawGeometry(null,WaveLight,arc);
                dc.Pop();
            }
        }

        private static void Flurry(DrawingContext dc,double x,double y,int side,double t,params Drawing[] items)
        {
            for (int i=0;i<6;i++)
            {
                double u=(t-i*.44)/1.85;
                if (u<=0 || u>=1) continue;
                double v=1-Math.Pow(1-u,2.3);
                double px=x+side*((85+34*Math.Sin(9*i))*v+12*Math.Sin(6*u+i));
                double py=y-(90+25*Math.Cos(5*i))*u-50*v;
                FX.Put(dc,items[i%items.Length],px,py,(.58+.21*Math.Cos(4*i)+.27*Math.Sin(u*Pi))*(.55+.45*v),
                    .28*Math.Sin(6*u+i),Life(u,.69));
                if (i%2==0) Pop(dc,px+16*side,py+18,u,.43);
            }
        }

        private void Bell(DrawingContext dc,double t)
        {
            foreach (double at in new[]{.2,1.04,2.57,3.26})
            {
                Ring(dc,153,238,t-at,-1);
                Pop(dc,139,226,(t-at)/.72,.85);
                Twinkles(dc,120,244,t-at-.4,-1);
            }
            Flurry(dc,135,231,-1,t,Note,Star,Replied?Heart:Note,Heart);
        }

        private void Letter(DrawingContext dc,double t)
        {
            double u=Clamp((t-.12)/3.88),k=Ramp(u,0,.54);
            int side=Replied?-1:1;
            double x=216+side*(135*(1-Math.Pow(1-k,2.3))+7*Math.Sin(u*12));
            double y=230-120*k*k-25*Ramp(u,.69,1);
            FX.Put(dc,FX.Glow,215,234,32,0,Life(t/1.4));
            Pop(dc,215,234,t/1.21,.85,Daisy);
            FX.Put(dc,Mail,x,y,.42+.66*k,-.24+.32*Math.Sin(8*u),Life(u,.79));
            Pop(dc,x+22,y-17,(u-.36)*2,.78,Heart);
            Pop(dc,286,134,(t-1.05)/1.27,.75);
            Flurry(dc,Replied?158:277,219,side,t-.5,Leaf,Daisy,Star);
        }

        private void Cake(DrawingContext dc,double t)
        {
            foreach (double at in new[]{.1,2.25})
            {
                Pop(dc,260,190,(t-at)/.9,.85);
                Ring(dc,267,212,t-at,1,.72);
                double u=(t-at)/2.04,k=1-Math.Pow(1-u,3);
                FX.Put(dc,Replied?Heart:Berry,265+88*k,202-74*Math.Sin(u*Pi)-21*u,.62+.67*k,.44*Math.Sin(6*u),Life(u,.73));
            }
            Flurry(dc,278,213,1,t-.45,Heart,Star,Heart,Dot);
        }

        private void Biscuit(DrawingContext dc,double t)
        {
            foreach (double at in new[]{.1,2.18})
            {
                Pop(dc,198,199,(t-at)/.9,.78);
                for (int j=0;j<7;j++)
                {
                    double v=(t-at-.075*j)/.88;
                    FX.Put(dc,Dot,195-(34+5*j)*v,201-23*Math.Sin(Pi*v)+(31+14*Math.Sin(j*7))*v*v,
                        .59+.36*Math.Sin(j*12),v*8,Life(v,.64));
                }
                double u=(t-at)/2.12,x=155-74*Ease(u*1.6),y=205-107*u-18*Math.Sin(Pi*u);
                FX.Put(dc,Replied?Heart:Crescent,x,y,1.16+.15*Math.Sin(u*Tau),-.33+.72*u,Life(u,.74));
                Pop(dc,x-17,y-9,u,.64);
            }
            Twinkles(dc,159,187,t-.55,-1);
            Twinkles(dc,170,213,t-3.2,-1);
        }

        private static readonly Pen PhotoEdge=FX.Stroke(FX.ColorBrush("B8754B"),1.45);
        private static readonly Brush Paper=FX.ColorBrush("FFFDF3"), Film=FX.ColorBrush("FFE1B0");
        private static readonly RectangleGeometry PhotoArea=new RectangleGeometry(new Rect(-30,-35,60,59));
        private void Photo(DrawingContext dc,double t)
        {
            double v=Ramp(t,.68,1.68),u=Clamp((t-.6)/4),side=Replied?-1:1;
            double x=215+side*132*v,y=239-81*v-5*Math.Sin(6*u);
            FX.Put(dc,FX.Glow,229,225,65,0,Life((t-.34)/.55,.26));
            Pop(dc,229,225,(t-.28)/.67,1.9);
            Pop(dc,213,237,(t-.1)/.64,.62);
            if (u>0 && u<1)
            {
                double s=.4+.67*v,rot=side*(.16+.05*Math.Sin(7*u)),a=s*Math.Cos(rot),b=s*Math.Sin(rot);
                dc.PushTransform(new MatrixTransform(a,b,-b,a,x,y));
                dc.PushOpacity(Life(u,.83));
                dc.DrawRoundedRectangle(Paper,PhotoEdge,new Rect(-35,-40,70,84),3,3);
                dc.PushClip(PhotoArea);
                dc.DrawGeometry(Film,null,PhotoArea);
                dc.PushOpacity(Ramp(t,1.49,2.47));
                var art=Scene.Figure.Art;
                double width=Scene.Key.StartsWith("JK-",StringComparison.Ordinal) ? 97.0*art.PixelWidth/art.PixelHeight : 66;
                dc.DrawImage(art,new Rect(-width/2,-34,width,97));
                FX.Put(dc,Heart,21,-23,.6,.2);
                dc.Pop(); dc.Pop();
                FX.Put(dc,Heart,0,34,.52);
                dc.Pop(); dc.Pop();
            }
            Twinkles(dc,x+25,y-23,t-1.73,1);
            Pop(dc,x-26,y-52,(t-2.26)/1.26,.91,Heart);
            Pop(dc,x+28,y+35,(t-2.81)/1.43,.92);
        }

        private static readonly Pen[] Bands=Array.ConvertAll(new[]{"F98775","FFBD63","FBE58B","A8D58B","75CCE2"},
            color=>FX.Stroke(FX.ColorBrush(color),4.5));
        private static Point Arc(double v,double b)
        {
            double w=1-v;
            return new Point(307*w*w*w+1170*w*w*v+216*w*v*v+72*v*v*v+b*4*Math.Cos(Pi*v),
                165*w*w*w-3*w*w*v-45*w*v*v+144*v*v*v-b*4*Math.Sin(Pi*v));
        }

        private void Rainbow(DrawingContext dc,double t)
        {
            double pct=Ramp(t,.27,2.34);
            dc.PushOpacity(Life(t/4.6,.73));
            for (int j=0;j<5 && pct>0;j++)
            {
                var band=new StreamGeometry();
                using (var path=band.Open())
                {
                    path.BeginFigure(Arc(0,2-j),false,false);
                    for (int k=1;k<=90;k++) path.LineTo(Arc(k*pct/90,2-j),true,true);
                }
                band.Freeze();
                dc.DrawGeometry(null,Bands[Replied?4-j:j],band);
            }
            dc.Pop();
            var tip=Arc(pct,0);
            Pop(dc,tip.X,tip.Y,(t-.13)/2.84,1.27);
            Twinkles(dc,306,165,t-.23,1);
            Twinkles(dc,tip.X,tip.Y,t-2.25,-1);
            Pop(dc,tip.X-4,tip.Y+13,(t-2.3)/2.1,1.07,Daisy);
            for (int j=0;j<9;j++)
            {
                double u=(t-.46-j*.21)/1.42;
                if (u<=0 || u>=1) continue;
                var p=Arc((j+1)/14.0,0);
                dc.PushOpacity(Life(u));
                dc.DrawEllipse(Bands[Replied?4-j%5:j%5].Brush,null,new Point(p.X+Math.Sin(j*8)*17,p.Y+14+u*22),2.82,2.82);
                dc.Pop();
            }
        }

        private void Song(DrawingContext dc,double t)
        {
            foreach (double at in new[]{.1,.9,1.76,2.09,3.18})
            {
                double u=(t-at)/.68;
                Pop(dc,211,240,u,.67);
                if (u>0 && u<1)
                {
                    dc.PushOpacity(.9*Life(u,.34));
                    dc.DrawEllipse(null,StringLight,new Point(211,240),9+18*u,9+18*u);
                    dc.Pop();
                }
                Ring(dc,278,212,t-at,1,.65);
            }
            Flurry(dc,276,205,1,t,Note,Note,Heart,Note);
            Flurry(dc,172,248,-1,t-.4,Replied?Heart:Star,Note,Dot);
        }

        private static Point Tune(double v,double t,double dy)
        {
            return new Point(48+336*v,197+46*Math.Sin(5.5*v-.82+t*.8)-48*v+dy);
        }

        private void MusicBox(DrawingContext dc,double t)
        {
            FX.Put(dc,FX.Glow,216,238,42,0,.57+.25*Math.Cos(t*6));
            foreach (double at in new[]{0,1.4,2.9})
            {
                Pop(dc,244,249,(t-at)/.89,.8);
                Pop(dc,215,230,(t-at-.24)/.92,.88);
            }
            dc.PushOpacity(Life(t/4.84,.76));
            var score=new StreamGeometry();
            using (var path=score.Open())
            {
                double end=Ramp(t,.19,1.5);
                for (int i=-1;i<=1;i++)
                {
                    path.BeginFigure(Tune(0,t,i*6),false,false);
                    for (int j=1;j<=90 && j<=90*end;j++)
                    {
                        double v=j/90.0;
                        path.LineTo(Tune(v,t,i*6),v<=.27 || v>=.72,true);
                    }
                }
            }
            score.Freeze();
            dc.DrawGeometry(null,Staff,score);
            for (int k=0;k<10;k++)
            {
                double v=(k*.1+t*.106)%1;
                var p=Tune(v,t,4*Math.Cos(k*5));
                double a=Life(v,.89)*(1-Ramp(v,.18,.29)+Ramp(v,.71,.8))*Ramp(t,.24+v,.79+v);
                FX.Put(dc,k%3!=0?Note:Replied?Heart:Star,p.X,p.Y,.84,.17*Math.Sin(t+k),a);
            }
            dc.Pop();
            Twinkles(dc,242,246,t-1.68,1);
            Flurry(dc,298,223,1,t,Leaf,Star,Leaf);
        }

        private static void Firework(DrawingContext dc,double x,double y,double t,double size)
        {
            if (t<0 || t>2.48) return;
            double v=Ramp(t,0,.59),fade=Life((t-.41)/1.96,.62),r=Math.Sin(Pi*Clamp((t-.39)/1.21)*.5)*size;
            if (t<.74)
            {
                double q=x+(135-x)*(1-v),h=y+(165-y)*(1-v)-12*Math.Sin(v*Pi);
                FX.Put(dc,FX.Glow,q,h,25,0,.88);
                FX.Put(dc,Star,q,h,1,v,Life(t/.74,.78));
            }
            for (int j=0;j<32;j++)
            {
                double a=Tau*j/32,dx=16*Math.Pow(Math.Sin(a),3);
                double dy=-13*Math.Cos(a)+5*Math.Cos(2*a)+2*Math.Cos(3*a)+Math.Cos(4*a);
                double px=x+dx*r,py=y+dy*r+14*Ramp(t,1.34,2.38);
                if (t>1.29 && j%3==1)
                {
                    dc.PushOpacity(fade*.63);
                    dc.DrawLine(Tail,new Point(px,py-9),new Point(px,py));
                    dc.Pop();
                }
                FX.Put(dc,j%5==2?Dot:Pink,px,py,.88+.22*Math.Cos(j+t*8),a,fade);
            }
            Pop(dc,x,y,(t-.64)/1.51,1.08,Heart);
            Twinkles(dc,x+13,y-18,t-1.12,1);
        }

        private void Wishes(DrawingContext dc,double t)
        {
            FX.Put(dc,FX.Glow,135,165,33,0,.6+.4*Math.Cos(t*6));
            Pop(dc,128,154,t/1.15,1.1);
            Firework(dc,76,88,t-.08,2.77);
            Firework(dc,355,110,t-1.04,Replied?3.25:2.6);
            Firework(dc,116,246,t-2.36,2);
            Pop(dc,324,224,(t-2.27)/1.5,.81);
            Pop(dc,353,210,(t-2.77)/1.5,.64,Heart);
        }

        private static readonly Point[] Stars={new Point(124,142),new Point(108,180),new Point(110,243),
            new Point(163,303),new Point(215,320),new Point(343,249)};
        private void Night(DrawingContext dc,double t)
        {
            for (int i=0;i<Stars.Length;i++)
            {
                double u=(t-i*.3)/1.23;
                var p=Stars[i];
                FX.Put(dc,FX.Glow,p.X,p.Y,24,0,Life(u)*.92);
                Pop(dc,p.X,p.Y,u,.71);
                Pop(dc,p.X,p.Y,u-1.46,.75);
            }
            for (int k=0;k<(Replied?4:3);k++)
            {
                double u=(t-.16-k*.95)/1.66;
                if (u<=0 || u>=1) continue;
                double x=395-148*u,y=22+103*u+k*16,fade=Life(u,.63);
                FX.Put(dc,Comet,x,y,1,0,fade);
                FX.Put(dc,Replied&&k==2?Heart:Star,x,y,1,-.2,fade);
            }
            for (int j=0;j<5;j++)
            {
                double p=.5+.5*Math.Sin(t*4+j*2.12);
                FX.Put(dc,Star,53+24*(j%2),68+39*j+4*Math.Sin(t*2+j),.51+.44*p,.05,p*.91);
            }
        }
    }
}
