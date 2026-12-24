using System;
using System.Windows;
using System.Windows.Media;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal sealed partial class CampusAct
    {
        internal sealed partial class Recess
        {
            // Same prop coordinates as the approved 720 × 960 reel. Only the
            // paper plane travels behind the figure. All other marks are in front.
            private static readonly Brush Ink=ColorOf("8D4332"), Cream=ColorOf("FFF7DB"),
                Amber=ColorOf("FFC547"), Coral=ColorOf("F15D50"), Mint=ColorOf("A6E5C7");
            private static readonly Drawing Charms=FX.Art(dc=>{
                var edge=ColorOf("815E54");
                Path(dc,"M0 0L-7 13 M0 0L7 22",null,edge,3.7);
                Path(dc,"M0 0L-7 13 M0 0L7 22",null,Ivory,1.9);
                for(int j=0;j<2;j++)
                {
                    dc.PushTransform(new TranslateTransform(j==0?-7:7,j==0?14:23));
                    dc.DrawGeometry(Ivory,FX.Stroke(edge,1.2),Star(j==0?6:7.6));
                    dc.Pop();
                }
            });

            private static Drawing Light(string color,string edge)
            {
                return FX.Sticker("M0 -22 Q2 -2 16 0 Q2 2 0 22 Q-2 2 -16 0 Q-2 -2 0 -22Z",color,edge,1.7);
            }
            private static readonly Drawing SunLight=Light("FFC547","EA8628"),
                SilverLight=Light("FFF8E3","BE7961"), LeafLight=Light("A6E5C7","BE7961"),
                PinkLight=Light("FFABC8","BE7961");
            private static void Flash(DrawingContext dc,double x,double y,double size,double t,double delay,Drawing light=null)
            {
                double p=Bell((t-delay)/.69);
                FX.Put(dc,light??SunLight,x,y-12*p,size*p/16,(p-.5)*.48,p);
            }
            private static Drawing Love(string color)
            {
                return FX.Art(dc=>{
                    Path(dc,"M0 -9 C-10 -29 -36 -8 0 16 C36 -8 10 -29 0 -9Z",ColorOf(color),Cream,2.5);
                    Dot(dc,-8,-8,2.4,Cream);
                });
            }
            private static readonly Drawing Cherry=Love("F15D50"), Pink=Love("FF7898"), Peach=Love("FF9E81");
            private static readonly Drawing Daisy=FX.Art(dc=>{
                var edge=ColorOf("E69859");
                for(int i=0;i<5;i++)
                {
                    dc.PushTransform(new RotateTransform(72*i));
                    Dot(dc,0,-13,8,Ivory,edge,2.3,10);
                    dc.Pop();
                }
                Dot(dc,0,0,7.6,Amber,ColorOf("D98227"),2);
            });

            private static void Rays(DrawingContext dc,double x,double y,double r,double t)
            {
                double p=Bell(t);
                if(p<=0) return;
                for(int j=-1;j<=1;j++)
                {
                    double a=r+j*.58,m=11+9*p,n=m+(j==0?31:18)*p;
                    var start=new Point(x+Math.Cos(a)*m,y+Math.Sin(a)*m);
                    var end=new Point(x+Math.Cos(a)*n,y+Math.Sin(a)*n);
                    dc.DrawLine(FX.Stroke(Cream,10),start,end);
                    dc.DrawLine(FX.Stroke(Amber,5.8),start,end);
                }
            }

            private static readonly Drawing Glider=FX.Art(dc=>{
                const string body="M66 0L-53 -39L-34 1L-49 35Z";
                Outline(dc,body,Ivory,Ink,3.6);
                Path(dc,"M-34 1L66 0L-23 14L-40 25Z",ColorOf("A5D7EC"),Ink,2.7);
                Path(dc,"M-53 -39L66 0L-34 1Z",ColorOf("EBF8FF"),Ink,3.2);
                Path(dc,"M-49 35L-15 14L66 0Z",ColorOf("FFAE94"),Ink,2.7);
                FX.Put(dc,Cherry,-19,-11,.425,.12);
            });
            private static Point Flight(double p)
            {
                if(p<.48)
                {
                    double m=p/.48;
                    return new Point(196-474*m+473*m*m,470-131*m-193*m*m);
                }
                double u=(p-.48)/.52;
                return new Point(195+578*u-110*u*u,146-288*u+422*u*u);
            }
            private static void Plane(DrawingContext dc,double t)
            {
                double u=Clamp((t-.27)/1.88),v=Ease((t+.15)/.22)*Ease((2.22-t)/.22);
                if(v>0)
                {
                    dc.PushOpacity(v);
                    for(int k=0;k<16;k++)
                    {
                        double p=u-k*.018-.07;
                        if(p<=0)break;
                        var trail=Flight(p);
                        Dot(dc,trail.X,trail.Y,4.8-k*.25,k%2==1?Coral:Amber,Cream,1.6);
                    }
                    Point at=Flight(u);
                    Vector direction=at-Flight(u-.003);
                    double scale=(1-.43*Ease(u/.42)+.10*Ease((u-.62)/.38))*(.96+.04*Math.Cos(t*10));
                    FX.Put(dc,Glider,at.X,at.Y,scale,u==0?-2.95:Math.Atan2(direction.Y,direction.X));
                    dc.Pop();
                }
                Flash(dc,118,454,13,t,.17); Flash(dc,181,269,16,t,.66);
                Flash(dc,563,138,16,t,1.48); Flash(dc,625,304,12,t,1.91);
                FX.Put(dc,Cherry,634,271-46*Ease((t-2)/.58),.95*Bell((t-1.95)/.68),.2);
            }

            private static readonly Drawing GumBubble=FX.Art(dc=>{
                var fill=new RadialGradientBrush { GradientOrigin=new Point(.35,.27),RadiusX=.54,RadiusY=.54 };
                fill.GradientStops.Add(new GradientStop(Color.FromRgb(255,223,235),0));
                fill.GradientStops.Add(new GradientStop(Color.FromRgb(255,178,206),.42));
                fill.GradientStops.Add(new GradientStop(Color.FromRgb(251,128,161),.85));
                fill.GradientStops.Add(new GradientStop(Color.FromRgb(255,201,219),1));
                Dot(dc,0,0,75,fill,ColorOf("CE597A"),4);
                Dot(dc,0,0,69,null,ColorOf("FFCED9"),3);
                Path(dc,"M-52 -21Q-47 -40 -25 -48",null,Ivory,10);
                Dot(dc,-11,-52,4.8,Ivory);
                Path(dc,"M45 34Q39 44 21 49",null,ColorOf("FFEFEb"),5);
            });
            private static readonly Drawing Bead=FX.Art(dc=>{
                Dot(dc,0,0,10,ColorOf("FFBACA"),ColorOf("F27992"),2);
                Dot(dc,-3,-4,3.6,Ivory);
            });
            private static readonly Brush Ring=ColorOf("FF8FA4");
            private static void Bubbles(DrawingContext dc,double t)
            {
                double age=t-1.51;
                if(age<0)
                {
                    double r=(9+59*Ease((t+.09)/1.3))*(1+.025*Math.Sin(11*t));
                    FX.Put(dc,GumBubble,360,476+r*.55,r/75,0,.93);
                }
                else if(age<.83)
                {
                    double p=age/.83,m=Out(p),fade=Ease((1-p)*2);
                    if(age<.22)
                    {
                        dc.PushOpacity(1-age/.22);
                        Dot(dc,360,512,65+m*99,null,Ring,7*(1-age/.22));
                        dc.Pop();
                    }
                    for(int j=0;j<12;j++)
                    {
                        double a=(j%6-2.5)*.41,side=j<6?1:-1;
                        double x=360+side*(65+m*(151+34*Math.Sin(j*17)))*Math.Cos(a);
                        double y=512+(55+m*61)*Math.Sin(a)-59*p*p;
                        if(y<465 && Math.Abs(x-360)<142)continue;
                        switch(j%3)
                        {
                            case 0: FX.Put(dc,Pink,x,y,(10+6*(j%2))*fade/20,.28*Math.Sin(j+1),fade); break;
                            case 1: FX.Put(dc,SunLight,x,y,11*fade/16,0,fade); break;
                            default: FX.Put(dc,Bead,x,y,fade,0,fade); break;
                        }
                    }
                }
                Flash(dc,455,468,15,t,.78); Flash(dc,249,514,11,t,.91,PinkLight);
                Flash(dc,193,422,18,t,1.48); Flash(dc,518,410,15,t,1.61);
            }

            private static readonly Geometry CatLine=Geometry.Parse(
                "M-28 4Q-33 -8 -29 -25L-12 -15Q1 -19 12 -15L28 -25Q33 -10 28 4C42 35 -44 35 -28 4Z");
            private static readonly Brush Blush=ColorOf("FFB6A3");
            private static void CatFace(DrawingContext dc,double p,Brush stroke,Brush fill=null)
            {
                if(p<=0)return;
                var pen=new Pen(stroke,4) { LineJoin=PenLineJoin.Round,StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round };
                // WPF dash lengths are multiples of the pen width.
                if(p<1)pen.DashStyle=new DashStyle(new[]{61.5*p,65},0);
                dc.DrawGeometry(fill,pen,CatLine);
                if(p>.52)
                {
                    for(int side=-1;side<=1;side+=2)
                    {
                        Dot(dc,12*side,3,2.8,stroke,null,0,3.5);
                        Dot(dc,18.6*side,10,4.4,Blush,null,0,2.7);
                    }
                    Path(dc,"M-6 9Q-3 14 0 9Q3 14 6 9",null,stroke,2.4);
                }
                if(p>.77)Path(dc,"M-23 8L-36 6M-23 13L-36 17M23 8L36 6M23 13L36 17",null,stroke,2.6);
            }
            private static readonly Drawing MintCat=FX.Art(dc=>{
                CatFace(dc,1,ColorOf("428876"),ColorOf("E5FFF3"));
                Path(dc,"M-24 -17L-16 -13L-24 -9ZM24 -17L16 -13L24 -9Z",ColorOf("FFA291"));
            });
            private static readonly Brush DustEdge=ColorOf("70B99D");
            private static void Chalk(DrawingContext dc,double t)
            {
                Push(dc,393,586,.78,-.085,Ease(t/.1));
                CatFace(dc,Ease((t-.06)/1.01),Ivory);
                Pop(dc);
                double u=Ease((t-.72)/.59);
                FX.Put(dc,MintCat,552+46*u,425-126*u-7*Math.Sin((t-1.25)*6),1.83*(u+.09*Bell((t-.95)/.42)),
                    .14*Math.Sin(t*5),Ease((t-.74)/.36)*Ease((2.57-t)/.36));
                for(int j=0;j<6;j++)
                {
                    double p=Bell((t-.36-j*.095)/.9);
                    if(p>0)Dot(dc,521+Math.Sin(j*3)*26*p,433-70*p-j*5,5*p,j%2==1?Mint:Cream,DustEdge,1.5);
                }
                Flash(dc,537,419,14,t,.1,LeafLight); Flash(dc,652,281,14,t,1.14);
                Flash(dc,562,227,11,t,1.54,LeafLight);
                FX.Put(dc,Cherry,657,203-42*Ease((t-1.6)/.8),.85*Bell((t-1.46)/1.11),.25);
            }

            private static readonly Point[] Blossoms={new Point(134,670),new Point(87,587),new Point(95,493),
                new Point(151,308),new Point(203,217)};
            private static void Walk(DrawingContext dc,double t)
            {
                Rays(dc,158,354,-2.44,t/.62);
                for(int i=0;i<Blossoms.Length;i++)
                {
                    double p=(t-.16-.22*i)/1.32,s=Bell(p);
                    FX.Put(dc,Daisy,Blossoms[i].X+13*Math.Sin(p*5+i),Blossoms[i].Y-60*p,
                        (i%2==1?17:23)*s/24,.6*i+2*p,s);
                }
                Flash(dc,588,487,18,t,.36); Flash(dc,630,531,11,t,.56);
                Flash(dc,516,644,12,t,1.32); Flash(dc,168,240,13,t,1.67);
            }

            private static readonly Drawing Diamond=FX.Art(dc=>{
                const string d="M0 -57L46 -6L0 61L-46 -6Z";
                Path(dc,d,Cream,Ivory,10);
                Path(dc,"M0 -57V-6H-46ZM46 -6H0V61Z",ColorOf("FF7560"));
                Path(dc,d,null,Ink,4);Path(dc,"M0 -57V61M-46 -6H46",null,Ink,2.5);
                FX.Put(dc,Daisy,0,-6,.64);
            });
            private static readonly Drawing Bird=FX.Art(dc=>Path(dc,"M-21 -8Q-5 -7 0 5Q5 -7 22 -8",null,ColorOf("75AABE"),5));
            private static readonly Brush StringInk=ColorOf("B47954");
            private static void Kite(DrawingContext dc,double t)
            {
                double u=Ease((t+.05)/1.18),x=618-44*u+17*Math.Sin(t*3.2),y=343-u*184+13*Math.Sin(4*t);
                dc.PushOpacity(Ease((t+.08)/.22)*Ease((2.4-t)/.22));
                var cord=new StreamGeometry();
                using(var g=cord.Open())
                {
                    g.BeginFigure(new Point(482,522),false,false);
                    g.BezierTo(new Point(622,510),new Point(x-69,y+137),new Point(x,y),true,false);
                }
                dc.DrawGeometry(null,FX.Stroke(Ivory,5),cord);
                dc.DrawGeometry(null,FX.Stroke(StringInk,2.2),cord);
                Push(dc,x,y,1-.28*u,.32+.17*Math.Sin(4.4*t),1);
                dc.DrawDrawing(Diamond);
                double w=13*Math.Sin(6*t);
                var tail=new StreamGeometry();
                using(var g=tail.Open())
                {
                    g.BeginFigure(new Point(0,61),false,false);
                    g.QuadraticBezierTo(new Point(w,82),new Point(-w,108),true,false);
                }
                dc.DrawGeometry(null,FX.Stroke(Ink,2.8),tail);
                for(int j=0;j<2;j++)
                {
                    Push(dc,j==0?w*.47:-w,73+31*j,1,.25*Math.Sin(t*5+j),1);
                    Path(dc,"M-12 -6L12 6V-6L-12 6Z",j==0?Coral:Amber,Ink,2.5);
                    Pop(dc);
                }
                Pop(dc); dc.Pop();
                Flash(dc,116,325,14,t,.36); Flash(dc,656,181,16,t,.81);
                Flash(dc,526,106,12,t,1.16); Flash(dc,647,254,11,t,1.51);
                for(int i=0;i<2;i++)
                {
                    double v=(t-.48*i)/1.48;
                    FX.Put(dc,Bird,93+80*v,201-49*i-51*v,.8+.2*i,-.22,Bell(v));
                }
            }

            private static readonly Drawing Paw=FX.Art(dc=>{
                var fill=ColorOf("F8A157");
                Dot(dc,0,4,13,fill,Cream,2.5,10);
                for(int j=-1;j<=1;j++)Dot(dc,13*j,-13+Math.Abs(j)*6,5.5,fill,Cream,2,7);
            });
            private static void Awake(DrawingContext dc,double t)
            {
                for(int j=0;j<3;j++)
                {
                    double p=(t-.11-j*.22)/1.18;
                    FX.Put(dc,Paw,157-29*(j%2)+11*Math.Sin(t*4),677-j*68-69*p,1.25*Bell(p),-.49+.21*j,Bell(p));
                }
                double a=Bell((t-.46)/1.48);
                FX.Put(dc,Cherry,559+13*Math.Sin(t*5),698-84*Ease(t/1.69),1.45*a,.2,a);
                FX.Put(dc,Peach,620,665-124*Ease((t-.69)/1.65),.9*Bell((t-.72)/1.44),-.3);
                Rays(dc,195,533,-2.88,t/.6);
                Flash(dc,545,497,13,t,.37);Flash(dc,303,661,10,t,.73);
                Flash(dc,156,342,15,t,1.27);Flash(dc,571,298,10,t,1.51);
            }
        }
    }
}
