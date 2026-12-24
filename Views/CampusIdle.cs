using System;
using System.Windows;
using System.Windows.Media;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal sealed partial class CampusAct
    {
        // ActionDeck shuffles in place. Give each window its own eight cards.
        internal static ICampusClip[] IdleChoices()
        {
            return new ICampusClip[] {
                For(Pose.Watch), For(Pose.Seedling),
                new Moment(Activity.Pencil,  3800,15,427,CampusArt.Stage(0.909,0.909,-248.429,66.448), 418,617),
                new Moment(Activity.Console, 4600,2.7,443.8,CampusArt.Stage(0.92734,0.91647,-741.88991,36.44208), 892,671),
                new Moment(Activity.Fan,     4200,-19.1,434.9,CampusArt.Stage(0.91939,0.92354,-1191.32187,47.99917),1354,633),
                new Moment(Activity.Cloud,   4800,-0.1,407.3,CampusArt.Stage(0.89693,0.9105,-237.75455,50.33262),   0,  0),
                new Moment(Activity.Yoyo,    4000,8.7,426.6,CampusArt.Stage(0.88303,0.89918,-697.713,58.17107), 960,599),
                new Moment(Activity.Globe,   5000,-7.2,532.2,CampusArt.Stage(0.86619,0.87793,-1169.64087,65.05686),1450,828)
            };
        }

        private enum Activity { Pencil, Console, Fan, Cloud, Yoyo, Globe }

        // Animated accents retain their original sheet coordinates.
        private sealed class Moment : ICampusClip
        {
            private readonly Activity _activity;
            private readonly Lazy<LayeredPose> _figure;
            private readonly MatrixTransform _sheet;
            private readonly Point _stars;
            private readonly Lazy<Drawing> _rotor;
            public int Duration { get; private set; }
            public LayeredPose Figure { get { return _figure.Value; } }

            internal Moment(Activity activity,int duration,double eyeX,double eyeY,
                MatrixTransform sheet,int starX,int starY)
            {
                _activity=activity;
                Duration=duration;
                _stars=new Point(starX,starY);
                _sheet=sheet;
                _figure=new Lazy<LayeredPose>(()=>Cel("JK-Idle-"+activity,eyeX,eyeY));
                if(activity==Activity.Fan)
                {
                    // Map the calibrated fan centre back into local spinning-disc coordinates.
                    _rotor=new Lazy<Drawing>(()=>FX.Art(dc=>{
                        dc.PushClip(new EllipseGeometry(new Point(),41,41));
                        var inv=_sheet.Matrix;
                        inv.Invert();
                        inv.Translate(-FanX,-FanY);
                        dc.PushTransform(new MatrixTransform(inv));
                        dc.DrawImage(Figure.Art,CampusArt.Placement(Figure.Art));
                        dc.Pop();
                        dc.Pop();
                    }));
                }
            }

            public Matrix Motion(double age)
            {
                double lift=_activity==Activity.Pencil ? 2*Bell((age-.48)/.46)
                    : _activity==Activity.Console ? 2.1*Bell((age-2.69)/.39)
                    : _activity==Activity.Yoyo ? 2.25*Bell((age-.1)/.44) : 0;
                return new Matrix(1,0,0,1,0,-lift);
            }

            public void Ground(DrawingContext dc,Matrix motion,Size size)
            {
                double width=_activity==Activity.Globe ? 1.4 : _activity==Activity.Console ? 1.18 : 1;
                dc.PushTransform(new ScaleTransform(width,1));
                FX.Put(dc,Shade,0,CampusArt.Foot,149+.96*motion.OffsetY,0,1+motion.OffsetY/66);
                dc.Pop();
            }

            public void Paint(DrawingContext dc,double age)
            {
                double t=Math.Min(age,Duration*.001);
                bool held=_activity==Activity.Pencil || _activity==Activity.Yoyo;
                double fade=held ? 1 : Ease(t/.16)*Ease((Duration*.001-t)/.26);
                if(fade<=0) return;
                dc.PushTransform(_sheet);
                dc.PushOpacity(fade);
                switch(_activity)
                {
                    case Activity.Pencil: SpinPencil(dc,t); break;
                    case Activity.Console: Game(dc,t); break;
                    case Activity.Fan: Cool(dc,t); break;
                    case Activity.Cloud: Sky(dc,t); break;
                    case Activity.Yoyo: Yoyo(dc,t); break;
                    case Activity.Globe: SnowGlobe(dc,t); break;
                }
                if(_stars.X!=0) Flicker(dc,_stars.X,_stars.Y,t,10.5,2.34,.07,LightSpark);
                dc.Pop();
                dc.Pop();
            }

            private static readonly Drawing LightSpark=FX.Art(dc=>{
                FX.Put(dc,FX.Glow,0,0,38,0,.5);
                Path(dc,"M0 -25 Q3 -4 19 0 Q3 4 0 25 Q-3 4 -19 0 Q-3 -4 0 -25Z",Lemon,Ivory,3);
                Dot(dc,0,0,4,Ivory);
            });

            private static readonly Drawing Pencil=FX.Art(dc=>{
                var edge=ColorOf("884226");
                var wood=Gradient(0,-11,0,11,"FFF6A4","FFBF35","F38420");
                Outline(dc,"M-70 -5 Q-70 -12 -64 -12 L47 -12 L72 0 L47 12 H-64 Q-70 12 -70 5 Z",wood,edge);
                Path(dc,"M-69 -5Q-69 -11 -64 -11H-46V11H-64Q-69 11 -69 5Z",ColorOf("FF787D"),edge,2);
                Path(dc,"M-50 -12H-37V12H-50Z",ColorOf("A2E4DD"),edge,2.6);
                Path(dc,"M-44 -8V8 M-62 -6H-55 M-32 -6H40",null,ColorOf("FFF6C4"),3.2);
                LineTo(dc,-33,6,42,6,ColorOf("F07917"),2.4);
                Path(dc,"M48 -11L70 0L48 11Q43 8 47 4Q39 0 47 -4Q44 -9 48 -11Z",ColorOf("FFE2B2"),edge,1.8);
                Path(dc,"M60 -5L72 0L60 5Z",ColorOf("53322D"),edge,1.3);
            });
            private static readonly Pen TrailRim=FX.Stroke(Ivory,8.8),Trail=FX.Stroke(ColorOf("F7A042"),4.8),
                FineRim=FX.Stroke(Ivory,7),FineTrail=FX.Stroke(ColorOf("FFDA72"),3);

            private static void SpinPencil(DrawingContext dc,double t)
            {
                double u=Clamp((t-.55)/1.27),v=Clamp((t-2.17)/.93);
                double h=4*u*(1-u),m=4*v*(1-v),x=459+116*h+103*m,y=526-67*h-51*m-3*Bell(t/.42);
                double angle=-.145+Tau*(u+.037*Math.Sin(Tau*u)-v-.028*Math.Sin(Tau*v));
                if(t>1.82 && v==0) angle+=.22*Math.Sin((t-1.82)*16)*Math.Exp(-(t-1.82)*8);
                if(t>3.1) angle-=.2*Math.Sin((t-3.1)*16)*Math.Exp(-(t-3.1)*7);
                double fast=Math.Max(Bell(u),Bell(v));
                if(fast>.08) for(int j=0;j<2;j++)
                {
                    Push(dc,x,y,1,angle+j*Pi,.88*fast);
                    Arc(dc,83,v>0?.18:-1.2,1.02*fast,TrailRim,Trail);
                    Arc(dc,94,v>0?.28:-.88,.58*fast,FineRim,FineTrail);
                    Pop(dc);
                }
                FX.Put(dc,Pencil,x,y,.94,angle);
                double q=(t-(t<3.07?1.79:3.07))/.56;
                if(q>0 && q<1)
                {
                    ShineAt(dc,503+18*Out(q),495-15*Out(q),19*Bell(q),1,q*.73);
                    ShineAt(dc,485+15*Out(q),474-22*Out(q),10*Bell(q),1,-.4*q);
                }
                Flicker(dc,42,352,t,13,2.2,.3);
                Flicker(dc,64,386,t,9,2.2,.06);
            }

            // Render each pixel-art prop once. Only the sprites move on each tick.
            private static Drawing Pixels(params string[] rows)
            {
                var palette=new[]{ColorOf("803F30"),ColorOf("FF969D"),ColorOf("FFFCF0"),
                    ColorOf("FF990B"),ColorOf("FFE64C"),ColorOf("FF4859")};
                return FX.Art(dc=>{
                    for(int pass=0;pass<2;pass++)
                    for(int y=0;y<rows.Length;y++)
                    for(int x=0;x<rows[y].Length;x++)
                    {
                        int ink="opwdyr".IndexOf(rows[y][x]);
                        if(ink<0) continue;
                        double pad=pass==0 ? 3.3 : .42;
                        dc.DrawRectangle(pass==0?Ivory:palette[ink],null,new Rect(
                            6*(x-rows[0].Length*.5)-pad,6*(y-rows.Length*.5)-pad,6+2*pad,6+2*pad));
                    }
                });
            }
            private static readonly Drawing Coin=Pixels("..oooo..",".oyyyyo.","oywdyydo","oywdyydo",
                "oywdyydo","oywdyydo","oyydyydo",".oddddo.","..oooo..");
            private static readonly Drawing Heart=Pixels(".oo..oo.","orrpppro","owrrpppo",
                "orrrrppo",".orrrpo.","..orro..","...oo...");
            private static readonly Drawing Bunny=Pixels("..oo..oo...","..owo.owo..","..opo.opo..","..opo.opo..",
                ".oowwwwwwo.","owwwwwwwwwo","owwwowwwowo","owppwwwowwo",".owwwwwwwo.","..oowwwoo..",".owoo.oowo.",".ooo...ooo.");
            private static readonly Drawing Platform=FX.Art(dc=>{
                const string tile="M-59 0H56V10H-59Z";
                Path(dc,tile,ColorOf("F3AE6B"),Ivory,9);
                Path(dc,tile,ColorOf("F2AC5E"),ColorOf("A86342"),3);
                Path(dc,"M-37 2V8 M-10 2V8 M19 2V8 M43 2V8",null,ColorOf("B56A39"),3);
            });
            private static readonly Brush GameRay=ColorOf("70C9C5");
            private static readonly double[] Beats={.68,1.54,1.96,2.8};
            private static void Game(DrawingContext dc,double t)
            {
                double entry=Ease((t-.15)/.37)*Ease((4.26-t)/.48);
                double u=Clamp((t-.67)/.84),v=Clamp((t-1.95)/.86),jump=4*u*(1-u)+4*v*(1-v);
                double x=518+22*u+17*v+3*Math.Sin(t*8),y=592-111*jump+4*Math.Cos(t*9);
                FX.Put(dc,Platform,536,635,entry,0,entry);
                for(int k=0;k<2;k++)
                {
                    double p=t-(k==1?2.31:1.03),a=k==1?549:529;
                    double coin=(k==1?Ease((t-1.61)/.23):1)*(1-Ease(p/.25));
                    FX.Put(dc,Coin,a,425+7*Math.Sin(6*t)-25*(1-coin),.95*entry*coin,0,entry);
                    if(p>=0 && p<.53)
                    {
                        Rays(dc,a,419,-Pi*.48,p/.53,Gold);
                        ShineAt(dc,a+30,427-42*Out(p/.6),16*Bell(p/.53),1);
                    }
                }
                FX.Put(dc,Bunny,x,y,entry,0,entry);
                for(int i=0;i<3;i++)
                {
                    double p=(t-2.75-i*.15)/1.24;
                    if(p>0 && p<1) FX.Put(dc,Heart,1044+i*32+10*Math.Sin(5*p),569-155*Out(p*.76)-i*35,
                        Span(p,.18,.7)*(1.12-.17*i));
                }
                foreach(double beat in Beats) Rays(dc,908,610,-.08,(t-beat)/.44,GameRay);
                Flicker(dc,683,618,t,13,1.65,.15);
            }

            private const double FanX=1188.5, FanY=502.5;
            private static readonly Drawing Breeze=FX.Art(dc=>{
                const string curl="M48 0C2 8 -47 -18 -49 -42 C-50 -63 -25 -61 -28 -46 C-31 -36 -43 -40 -46 -46";
                Path(dc,curl,null,Ivory,12);
                Path(dc,curl,null,ColorOf("57C7C9"),5.1);
                Path(dc,"M45 14Q16 15 2 9",null,Ivory,4);
            });
            private static Drawing Leaf(string color)
            {
                return FX.Art(dc=>{
                    Outline(dc,"M0 24Q-30 3 3 -24Q25 -4 0 24Z",ColorOf(color),ColorOf("578B66"),2.4);
                    Path(dc,"M0 21L-4 9L0 -12",null,Ivory,2.7);
                });
            }
            private static readonly Drawing Green=Leaf("A4DC7E"),Mint=Leaf("80DFD1");

            private static double Ramp(double v,double d) { return v<=0 ? 0 : v<d ? v*v/(2*d) : v-d/2; }
            private void Cool(DrawingContext dc,double t)
            {
                double angle=6.7*(Ramp(t,.75)-Ramp(t-3.15,.94));
                FX.Put(dc,_rotor.Value,FanX,FanY,1,angle);
                for(int i=0;i<8;i++)
                {
                    double p=(t-.36-i*.4)/1.02;
                    if(p<=0 || p>=1) continue;
                    int k=i%3;
                    FX.Put(dc,Breeze,1146-122*Out(p*.89),489+k*46-34*Math.Sin(p*2.1+k*.5),
                        .78+.2*k,.16+.09*k,Fade(p));
                }
                for(int i=0;i<4;i++)
                {
                    double p=(t-.57-i*.81)/1.14;
                    if(p<=0 || p>=1) continue;
                    FX.Put(dc,i%2==0?Green:Mint,1133-143*p,512-115*p-39*Bell(p)+i%2*147,Fade(p)*.84,1.3+p*5);
                }
                Flicker(dc,1520,493,t,15,2.1,.46);
                Flicker(dc,1540,455,t,10,2.1,.16);
                Flicker(dc,1182,490,t,9,1.7,0,LightSpark);
            }

            private static readonly Drawing Cotton=FX.Art(dc=>Outline(dc,
                "M-60 22C-90 16 -85 -23 -55 -23C-52 -51 -21 -60 -5 -45C19 -67 54 -54 55 -23C91 -24 91 20 65 23Q8 31 -60 22Z",
                Gradient(0,-32,0,33,"FFFEFA","FFFEF4","AEDEEA"),ColorOf("699EAE"),3.4));
            private static readonly Drawing Cloud=FX.Art(dc=>{
                const string edge="M-72 28C-109 12 -98 -33 -66 -30C-65 -58 -38 -63 -23 -52C-8 -83 38 -69 41 -50"+
                    "Q72 -59 78 -26C116 -19 99 32 75 30C57 54 23 45 15 40Q-15 61 -37 39Q-62 49 -72 28Z";
                Outline(dc,edge,Gradient(0,-39,4,56,"FFFFFF","FFFDF3","B7E6F3"),ColorOf("79A8B4"),3.7);
                Path(dc,"M-75 -9Q-80 7 -67 10 M-54 -26 Q-46 -43 -32 -39",null,Ivory,7);
            });
            private static readonly Drawing Ear=FX.Art(dc=>Dot(dc,0,0,13,ColorOf("F3C086"),ColorOf("AA6740"),3.5,8));
            private static readonly Drawing Lamb=FX.Art(dc=>{
                var ink=ColorOf("AC7146");
                Dot(dc,0,4,37,ColorOf("FFE2B4"),ink,3.7,30);
                Path(dc,"M-36 -11Q-49 -25 -28 -30Q-22 -46 0 -36Q18 -50 28 -30Q46 -30 36 -11"+
                    "Q27 -3 15 -11Q-3 2 -13 -11Q-26 -3 -36 -11Z",Ivory,ink,3.4);
                for(int s=-1;s<=1;s+=2)
                {
                    Dot(dc,s*24,14,6,ColorOf("FF9790"),null,0,4);
                    Dot(dc,s*15,4,4.3,ColorOf("67372F"),null,0,4.8);
                }
                Path(dc,"M-6 13Q0 19 6 13",null,ColorOf("7C4936"),3);
            });
            private static void Sky(DrawingContext dc,double t)
            {
                double u=t/4.8,fade=Span(u,.18,.87),x=-18+111*Ease(u),y=208-68*Bell(u)+7*Math.Sin(5*t);
                double peek=Ease((t-.62)/.56)*Ease((4.23-t)/.67);
                FX.Put(dc,Cotton,x-68,y+119+11*Math.Sin(3*t),.33,0,fade*.86);
                FX.Put(dc,Cotton,x-27,y+74,.19,0,fade*.93);
                Push(dc,x,y,.96*(.84+.16*fade),.07*Math.Sin(4*t),fade);
                dc.DrawDrawing(Cloud);
                if(peek>0)
                {
                    Push(dc,15,-4,peek,.07*Math.Sin(3*t),peek);
                    for(int s=-1;s<=1;s+=2) FX.Put(dc,Ear,s*43,-7,1,s*(.33-.14*Math.Sin(9*t)));
                    dc.DrawDrawing(Lamb);
                    Pop(dc);
                }
                Pop(dc);
                for(int i=0;i<3;i++)
                {
                    double q=(t-1.36-i*.28)/1.06;
                    if(q>0 && q<1) ShineAt(dc,x-69+63*i,y-72-50*q,17*Bell(q),1,q);
                }
                Flicker(dc,509,430,t,13,2.3,.39);
                Flicker(dc,488,457,t,8,2.3,.05);
            }

            private static readonly Drawing Toy=FX.Art(dc=>{
                Dot(dc,4,3,52,ColorOf("D44241"),Ivory,8);
                Dot(dc,4,3,51,Gradient(0,-50,12,48,"FFB582","ED4233","AD1635"),ColorOf("7F3226"),3.4);
                Dot(dc,-4,0,47,Gradient(-25,-48,3,44,"FF9A73","FF5949","C41F36"),ColorOf("912E2B"),3.8);
                Dot(dc,-4,0,38,ColorOf("F74635"),ColorOf("FFBC6A"),3);
            });
            private static readonly Drawing Reflection=FX.Art(dc=>{
                Path(dc,"M-40 -13Q-37 -25 -22 -32",null,ColorOf("FFF5BF"),6);
                Dot(dc,-12,-36,3.4,Ivory);
            });
            private static readonly Pen StringRim=FX.Stroke(Ivory,8),StringInk=FX.Stroke(ColorOf("AD6443"),3.5);
            private static readonly Brush ToyRay=ColorOf("FF9B49");
            private static readonly double[] Hits={.85,1.82,2.45,3.34};

            private static void Yoyo(DrawingContext dc,double t)
            {
                // Two throws. String payout drives both the drop and the spin.
                const double ix=1004,iy=557;
                bool first=t<1.92;
                double p=Clamp(first?(t-.22)/1.65:(t-1.92)/1.46);
                double ratio=Bell(p)*Bell(p),d=(first?222:175)*ratio;
                double theta=.137+.068*Math.Sin(t*3.22)+.034*Math.Sin(t*6.38);
                double length=61+d+2.6*Math.Sin(6*t);
                double x=ix+length*Math.Sin(theta)+20*ratio+6.6*Math.Sin(Tau*p),y=iy+length*Math.Cos(theta);
                double sweep=Math.Sin(2*theta)*(1-ratio)*6;
                var cord=new StreamGeometry();
                using(var g=cord.Open())
                {
                    g.BeginFigure(new Point(ix,iy),false,false);
                    g.LineTo(new Point(ix+(x-ix)*.47+sweep,iy+(y-iy)*.56),true,false);
                    g.LineTo(new Point(x,y),true,false);
                }
                cord.Freeze();
                dc.DrawGeometry(null,StringRim,cord);
                dc.DrawGeometry(null,StringInk,cord);
                FX.Put(dc,Toy,x,y);
                FX.Put(dc,Charm,x-4,y,24.0/27,-d/17+.23);
                FX.Put(dc,Reflection,x,y);
                for(int i=0;i<Hits.Length;i++)
                {
                    double q=(t-Hits[i])/.49;
                    if(q<=0 || q>=1) continue;
                    int side=i%2==0 ? 1 : -1;
                    Rays(dc,x+53,y+21*side,side*.45,q,ToyRay);
                    ShineAt(dc,x+71+25*Out(q),y-44*side,13*Bell(q),1,q);
                }
                Flicker(dc,566,389,t,14,1.9,.4);
                Flicker(dc,548,424,t,9,1.9,.07);
            }

            private static readonly Drawing Crystal=FX.Art(dc=>{
                var frost=ColorOf("79BDDF");
                for(int pass=0;pass<2;pass++)
                {
                    for(int i=0;i<6;i++)
                    {
                        dc.PushTransform(new RotateTransform(i*60));
                        Path(dc,"M0 0V-25M-8 -18L0 -11L8 -18",null,pass==0?Ivory:frost,pass==0?9:4.2);
                        dc.Pop();
                    }
                }
                Dot(dc,0,0,5,Ivory);
            });
            private static readonly Drawing Lamp=FX.Art(dc=>{
                Dot(dc,0,0,14,new RadialGradientBrush(Color.FromArgb(219,255,176,44),Color.FromArgb(0,255,176,44)));
                Dot(dc,0,0,2.4,ColorOf("FFF7A8"),null,0,3.9);
            });
            private static readonly Point[] Windows={new Point(-12,4),new Point(-25,20),new Point(4,19),new Point(15,19)};
            private static readonly Drawing Haze=FX.Art(dc=>Dot(dc,0,0,50,
                new RadialGradientBrush(Color.FromArgb(85,255,203,81),Color.FromArgb(0,255,203,81))));
            private static readonly Pen FlakeEdge=FX.Stroke(ColorOf("B7DDFF"),.48);
            private static readonly Geometry Dome=Glass();

            private static Geometry Glass()
            {
                var glass=Geometry.Combine(new EllipseGeometry(new Point(),70,70),
                    new RectangleGeometry(new Rect(-71,-72,142,109)),GeometryCombineMode.Intersect,null);
                glass.Freeze();
                return glass;
            }
            private static void SnowGlobe(DrawingContext dc,double t)
            {
                const double x=1346,y=742;
                dc.PushTransform(new TranslateTransform(x,y));
                dc.PushClip(Dome);
                double glow=Span(t/5,.28,.78);
                FX.Put(dc,Haze,0,14);
                foreach(var pos in Windows)
                    FX.Put(dc,Lamp,pos.X,pos.Y,1,0,glow*(.86+.14*Math.Sin(t*7+pos.X)));
                for(int i=0;i<44;i++)
                {
                    double p=(i*.61803+t*(.207+.034*(i%5)))%1;
                    double px=-64+128*(i*.413%1)+5*Math.Sin(6*p+i*5)+6*Math.Sin(t*2+i);
                    double r=(.76+.21*(i%4))*(i%4==0?2.7:1.85);
                    dc.PushOpacity(.97*Span(p,.09,.87));
                    dc.DrawEllipse(Ivory,FlakeEdge,new Point(px,-74+119*p),r,r);
                    dc.Pop();
                }
                dc.Pop();
                dc.Pop();
                for(int i=0;i<5;i++)
                {
                    double u=(t-.15-i*.6)/2.31;
                    if(u<=0 || u>=1) continue;
                    double xx=x+(i%2==0?1:-1)*(180+111*Out(u)+11*Math.Sin(u*6+i));
                    double yy=y+95-267*u+15*Math.Sin(8*u+i);
                    FX.Put(dc,Crystal,xx,yy,(i%3==0?1:.68)*Span(u,.18,.77),.28*Math.Sin(4*u)+.6*u);
                }
                Flicker(dc,1307,695,t,13,2,.4,LightSpark);
                Flicker(dc,1403,712,t,9,2.5,.13,LightSpark);
                Flicker(dc,1161,635,t,12,2.7,.24);
                Flicker(dc,1531,596,t,16,2.5,.6);
            }
        }
    }
}
