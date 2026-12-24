using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal sealed partial class InteractionAct
    {
        private static readonly Drawing CoralFlower=Flower("FF8C84","BA5345");
        private static readonly Drawing AmberFlower=Flower("FFB239","BC7028");
        private static readonly Drawing[] Leaves={
            BloomPetal("FF8C84","CE6152"),BloomPetal("FFCA9F","CB8054"),BloomPetal("FFB239","C98333"),
            BloomPetal("FFFAE9","DCA460"),BloomPetal("97CC9E","629466")
        };
        private static readonly TrailPoint[] Sweep=FlowerDemo();
        private static readonly double[] DemoBursts={0,1.39,2.45};
        private readonly List<double> _bursts=new List<double>(3);
        private int _flowerIndex;

        private static Drawing Flower(string color,string edge)
        {
            return FX.Art(dc=>{
                var fill=FX.ColorBrush(color);
                var outline=FX.Stroke(FX.ColorBrush(edge),1.18);
                for (int i=0;i<5;i++)
                {
                    dc.PushTransform(new RotateTransform(72*i));
                    dc.DrawEllipse(fill,outline,new Point(0,-7),5.5,6.3);
                    dc.DrawEllipse(Brushes.Cornsilk,null,new Point(-1,-9.7),1.9,1.35);
                    dc.Pop();
                }
                dc.DrawEllipse(FX.ColorBrush("FFBD44"),FX.Stroke(FX.ColorBrush("C96C20"),1.2),new Point(),4.6,4.6);
                dc.DrawEllipse(Brushes.LemonChiffon,null,new Point(-1.1,-1.1),1.5,1.35);
            });
        }

        private static Drawing BloomPetal(string color,string edge)
        {
            return FX.Art(dc=>{
                dc.DrawGeometry(FX.ColorBrush(color),FX.Stroke(FX.ColorBrush(edge),1.2),
                    Geometry.Parse("M-9 3Q-7-8 4-6Q10-5 7-2C14 3 0 10-9 3Z"));
                dc.DrawLine(FX.Stroke(Brushes.Cornsilk,1.7),new Point(-4,2),new Point(1,0));
            });
        }

        private static double Seed(int i)
        {
            double x=Math.Sin(i*357.31+.91)*20187.7;
            return x-Math.Floor(x);
        }

        private static TrailPoint[] FlowerDemo()
        {
            var points=new TrailPoint[23];
            for (int i=0;i<points.Length;i++)
            {
                double p=i/22.0;
                points[i]=new TrailPoint(new Point(76+292*p,200-147*Math.Sin(Math.PI*p)+22*Math.Sin(3*Math.PI*p)),.15+p*2.35,i);
            }
            return points;
        }

        private IList<double> Bursts
        {
            get { return _lastMove<0 ? (IList<double>)DemoBursts : _bursts; }
        }

        private void Scatter(Point point,double t)
        {
            while (_flowers.Count>0 && t-_flowers[0].At>1.9) _flowers.RemoveAt(0);
            Point prev=_flowers.Count==0 || t-_lastMove>.3?point:_flowers[_flowers.Count-1].Position;
            int n=Math.Min(4,Math.Max(1,(int)Math.Round((point-prev).Length/26)));
            for (int i=1;i<=n;i++)
                _flowers.Add(new TrailPoint(prev+(point-prev)*(i/(double)n),t,_flowerIndex++));
            if (_flowers.Count>42) _flowers.RemoveRange(0,_flowers.Count-42);
            if (_bursts.Count==0 || t-_bursts[_bursts.Count-1]>.84)
            {
                _bursts.Add(t);
                if (_bursts.Count>3) _bursts.RemoveAt(0);
            }
        }

        private void Floret(DrawingContext dc,double x,double y,double u,int index,double size)
        {
            if (u<=0 || u>=1) return;
            int color=_white ? (index%4==3?4:3) : (index%5==3?2:index%2);
            bool flower=index%4==0;
            double scale=size*(.48+.46*Math.Sin(Math.PI*u)+.24*Ease(u*10));
            double angle=(index%2==0?-1:1)*(.54+1.1*u+.7*Math.Sin(6*u+index));
            if (flower || index%7==1)
            {
                Drawing icon=flower?(_white?IdleAct.Daisy:color==2?AmberFlower:CoralFlower):FX.Gold;
                FX.Put(dc,icon,x,y,scale*(flower?(_white?.65:1):.74),angle,Fade(u,.6));
                return;
            }
            double squash=.54+.45*Math.Abs(Math.Sin(6*u+index));
            double a=scale*Math.Cos(angle),b=scale*Math.Sin(angle);
            dc.PushTransform(new MatrixTransform(a,b,-b*squash,a*squash,x,y));
            dc.PushOpacity(Fade(u,.6));
            dc.DrawDrawing(Leaves[color]);dc.Pop();dc.Pop();
        }

        private static readonly Pen BreezeEdge=FX.Stroke(FX.ColorBrush("2FA06040"),5.1);
        private static readonly Pen BreezeLight=FX.Stroke(FX.ColorBrush("FFF4CB"),2.8);
        private static void Breeze(DrawingContext dc,double u)
        {
            dc.PushOpacity(Fade(u,.46));
            for (int i=0;i<2;i++)
            {
                var path=new StreamGeometry();
                using (var p=path.Open())
                {
                    p.BeginFigure(new Point(173-33*u,185-i*9),false,false);
                    p.QuadraticBezierTo(new Point(150-40*u,187-i*9),new Point(131-48*u,173-i*13),true,true);
                }
                path.Freeze();
                dc.DrawGeometry(null,BreezeEdge,path);
                dc.DrawGeometry(null,BreezeLight,path);
            }
            dc.Pop();
        }

        private void DrawBloom(DrawingContext dc,double t)
        {
            var palm=_white?new Point(176,193):new Point(159,192);
            foreach (double start in Bursts)
            {
                double age=t-start;
                if (age<0 || age>2) continue;
                Twinkle(dc,palm.X,palm.Y-5,age,-1);
                if (_white && age<.7) Breeze(dc,age/.7);
                for (int j=0;j<10;j++)
                {
                    double u=(age-j*.034)/(_white?1.61:1.34);
                    if (u<0 || u>1) continue;
                    int k=j+(int)(start*121);
                    double x=palm.X-(_white?82+62*Seed(k):53+65*Seed(k))*(1-(1-u)*(1-u))
                        +14*Math.Sin((_white?7:4)*u)*Math.Cos(k);
                    double y=palm.Y+(_white?25:89)*u-(_white?31+46*Seed(k+8):92+49*Seed(k+8))*Math.Sin(Math.PI*u)
                        +13*Math.Sin(7*u+j)*u;
                    Floret(dc,x,y,u,j+4,j%4==0?1.04:.85);
                }
            }
            var body=GardenMotion(t);
            dc.PushTransform(new TranslateTransform(-body.OffsetX,-body.OffsetY));
            IList<TrailPoint> marks=_lastMove<0?(IList<TrailPoint>)Sweep:_flowers;
            foreach (var mark in marks)
            {
                int j=mark.Index;
                double u=(t-mark.At)/(1.19+Seed(j+52)*.56);
                if (u<=0 || u>=1) continue;
                double side=j%2==1?1:-1;
                double x=mark.Position.X+side*(8+36*Seed(j))*Math.Sin(u*Math.PI*.77)+8*Math.Sin(6*u+j);
                double y=mark.Position.Y+u*u*(_white?120:172)-(_white?25:36)*Math.Sin(Math.PI*u)+21*Math.Sin(j)*u;
                // The center of the trail passes behind the painted face.
                if (x>151 && x<286 && y>91 && y<205) continue;
                Floret(dc,x,y,u,j,.79+.25*Seed(j));
                if (u<.67 && j%3==0) FX.Put(dc,FX.Gold,mark.Position.X+12*side,mark.Position.Y+10-37*u,.39,-u,Fade(u/.67,.32));
            }
            dc.Pop();
        }
    }
}
