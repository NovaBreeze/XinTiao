using System;
using System.Windows.Media;
using System.Windows;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal partial class CompanionAct
    {
        // All pins are in the corresponding atlas cell, before desktop scaling.
        private static readonly Drawing Petal = FX.Sticker("M-9 8 Q-15-9 8-11 Q15 7-9 8Z","FFDB69","CA782B");
        private static readonly Drawing Leaf = FX.Art(dc =>
        {
            dc.DrawDrawing(FX.Sticker("M-15 7 Q-18-12 14-10 Q16 13-15 7Z","A4DB87","568851"));
            dc.DrawGeometry(null,FX.Stroke(FX.ColorBrush("58884D"),1.9),Geometry.Parse("M-18 10L6-3"));
        });
        private static readonly Drawing Bubble = FX.Art(dc =>
        {
            dc.DrawEllipse(FX.ColorBrush("BCF3FC"),FX.Stroke(Brushes.White,6),new Point(),12,12);
            dc.DrawEllipse(null,FX.Stroke(FX.ColorBrush("65B8DC"),2),new Point(),12,12);
            dc.DrawEllipse(Brushes.White,null,new Point(-4,-4),4,3.2);
        });
        private static readonly Drawing Rays = FX.Art(dc =>
        {
            var strokes = Geometry.Parse("M-7 -8L-20 -20M5 -15L2 -31M-15 5L-31 1");
            dc.DrawGeometry(null,FX.Stroke(Brushes.White,12),strokes);
            dc.DrawGeometry(null,FX.Stroke(FX.ColorBrush("FFAC43"),5.5),strokes);
        });
        private static readonly Drawing Breeze = FX.Art(dc =>
        {
            var strokes = Geometry.Parse("M-31 1Q6 10 23-4C35-17 15-22 14-10M-14 12Q-3 16 11 11");
            dc.DrawGeometry(null,FX.Stroke(Brushes.White,8),strokes);
            dc.DrawGeometry(null,FX.Stroke(FX.ColorBrush("88CFC5"),3.4),strokes);
        });
        private static readonly Drawing Star = FX.Sticker(
            "M0-15L5-5 16-4 8 4 10 15 0 10-10 15-8 4-16-4-5-5Z","FFDD7D","D98233");
        private static readonly Drawing Plane = FX.Art(dc =>
        {
            dc.DrawDrawing(FX.Sticker("M-27-4L28-17 9 18-3 8-12 16-12 3Z","FFF4D7","A36240"));
            dc.DrawGeometry(FX.ColorBrush("FFAA87"),FX.Stroke(FX.ColorBrush("A36240"),1.6),
                Geometry.Parse("M-12 3L28-17-3 8-12 16Z"));
        });
        private static readonly Drawing Feather = FX.Art(dc =>
        {
            dc.DrawDrawing(FX.Sticker("M-15 11Q-22-6-9-8L-4-6-6-10Q2-17 18-15Q17-4 11 1L3 2 8 4Q2 12-15 11Z",
                                      "EAE4FF","9789CF"));
            dc.DrawGeometry(null,FX.Stroke(FX.ColorBrush("9789CF"),2),Geometry.Parse("M-20 16Q-8 3 9-8"));
        });

        private static double Wave(double phase) { return .5+.5*Math.Sin(phase); }
        private static double Loop(double time, double period) { return time/period-Math.Floor(time/period); }
        private static double Bloom(double progress) { return Math.Sin(progress*Math.PI); }

        private static void Glint(DrawingContext dc, Drawing star, double x, double y, double phase, double size=1)
        {
            double glow = Wave(phase);
            FX.Put(dc, star, x, y, size*(.24+.76*glow), .18*Math.Sin(phase*.5), .4+.6*glow);
        }

        private void Morning(DrawingContext dc, double t)
        {
            if (!_white)
            {
                // A little hello from the raised hand and the plush sun.
                double hello = Bloom(Loop(t-.12,1.16));
                FX.Put(dc,Rays,150,169,.6+.54*hello,-.12,hello);
                FX.Put(dc,FX.Glow,316,283,83,0,.15+.27*Wave(t*4));
                Glint(dc,FX.Shine,356,261,5*t,.87);
                Glint(dc,FX.Gold,440,190,3*t);
                Glint(dc,FX.Gold,410,118,3*t+2,.63);
                return;
            }
            Glint(dc,FX.Shine,153,199,4*t,.77);
            for (int i=0;i<4;i++)
            {
                double p=Loop(t+i*.49,1.96);
                double x = i%2==0 ? 120-53*p+12*Math.Sin(p*6) : 383+43*p+12*Math.Sin(p*6);
                FX.Put(dc,Petal,x,144+183*p,.67+.26*Bloom(p),i+4*p,Bloom(p));
            }
            Glint(dc,FX.Gold,90,117,5*t);
            Glint(dc,FX.Shine,416,272,5*t+1.7,.76);
        }

        private void Evening(DrawingContext dc, double t)
        {
            double glow = Wave(3.3*t);
            double x = _white ? 203 : 260, y = _white ? 314 : 281;
            FX.Put(dc,FX.Glow,x,y,65+15*glow,0,.29+.47*glow);
            Glint(dc,FX.Shine,x+(_white?17:41),y-23,4*t,.73);
            for(int i=0;i<5;i++)
            {
                int side = i%2==0 ? 1 : -1;
                double p = Loop(t+i*.54,2.7);
                double u = 250+side*(154+32*Math.Sin(3*p)+11*Math.Sin(6*p+i));
                double v = 326-252*p;
                if (_white)
                {
                    double light = Bloom(p)*(.46+.54*Wave(7*t+i));
                    FX.Put(dc,FX.Glow,u,v,35,0,light);
                    FX.Put(dc,FX.Shine,u,v,.58+.19*light,0,light);
                }
                else FX.Put(dc,i%3==0?Star:FX.Gold,u,v,.48+.4*Bloom(p),.48*Math.Sin(3*t+i),Bloom(p));
            }
        }

        private void Water(DrawingContext dc,double t)
        {
            if (!_white)
            {
                // The drinking straw and flower are painted into the cel.
                for(int i=0;i<3;i++)
                {
                    double p=Loop(t+i*.38,1.14);
                    FX.Put(dc,Bubble,282+Math.Sin(9*p)*1.2,259-40*p,.21,0,Bloom(p));
                }
                Glint(dc,FX.Shine,304,260,5*t,.78);
            }
            else
            {
                double cheers = Bloom(Loop(t-.13,1.35));
                FX.Put(dc,Rays,151,228,.52+.52*cheers,.12,cheers);
                Glint(dc,FX.Shine,218,248,t*5,.72);
            }
            for (int i=0;i<6;i++)
            {
                double p=Loop(t+.37*i,2.22);
                double x=(_white?253:282)+(i%2==0?1:-1)*(152+35*Bloom(p)+14*Math.Sin(8*p+i));
                double y=355-237*p;
                Drawing drop = i%3==0 ? FX.Blue : _white && i==1 ? FX.Heart : Bubble;
                FX.Put(dc,drop,x,y,(.56+.24*(i%3))*(.82+.18*p),.22*Math.Sin(p*7),Bloom(p));
            }
        }

        private void Stretch(DrawingContext dc, double t)
        {
            if (_white)
            {
                // Sweep from the bent waist to the lifted right hand.
                double p=Loop(t,2.26);
                FX.Put(dc,Breeze,66-14*Bloom(p),286-94*p,1,-.43,Bloom(p));
                FX.Put(dc,Rays,383,101,.94,1.47,Bloom(Loop(t,1.5)));
                Glint(dc,FX.Gold,419,166,4*t);
                for(int i=0;i<3;i++)
                {
                    p=Loop(t+i*.77,2.31);
                    FX.Put(dc,Leaf,418-73*p+20*Bloom(p),271-218*p,.78,1-3*p,Bloom(p));
                }
            }
            else
            {
                double energy=Bloom(Loop(t,1.7));
                FX.Put(dc,Rays,82,146,.7+.39*energy,.08,energy);
                FX.Put(dc,Rays,380,166,.7+.39*energy,1.54,energy);
                for(int i=0;i<4;i++)
                {
                    double p = Loop(t+.43*i,1.72);
                    double x = i%2==0 ? 71-30*Bloom(p) : 398+30*Bloom(p);
                    FX.Put(dc,i<2 ? FX.Gold : FX.Heart,x,328-118*p,.67+.27*Bloom(p),.26*Math.Sin(p*6),Bloom(p));
                }
            }
        }

        private void LookOut(DrawingContext dc,double t)
        {
            if (!_white)
            {
                // Drifting leaves stay ahead of the line of sight.
                for(int i=0;i<3;i++)
                {
                    double p=Loop(t+i*.9,2.7);
                    FX.Put(dc,Leaf,391+28*Math.Sin(6*p+i*.7),55+204*p,.77+.26*Bloom(p),3*p+i,Bloom(p));
                }
                FX.Put(dc,Breeze,375,128+7*Math.Cos(3*t),1,.08,Bloom(Loop(t,1.8)));
                Glint(dc,FX.Shine,61,120,t*4,.83);
                return;
            }
            // A paper plane with a short dotted wake, above the pointing finger.
            double progress=Loop(t,2.32);
            for(int i=4;i>=0;i--)
            {
                double p=progress-.048*i;
                if (p<=0) continue;
                double x=123-92*p, y=129-76*p-19*Math.Sin(4.6*p);
                if (i==0)
                {
                    dc.PushTransform(new ScaleTransform(-1,1,x,y));
                    FX.Put(dc,Plane,x,y,1.05-.21*p,.08-.43*Math.Cos(4.6*p),Math.Min(1,2*Bloom(p)));
                    dc.Pop();
                }
                else FX.Put(dc,FX.Gold,x,y,.48-.061*i,0,Bloom(progress));
            }
            Glint(dc,FX.Gold,68,148,t*3.8,.68);
            Glint(dc,FX.Shine,408,287,t*3.8+2,.91);
        }

        private void Nap(DrawingContext dc,double t)
        {
            // Slow drifting marks only. The eyelids belong to the sleeping drawing.
            double x=_white?380:374, y=_white?233:176;
            for(int i=0;i<3;i++)
            {
                double p=Loop(t+i,3.0);
                FX.Put(dc,FX.Snooze,x+59*p+11*Math.Sin(p*6),y-138*p,.43+.74*p,-.24+.27*Math.Sin(t*1.7+i),Bloom(p));
            }
            if (_white)
            {
                double p=Loop(t,3.5);
                FX.Put(dc,Feather,98+22*Math.Sin(8*p),119+184*p,.99,.68*Math.Sin(7*p),Bloom(p));
                Glint(dc,FX.Shine,325,346,2.3*t,.57);
            }
            else
            {
                FX.Put(dc,FX.Glow,144,301,58,0,.16+.27*Wave(t*2));
                Glint(dc,FX.Shine,130,253,2.5*t,.76);
                Glint(dc,Star,68,127,2.5*t+2,.9);
                Glint(dc,FX.Gold,101,75,2.5*t+4,.6);
            }
        }
    }
}
