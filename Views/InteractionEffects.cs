using System;
using System.Windows;
using System.Windows.Media;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal sealed partial class InteractionAct
    {
        private static readonly Drawing Petal=FX.Sticker("M-8 0Q-2-9 9 0Q0 9-8 0Z","FFFAED","DFB779",1.1);
        private static readonly Drawing Note=FX.Art(dc=>{
            var stem=Geometry.Parse("M0 5V-10Q1-7 7-7");
            dc.DrawGeometry(null,FX.Stroke(FX.ColorBrush("8C3F2D"),4.9),stem);
            dc.DrawGeometry(null,FX.Stroke(FX.ColorBrush("FF8B70"),2.4),stem);
            dc.DrawEllipse(FX.ColorBrush("FF705A"),FX.Stroke(FX.ColorBrush("923A28"),1.4),new Point(-4,6),5,3.8);
        });
        private static readonly Drawing Glimmer=FX.Art(dc=>
            dc.DrawEllipse(FX.ColorBrush("FFD46F"),FX.Stroke(FX.ColorBrush("CF7938"),1.2),new Point(),3,3));
        private static readonly Drawing Plane=FX.Art(dc=>{
            dc.DrawDrawing(FX.Sticker("M-21-2L18-14 5 15-5 7-12 12-11 4Z","FFFAF0","A76938",1.7));
            dc.DrawGeometry(FX.ColorBrush("EFB975"),FX.Stroke(FX.ColorBrush("AA7035"),1.1),
                Geometry.Parse("M-11 4L16-13-6 6-12 12Z"));
        });
        private static readonly Pen Rim=FX.Stroke(Brushes.White,5);
        private static readonly Pen Pink=FX.Stroke(FX.ColorBrush("EF8570"),2),Ochre=FX.Stroke(FX.ColorBrush("D99E38"),2);
        private static readonly Geometry Arc=Geometry.Parse("M-18 2Q0-2 18 2");
        private static readonly Pen Ink=FX.Stroke(FX.ColorBrush("945343"),8.3),LightInk=FX.Stroke(FX.ColorBrush("B87C53"),8.3);
        private static readonly Point[] RedKeys={
            new Point(508,849),new Point(704,883),new Point(447,884),new Point(739,915),
            new Point(493,919),new Point(631,882),new Point(404,917),new Point(677,917),
            new Point(545,881),new Point(594,881),new Point(459,849),new Point(657,916)
        };
        private static readonly Point[] WhiteKeys={
            new Point(615,990),new Point(739,930),new Point(650,1011),new Point(695,986),
            new Point(664,972),new Point(729,963),new Point(586,1023),new Point(697,945),
            new Point(625,1040),new Point(740,930),new Point(664,972),new Point(729,963)
        };
        private static readonly Drawing GoldCap=KeyCap(false,"FFBA38"),RoseCap=KeyCap(false,"FF8059"),RoundCap=KeyCap(true,"FFBE38");
        private static readonly Drawing Rays=FX.Art(dc=>{
            var path=Geometry.Parse("M-12-8L-21-18M5-11L9-26");
            dc.DrawGeometry(null,FX.Stroke(FX.ColorBrush("FFF5CB"),12),path);
            dc.DrawGeometry(null,FX.Stroke(FX.ColorBrush("F79D39"),6),path);
        });
        private static readonly Drawing Halo=FX.Art(dc=>{
            var fill=new RadialGradientBrush(Color.FromRgb(255,250,200),Color.FromArgb(0,255,168,50));
            fill.GradientStops.Add(new GradientStop(Color.FromArgb(119,255,203,70),.48));
            dc.DrawEllipse(fill,null,new Point(),59,59);
        });

        private static Drawing KeyCap(bool round,string fill)
        {
            return FX.Art(dc=>{
                var color=FX.ColorBrush(fill);
                if (round) dc.DrawEllipse(color,FX.Stroke(FX.ColorBrush("BD6F20"),4),new Point(),22,7);
                else dc.DrawRoundedRectangle(color,FX.Stroke(FX.ColorBrush("D8762A"),3),new Rect(-17,-9,34,17),7,7);
                dc.DrawEllipse(FX.ColorBrush("FFFCDA"),null,new Point(-3,-3),10,2.7);
            });
        }

        private static double Ease(double x) { return .5-.5*Math.Cos(Math.PI*Math.Min(1,Math.Max(0,x))); }
        private static double Fade(double u,double end) { return Ease(u/.13)*(1-Ease((u-end)/(1-end))); }

        private static void Twinkle(DrawingContext dc,double x,double y,double age,int sign)
        {
            for (int j=0;j<3;j++)
            {
                double u=(age-.055*j)/.5;
                if (u<=0 || u>=1) continue;
                double angle=-1.4+j*.73,dist=7+15*(1-Math.Pow(1-u,3));
                FX.Put(dc,j==1?FX.Gold:Glimmer,x+sign*dist*Math.Cos(angle),y+dist*Math.Sin(angle),
                    .42+.17*Math.Sin(Math.PI*u),angle+1.4,Fade(u,.3));
            }
        }

        private void Caress(DrawingContext dc,Beat beat,double age)
        {
            int sign=beat.Index%2==0?1:-1;
            double center=216+beat.X*.44;
            for (int j=0;j<(beat.Index==0?6:3);j++)
            {
                double u=(age-.082*j)/(_white?1.32:1.17);
                if (u<=0 || u>=1) continue;
                int side=j%2==0?sign:-sign, k=j+5*beat.Index;
                double dx=side*(50+k*23%42);
                double x=center+dx*(1-Math.Pow(1-u,2.2))+9*Math.Sin(5*u+k);
                double y=67+Math.Abs(dx)*.13-52*Math.Sin(Math.PI*.96*u)+u*(_white?67:21)+1.4*j;
                Drawing shape=j%3==2?FX.Gold:!_white?FX.Heart:j%3==0?IdleAct.Daisy:Petal;
                double size=(j%3==0?.98:.66)*(.63+.46*Math.Sin(Math.PI*u));
                FX.Put(dc,shape,x,y,size*(shape==Petal?1:.7),Math.Sin(u*4+k)*.47+(_white?1.9*u:0),Fade(u,.46));
            }
            for (int j=0;j<2;j++)
            {
                double u=(age-.16*j)/.6;
                if (u<=0 || u>=1) continue;
                double a=sign*(.72*u-.34);
                dc.PushOpacity(.9*Fade(u,.56));
                dc.PushTransform(new TranslateTransform(center+101*Math.Sin(a),151-j*9-101*Math.Cos(a)));
                dc.PushTransform(new RotateTransform(a*180/Math.PI));
                dc.DrawGeometry(null,Rim,Arc);
                dc.DrawGeometry(null,_white?Ochre:Pink,Arc);
                dc.Pop();dc.Pop();dc.Pop();
            }
            Twinkle(dc,216+sign*83,122,age-.12,sign);
            Twinkle(dc,216-sign*89,145,age-.36,-sign);
        }

        // Convert prop coordinates from each original painting to preview units.
        private static readonly Transform RedBoard=Board(592,1319,265.0/1310),MintBoard=Board(590,1217,252.0/1186);
        private static Transform Board(int x,int y,double scale)
        {
            var transform=new MatrixTransform(scale,0,0,scale,216-x*scale,354-y*scale);
            transform.Freeze();
            return transform;
        }

        private void Strike(DrawingContext dc,int index,double age)
        {
            int side=index%2==0?-1:1;
            if (age<.33)
            {
                dc.PushTransform(_white?MintBoard:RedBoard);
                var key=(_white?WhiteKeys:RedKeys)[index];
                double u=age/.33,a=Math.Sin(Math.PI*Math.Sqrt(u));
                FX.Put(dc,Halo,key.X,key.Y,1,0,a);
                FX.Put(dc,_white?RoundCap:index%4==0?RoseCap:GoldCap,key.X,key.Y+5*a,1,0,a);
                FX.Put(dc,Rays,key.X+side*7,key.Y-21-31*u,1.04,0,Fade(u,.39));
                if (!_white) FX.Put(dc,FX.Gold,side==1?802:373,754-65*u,1.95,side*.4,Fade(u,.39));
                dc.Pop();
            }
            if (_white && index==11) Fly(dc,(age-.06)/1.4);
            if (index%3!=0 || age>=.87) return;
            double p=age/.87;
            double x=216+side*((_white?111:94)+24*p)+5*Math.Sin(Math.PI*p);
            double y=248-83*p+9*Math.Cos(Math.PI*p);
            var shape=index%6!=0?FX.Gold:_white?IdleAct.Daisy:Note;
            FX.Put(dc,shape,x,y,(shape==Note?1:.72)*(.83+.28*Math.Sin(Math.PI*p)),
                .32*side+.2*Math.Sin(5*p),Fade(p,.5));
            Twinkle(dc,216+side*(_white?104:71),_white?296:270,age,side);
        }

        // Abstract printed strokes only. No input characters enter the drawing.
        private static void Letter(DrawingContext dc,Beat beat,double time)
        {
            double age=time-beat.At;
            dc.PushTransform(MintBoard);
            dc.PushTransform(new MatrixTransform(1,-.11,-.38,1,911,730));
            if (beat.Index==11) dc.PushOpacity(1-Ease((age-.28)/.5));
            for (int i=0;i<=Math.Min(10,beat.Index);i++)
            {
                int row=i/4,col=i%4;
                double w=(col==3?20:31)*(i==beat.Index?Ease(age/.12):1);
                dc.DrawLine(row==1?LightInk:Ink,new Point(col*40,row*36),new Point(col*40+w,row*36));
            }
            if (beat.Index>=10) FX.Put(dc,FX.Heart,148,74,1.25);
            if (beat.Index==11) dc.Pop();
            dc.Pop();dc.Pop();
        }

        private static Point Flight(double u)
        {
            return new Point(298+102*u+12*Math.Sin(4.9*u),247-209*u+20*Math.Sin(4.6*u));
        }

        private static void Fly(DrawingContext dc,double u)
        {
            if (u<=0 || u>=1) return;
            for (int j=1;j<=13;j++)
            {
                double z=u-.035*j;
                if (z<0) break;
                Point dot=Flight(z);
                FX.Put(dc,Glimmer,dot.X,dot.Y,.39,0,Fade(u,.64));
            }
            Point pos=Flight(u);
            FX.Put(dc,Plane,pos.X,pos.Y,.65+.42*Ease(2*u),-.13-.48*u,Fade(u,.8));
        }
    }
}
