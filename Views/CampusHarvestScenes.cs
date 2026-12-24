using System;
using System.Windows;
using System.Windows.Media;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal sealed partial class CampusAct
    {
        internal sealed partial class Harvest
        {
            private static readonly Brush TrayShadow=ColorOf("428E4137"), BasketShadow=ColorOf("47793528"),
                Reflection=ColorOf("BDFFFFFF"), RoadInk=ColorOf("BD5A40");
            private static readonly Pen ArcEdge=FX.Stroke(Ivory,9), ArcInk=FX.Stroke(Gold,5);
            private static readonly Geometry Road=RoadShape();

            private static Geometry RoadShape()
            {
                var path=Geometry.Parse("M411 511C541 552 620 501 579 466C527 421 645 435 627 354");
                path.Freeze();
                return path;
            }

            private static Pen Dashes(Brush stroke,double width,double dash,double gap,double phase=0)
            {
                var pen=new Pen(stroke,width) { DashCap=PenLineCap.Round,
                    DashStyle=new DashStyle(new[]{dash/width,gap/width},phase/width) };
                pen.Freeze();
                return pen;
            }

            private void Breakfast(DrawingContext dc,double t)
            {
                double f=Out((t-.05)/.59),land=Bell((t-.58)/.38);
                Dot(dc,137,498,67*f,TrayShadow,null,0,10);
                Prize(dc,t,137-55*(1-f),405-98*(1-f)+3*land,194*(.56+.44*f+.04*land),-.25*(1-f),Ease(t/.24),.52);
                Rays(dc,56,439,-2.86,(t-.53)/.69,Gold);
                Flicker(dc,211,507,t,17,1.43,.12);
                for(int j=0;j<2;j++)
                {
                    double u=(t-.36-1.58*j)/1.67;
                    Heart(dc,511+34*Bell(u),554-145*u,16+9*Bell(u),.32*Math.Sin(5*u),Fade(u),j==1);
                }
            }

            private void Inspect(DrawingContext dc,double t)
            {
                double f=Out((t-.2)/.62),x=1121+10*Math.Sin(4*t),y=421+8*Math.Cos(3*t);
                // Only the glass catches light. The illustrated eye stays untouched.
                for(int j=0;j<2;j++)
                {
                    double u=(t-.12-j*1.87)/.63;
                    if(u<=0 || u>=1) continue;
                    dc.PushClip(new EllipseGeometry(new Point(907,352),49,49));
                    Push(dc,815+184*Ease(u),352,1,.47,.64*Fade(u));
                    dc.DrawRoundedRectangle(Reflection,null,new Rect(-10,-112,20,224),6,6);
                    Pop(dc);
                    dc.Pop();
                }
                dc.PushTransform(new ScaleTransform(.91,.91,987,320));
                for(int j=0;j<4;j++)
                    Dot(dc,972+j*25,356+j*8,3+3*Bell(((t-.1-.09*j)%1.84)/.81),Lemon,Warm,1.4);
                Push(dc,x,y,.66+.34*f,.05*Math.Sin(3*t),f);
                FX.Put(dc,FX.Glow,0,0,138,0,.62);
                for(int j=0;j<4;j++) Arc(dc,114,j*Pi/2+.44+t*.31,.57,ArcEdge,ArcInk);
                Pop(dc);
                Prize(dc,t,1009+f*(x-1009),y-28*(1-f),201*(.12+.88*f+.06*Bell((t-.73)/.36)),0,f);
                dc.Pop();
                Flicker(dc,877,311,t,18,1.6,.56);
                Flicker(dc,952,389,t,13,1.6,.04);
                Rays(dc,1174,320,-.83,(t-.69)/.73,Ink.Coral);
            }

            private void Picnic(DrawingContext dc,double t)
            {
                double f=Out((t-.07)/.66),hop=Bell((t-.1)/.84);
                Dot(dc,1561,687,63,BasketShadow,null,0,9);
                dc.PushClip(new RectangleGeometry(new Rect(1370,100,450,581)));
                Prize(dc,t,1587+22*f+11*Math.Sin(3*t),690-138*f-44*hop,191*(.5+.5*f),-.17+.23*f,f);
                dc.Pop();
                for(int j=0;j<5;j++)
                {
                    double u=(t-.55-.66*j)/1.38;
                    FX.Put(dc,j%2==1?PinkFlower:Flower,1227-77*Bell(u),744-236*u,(15+8*Bell(u))/20,3*u,Fade(u));
                }
                Rays(dc,1691,501,-.56,(t-.53)/.98,Gold);
                Flicker(dc,1662,682,t,13,1.59,.7);
                FX.Put(dc,Chain,1468,661,1,.13*Math.Sin(4*t));
            }

            private static double Curve(double a,double b,double c,double d,double u)
            {
                double v=1-u;
                return a*v*v*v+3*b*u*v*v+3*c*u*u*v+d*u*u*u;
            }

            private void Route(DrawingContext dc,double t)
            {
                dc.PushTransform(new ScaleTransform(.84,.84,426,401));
                double a=2*Ease((t-.06)/1.07),b=a-1;
                dc.DrawGeometry(null,Dashes(Ivory,9,9,16,-24*t),Road);
                dc.DrawGeometry(null,Dashes(RoadInk,4,9,16,-24*t),Road);
                if(a<2)
                {
                    double x=a<1?Curve(411,541,620,579,a):Curve(579,527,645,627,b);
                    double y=a<1?Curve(511,552,501,466,a):Curve(466,421,435,354,b);
                    FX.Put(dc,Charm,x,y,17.0/27,t*3);
                }
                double f=Out((t-.91)/.48);
                Prize(dc,t,629,266+79*(1-f),206*(f+.1*Bell((t-1.03)/.44)),.34*(1-f),f);
                Flicker(dc,409,505,t,15,1.52,.06);
                Rays(dc,701,189,-.63,(t-1.08)/.83,Ink.Coral);
                dc.Pop();
                FX.Put(dc,Leaf,123-35*Bell(t/3),489-126*Bell(t/3),18.0/19,t*1.73,Fade(t/3));
            }

            private static readonly Drawing Crescent=FX.Art(dc=>{
                FX.Put(dc,FX.Glow,0,0,164,0,.8);
                Outline(dc,"M-106 23Q-101 81 -37 84Q38 111 89 52Q60 128 -24 120Q-106 116 -106 23Z",
                    Gradient(0,30,0,113,"FFF4A8","FFCB51"),ColorOf("DF8B41"));
            });

            private void Dream(DrawingContext dc,double t)
            {
                double f=Out(t/.77),x=572+8*Math.Sin(2*t),y=480-10*Math.Sin(3*t)+57*(1-f);
                for(int j=0;j<6;j++)
                {
                    double u=(t+.38*j)%2.42/2.42,sx=j%2==1?1107+39*Math.Cos(4*u+j):525+55*Math.Cos(4*u+j),sy=654-u*421;
                    FX.Put(dc,FX.Glow,sx,sy,33*Bell(u),0,.47);
                    FX.Put(dc,Charm,sx,sy,14*Bell(u)/27,u*2,Fade(u));
                }
                dc.PushTransform(new ScaleTransform(.8,.8,674,343));
                FX.Put(dc,Crescent,x,y,f);
                FX.Put(dc,Charm,x+86*f,y+51*f,16*f/27,t*.24);
                Prize(dc,t,x-7,y-17,176*f,0,f,.64);
                dc.Pop();
                Flicker(dc,804,622,t,14,1.55,.22);
            }

            private static readonly Drawing Paper=FX.Art(dc=>{
                dc.DrawRoundedRectangle(ColorOf("FFF4DF"),FX.Stroke(ColorOf("AA6242"),3.3),new Rect(-108,-116,216,245),12,12);
                dc.DrawRoundedRectangle(null,Dashes(ColorOf("E29468"),2.5,10,8),new Rect(-98,-106,196,224),8,8);
            });
            private static readonly Drawing Stamp=FX.Art(dc=>{
                Dot(dc,0,0,38,Ivory,ColorOf("D64A3A"),6);
                Dot(dc,0,0,29,null,ColorOf("E97966"),2);
                Heart(dc,0,1,19,.12,1,false);
            });

            private void Seal(DrawingContext dc,double t)
            {
                double f=Out((t-.02)/.66),b=Bell((t-.55)/.3);
                double touch=Ease((t-.28)/.33)*Ease((1.19-t)/.45);
                double x=1150+23*f+28*touch,y=749-111*f-48*touch+6*b;
                Push(dc,x,y,.73+.27*f,-.11-.31*(1-f),f);
                dc.DrawDrawing(Paper);
                Prize(dc,t,0,-7,177,0,1,.48);
                Pop(dc);
                double p=Out((t-.62)/.25);
                FX.Put(dc,Stamp,x+83,y-80,p+.16*Bell((t-.61)/.35),.24,p);
                Rays(dc,1230,558,-2.29,(t-.71)/.79,Ink.Coral);
                for(int j=0;j<3;j++)
                {
                    double u=(t-.81-j*.83)/1.32;
                    Heart(dc,1196-43*Bell(u),525-177*u,16+8*Bell(u),u-.52,Fade(u),j%2==1);
                }
                Flicker(dc,1517,477,t,13,1.38,.29);
            }

            private void Magic(DrawingContext dc,double t)
            {
                double v=Clamp((t-.73)/.68),p=Out(v);
                Flicker(dc,700,393,t,26,1.23,.38);
                for(int j=0;j<7;j++)
                {
                    double a=(t-j*.07)/.86;
                    if(a<=0 || a>=1) continue;
                    FX.Put(dc,Charm,704-517*a,389+111*a-336*Bell(a),(19-j*1.2)/27,a*5,Span(a,.08,.89));
                }
                for(int j=0;j<8;j++)
                {
                    double u=(t-.82-j*.024)/1.25,angle=-Pi/2+.39*(j-4);
                    FX.Put(dc,Charm,187+135*Math.Cos(angle)*Out(u),523+221*Math.Sin(angle)*Out(u)+21*u,18.0/27,j+u*3,Fade(u));
                }
                dc.PushClip(new RectangleGeometry(new Rect(-103,-33,505,581)));
                Prize(dc,t,225-70*p+6*Math.Cos(t*3),556-173*p-56*Bell(v),226*(.23+.77*p),-.35*(1-p),p);
                dc.Pop();
                Rays(dc,82,300,-2.38,(t-1.35)/.7,Gold);
                Flicker(dc,236,639,t,20,1.25,.45);
            }

            private static readonly Drawing Photo=FX.Art(dc=>{
                dc.DrawRoundedRectangle(Ivory,FX.Stroke(ColorOf("995838"),4),new Rect(-126,-135,252,297),12,12);
                dc.DrawRoundedRectangle(Gradient(0,-121,0,112,"FFEFDF","FADDC9"),FX.Stroke(ColorOf("EEB681"),2),new Rect(-112,-120,224,222),6,6);
                Heart(dc,0,133,19,.05,1,false);
                Path(dc,"M-74 132H-36M36 132H74",null,ColorOf("D59476"));
                FX.Put(dc,Charm,111,-115,25.0/27,.22);
            });

            private void Seasons(DrawingContext dc,double t)
            {
                // Slide along the page first, then lift clear of the face.
                double p=Out((t-.1)/.96),rise=Ease((t-.32)/.73);
                double x=1126-340*p+5*Math.Sin(2*t),y=631-173*rise-23*Bell((t-.32)/.88);
                for(int i=0;i<4;i++)
                {
                    double u=(t+.63*i)%2.77/2.77,px=1363+32*Math.Sin(6*u+i),py=738-452*u;
                    switch(i)
                    {
                        case 0: FX.Put(dc,PinkFlower,px,py,1.25,u*3,Fade(u)); break;
                        case 1: FX.Put(dc,Leaf,px,py,22.0/19,4*u,Fade(u)); break;
                        case 2: FX.Put(dc,Maple,px,py,20.0/19,5*u,Fade(u)); break;
                        default: FX.Put(dc,Flake,px,py,1,u*5,Fade(u)); break;
                    }
                }
                for(int i=0;i<5;i++)
                {
                    double u=(t-.25-i*.21)%1.62/1.62;
                    if(u>0) ShineAt(dc,1127-273*u,638-46*u-23*Bell(u),17*Bell(u),Fade(u));
                }
                if(p>0)
                {
                    Push(dc,x,y,.89*p*(.53+.47*rise),-.115+.038*Math.Sin(2*t),p);
                    dc.DrawDrawing(Photo);
                    Prize(dc,t,0,-11,202,0,1,.66);
                    Flicker(dc,-103,-101,t,22,1.36,.6);
                    Pop(dc);
                }
                FX.Put(dc,Chain,1294,695,1,.13*Math.Sin(4*t));
                Flicker(dc,1058,673,t,20,1.57,.6);
                Flicker(dc,1214,675,t,18,1.57,.04);
            }
        }
    }
}
