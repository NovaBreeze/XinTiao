using System;
using System.Windows;
using System.Windows.Media;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal sealed partial class InteractionAct
    {
        // Same 432 x 388 coordinates and timing as the approved pointer study.
        // These marks move with the cel, never with individual facial features.
        private static readonly Drawing Puff=FX.Art(dc=>{
            dc.DrawGeometry(FX.ColorBrush("FFFDF6"),FX.Stroke(FX.ColorBrush("C58557"),1.8),
                Geometry.Parse("M-15 3C-10 2-16-11-6-10C-3-19 10-16 10-8C20-5 15 7 8 7C4 16-6 11-7 7Q-11 4-15 3Z"));
            dc.DrawGeometry(null,FX.Stroke(FX.ColorBrush("FFCFAB"),2.4),Geometry.Parse("M7-6Q11-3 8 1"));
        });
        private static readonly Drawing Question=FX.Art(dc=>{
            var path=Geometry.Parse("M-10-9C-7-24 18-19 9-5C6 0 0-3 0 5");
            var gold=FX.ColorBrush("FFCE61");
            var outline=FX.ColorBrush("986034");
            dc.DrawGeometry(null,FX.Stroke(Brushes.White,11),path);
            dc.DrawGeometry(null,FX.Stroke(outline,7.6),path);
            dc.DrawGeometry(null,FX.Stroke(gold,4.3),path);
            dc.DrawEllipse(Brushes.White,null,new Point(0,14),5.7,5.7);
            dc.DrawEllipse(gold,FX.Stroke(outline,1.5),new Point(0,14),3.6,3.6);
        });
        private static readonly Pen RayEdge=FX.Stroke(FX.ColorBrush("FFF8DD"),7);
        private static readonly Pen RayCore=FX.Stroke(FX.ColorBrush("ED8A39"),3.4);

        private static void Ray(DrawingContext dc,double x,double y,double angle,double age)
        {
            double u=age/.66;
            if (u<=0 || u>=1) return;
            var direction=new Vector(Math.Sin(angle),-Math.Cos(angle));
            var start=new Point(x,y)+direction*(4+12*u);
            var end=new Point(x,y)+direction*(7+13*u+11*Math.Sin(Math.PI*u));
            dc.PushOpacity(Fade(u,.49));
            dc.DrawLine(RayEdge,start,end);
            dc.DrawLine(RayCore,start,end);
            dc.Pop();
        }

        private void Cheek(DrawingContext dc,double t)
        {
            if (!_white)
            {
                double p=(t-.025)/1.15;
                if (p>0 && p<1)
                {
                    double a=1-Math.Pow(1-p,3);
                    dc.PushTransform(new MatrixTransform(_side,0,0,1,216,171));
                    FX.Put(dc,Puff,78+56*a,-11-42*p,1.15*(.4+.6*Ease(p/.15)+.2*Bump(p-.06,.19)),p*.28,Fade(p,.59));
                    if (p>.16) FX.Put(dc,Puff,87+32*a,-4-24*p,.46,p*.23,Fade((p-.16)/.84,.48));
                    dc.Pop();
                }
                for (int i=-1;i<=1;i++)
                    Ray(dc,216-_side*73,119,-_side*(.8+i*.52),t-.13-(i+1)*.043);
                Twinkle(dc,216+_side*107,129,t-.71,_side);
                return;
            }
            for (int j=0;j<6;j++)
            {
                int side=j%2==0?_side:-_side;
                double u=(t-.07-.103*j)/1.28;
                if (u<=0 || u>=1) continue;
                double x=216+side*(67+48*(1-(1-u)*(1-u))+8*Math.Sin(6*u+j));
                double y=180-61*Math.Sin(u*Math.PI*.9)+60*u+10*Math.Cos(j);
                FX.Put(dc,j%3==0?IdleAct.Daisy:Petal,x,y,j%3==0?.58:.82+.13*Math.Sin(8*u),
                    side*(.42+2.85*u+j),Fade(u,.57));
            }
            Twinkle(dc,216+_side*64,183,t-.08,_side);
            Twinkle(dc,216-_side*75,151,t-.38,-_side);
        }

        private static void FloatMark(DrawingContext dc,int j,double t,int side,double size,Drawing icon)
        {
            double u=t/1.49;
            if (u<=0 || u>=1) return;
            double x=216+side*(91+29*Math.Sin(Math.PI*.76*u)+9*Math.Sin(j+u*5));
            double y=203-128*u+13*Math.Cos(j*2);
            FX.Put(dc,icon,x,y,size*(.79+.25*Math.Sin(Math.PI*u)),side*(.1+.35*Math.Sin(6*u+j)),Fade(u,.62));
        }

        private void Near(DrawingContext dc,double t)
        {
            if (!_white)
            {
                for (int i=0;i<2;i++)
                {
                    double age=t-.03-i*.74;
                    for (int k=-1;k<=1;k++) Ray(dc,136,181,-1.12+k*.45,age-.04*(1+k));
                    Twinkle(dc,118,183,age-.06,-1);
                }
                FloatMark(dc,0,t-.21,1,.76,FX.Gold);
                FloatMark(dc,1,t-.52,1,.75,Note);
                return;
            }
            for (int i=0;i<2;i++)
            {
                double age=t-1.04*i;
                FX.Put(dc,FX.Glow,277,115,34,0,.73*Bump(age,.84));
                Twinkle(dc,285,100,age-.12,1);
            }
            for (int i=0;i<4;i++)
            {
                double u=(t-.08-i*.24)/1.21;
                if (u<=0 || u>=1) continue;
                double lift=Math.Sin(u*Math.PI);
                FX.Put(dc,i%2==0?IdleAct.Daisy:FX.Gold,115-21*lift+i*3,181-86*u-10*(i%2),
                    .72*(.75+.19*lift),u*2-.8,Fade(u,.56));
            }
        }

        private void Hold(DrawingContext dc,double t)
        {
            if (t>2.62) return;
            if (!_white)
            {
                for (int j=0;j<6;j++)
                    FloatMark(dc,j,t-.08-j*.19,j%2==0?-1:1,j%3==0?.98:j%3==1?.76:.57,j%3==2?FX.Gold:FX.Heart);
                Twinkle(dc,121,210,t-.19,-1);
                Twinkle(dc,311,210,t-.29,1);
                return;
            }
            double u=(t-.08)/2.06;
            if (u>0 && u<1)
            {
                double x=300+6*Math.Sin(6*u),y=70-14*Ease(u/.2)-3*Math.Sin(u*9);
                FX.Put(dc,Question,x,y,1.1+.17*Bump(u,.24),.22-.26*Math.Sin(6*u),Fade(u,.78));
                Twinkle(dc,x+8,y+10,t-.27,1);
            }
            FloatMark(dc,4,t-.51,-1,.48,FX.Gold);
            FloatMark(dc,5,t-.82,1,.45,IdleAct.Daisy);
        }
    }
}
