using System;
using System.Windows;
using System.Windows.Media;
using Accent = XinTiao.RewardAct.GiftMotion.Accent;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal sealed partial class CampusAct
    {
        internal sealed partial class Harvest
        {
            private static class Ink
            {
                internal static readonly Brush Brown=ColorOf("773D32"), Coral=ColorOf("FF8774"), Pink=ColorOf("FFADB1"),
                    Mint=ColorOf("8BD7B1"), Green=ColorOf("438D71"), Sky=ColorOf("8ED7FF"), Blue=ColorOf("4989BD"),
                    Purple=ColorOf("9C7AC0"), Aqua=ColorOf("57BFD3"), Bubble=ColorOf("69ACF1FA");
            }

            private static void Heart(DrawingContext dc,double x,double y,double radius,double angle,double opacity,bool pink)
            {
                FX.Put(dc,pink?Greetings.Pink:Greetings.Heart,x,y,radius/32,angle,opacity);
            }

            // Cache the small drawings, including line work, independently from
            // the moving particles. No bitmap processing in the animation tick.
            private static readonly Drawing Chain=FX.Art(dc=>{
                var rim=ColorOf("856E6A");
                Path(dc,"M-9 -11Q3 -5 8 7Q15 1 17 -7",null,rim,5);
                Path(dc,"M-9 -11Q3 -5 8 7Q15 1 17 -7",null,ColorOf("F6F7FF"),2.8);
                for(int d=-1;d<=1;d+=2)
                {
                    double x=7+d*10,y=d==1?25:33;
                    LineTo(dc,7,6,x,y,rim,3);
                    LineTo(dc,7,6,x,y,Ivory,1.3);
                    dc.PushTransform(new TranslateTransform(x,y));
                    dc.DrawGeometry(ColorOf("EFF5FF"),FX.Stroke(rim,1.5),Star(11));
                    dc.Pop();
                }
            });

            private static Drawing Daisy(Brush fill)
            {
                return FX.Art(dc=>{
                    var edge=ColorOf("D57B58");
                    for(int j=0;j<6;j++)
                    {
                        dc.PushTransform(new RotateTransform(60*j));
                        Dot(dc,0,-12,7.5,fill,edge,1.8,10);
                        dc.Pop();
                    }
                    Dot(dc,0,0,7,Gold,Warm,2);
                });
            }
            private static readonly Drawing Flower=Daisy(Ivory),PinkFlower=Daisy(Ink.Pink);
            private static readonly Drawing Flake=FX.Art(dc=>{
                for(int d=0;d<=1;d++)
                    for(int j=0;j<6;j++)
                    {
                        dc.PushTransform(new RotateTransform(60*j));
                        Path(dc,"M0 0V-22M-6 -17L0 -12L6 -17",null,d==1?Ink.Sky:Ivory,d==1?3:7);
                        dc.Pop();
                    }
            });
            private static readonly Drawing Leaf=FX.Art(dc=>{
                Outline(dc,"M-18 14Q-23 -15 20 -15Q18 15 -18 14Z",Ink.Mint,Ink.Green,2);
                Path(dc,"M-17 13Q-9 3 8 -6",null,Ink.Green,2.8);
            });
            private static readonly Drawing Maple=FX.Art(dc=>{
                Outline(dc,"M0 20L-4 11L-18 10L-14 5L-24 -6L-12 -6L-12 -16L-6 -11L0 -26L6 -11L12 -16L12 -6L24 -6L14 5L18 10L4 11Z",Ink.Coral,Warm,2);
                LineTo(dc,0,21,0,-8,Warm,2.8);
            });
            private static Drawing Drop(Brush color,Brush edge)
            {
                return FX.Art(dc=>{
                    Outline(dc,"M0 -19Q-16 3 -8 10Q0 18 8 10Q16 3 0 -19Z",color,edge,1.8);
                    Dot(dc,-4,5,2.6,Ivory);
                });
            }
            private static readonly Drawing Water=Drop(Ink.Sky,Ink.Blue),Honey=Drop(Gold,Warm);
            private static readonly Drawing Vapor=FX.Art(dc=>{
                const string d="M0 15C34 -10 -23 -29 3 -54";
                Path(dc,d,null,ColorOf("99D28B59"),11);
                Path(dc,d,null,Ivory,6);
            });
            private static readonly Drawing Paw=FX.Art(dc=>{
                for(int p=-1;p<=1;p++) Dot(dc,11*p,p==0?-18:-13,6,ColorOf("FA9B98"),Ivory,3,7);
                Dot(dc,0,3,13,ColorOf("F78486"),Ivory,3,10);
            });
            private static readonly Drawing Petal=FX.Art(dc=>Outline(dc,"M0 14Q-24 -6 -11 -16Q-5 -22 0 -13Q7 -23 12 -15Q20 -6 0 14Z",Ink.Pink,ColorOf("EC797B"),2));
            private static readonly Drawing Mail=FX.Art(dc=>{
                dc.DrawRoundedRectangle(Ivory,FX.Stroke(Warm,2.3),new Rect(-26,-17,52,34),4,4);
                Path(dc,"M-24 -14L0 3L24 -14",null,Warm,2);
                Heart(dc,0,4,9,0,1,false);
            });
            private static Drawing Note(Brush fill)
            {
                return FX.Art(dc=>Outline(dc,"M5 -21L24 -14L21 -4L10 -10V12Q9 25 -6 24Q-22 23 -16 12Q-13 4 3 6Z",fill,Ink.Brown,2.6));
            }
            private static readonly Drawing CoralNote=Note(Ink.Pink),BlueNote=Note(Ink.Aqua);
            private static readonly Drawing Sleep=FX.Art(dc=>{
                Path(dc,"M-8 -9H10L-9 10H11",null,Ivory,10);
                Path(dc,"M-8 -9H10L-9 10H11",null,Ink.Purple,5);
            });
            private static readonly Pen[] Rainbow={FX.Stroke(Ink.Coral,7),FX.Stroke(Gold,7),FX.Stroke(Ink.Mint,7),FX.Stroke(Ink.Sky,7),FX.Stroke(Ink.Purple,7)};
            private static readonly Pen[] Sunset={FX.Stroke(ColorOf("EF8887"),7),FX.Stroke(ColorOf("FFAA78"),7),FX.Stroke(ColorOf("FFD782"),7)};
            private static readonly Pen BowEdge=FX.Stroke(Ivory,11),WindEdge=FX.Stroke(Ivory,8),
                Breeze=FX.Stroke(Ink.Mint,4),GoldTrail=FX.Stroke(Gold,4);

            private static void Firework(DrawingContext dc,double w)
            {
                for(int j=0;j<2;j++)
                {
                    double v=(w+j*.5)%1;
                    Push(dc,j==1?46:-49,-107-j*40,1,0,Span(v,.12,.51));
                    for(int i=0;i<9;i++)
                    {
                        dc.PushTransform(new RotateTransform(40*(i+1)));
                        LineTo(dc,0,70*Ease(v),0,78*Out(v),i%2==1?Gold:Ink.Coral,5);
                        Dot(dc,0,78*Out(v),4,Ivory,Ink.Coral,1);
                        dc.Pop();
                    }
                    Pop(dc);
                }
            }

            // GiftMotion stores positions as percentages within a square icon.
            // The preview's sticker is 200 units across, centred on (0,0).
            private void Accents(DrawingContext dc,double t)
            {
                double x=(_style.Anchor.X-50)*2,y=(_style.Anchor.Y-50)*2;
                double w=t%1.88/1.88,u=t%1.21/1.21;
                Accent kind=_style.Effect;
                switch(kind)
                {
                    case Accent.Steam:
                        for(int i=0;i<3;i++)
                        {
                            double z=(u+i/3.0)%1;
                            FX.Put(dc,Vapor,x-34+34*i,y-40-42*z,.66+.33*z,.14*Math.Sin(7*z+i),Bell(z));
                        }
                        return;
                    case Accent.Orbit:
                        dc.PushTransform(new RotateTransform(-.33*180/Pi));
                        Dot(dc,0,0,122,null,Gold,3.3,46);
                        FX.Put(dc,Charm,122*Math.Cos(4*t),46*Math.Sin(4*t),21.0/27,.4*t);
                        Dot(dc,-122*Math.Cos(4*t),-46*Math.Sin(4*t),10,Ink.Pink,Ivory);
                        dc.Pop();
                        return;
                    case Accent.Wind: case Accent.Trail:
                        for(int i=0;i<3;i++)
                        {
                            double v=(w+i/3.0)%1;
                            if(v<=0) continue;
                            dc.PushOpacity(Bell(v));
                            Arc(dc,112+8*i,1.8+v*4,.76*Bell(v),WindEdge,i%2==1?Breeze:GoldTrail);
                            dc.Pop();
                        }
                        if(kind==Accent.Trail) FX.Put(dc,Charm,123*Math.Cos(1.8+4*w),123*Math.Sin(1.8+4*w),21.0/27,.4,Fade(w));
                        return;
                    case Accent.Sunset: case Accent.Rainbow:
                        if(w<=0) return;
                        Pen[] colors=kind==Accent.Sunset?Sunset:Rainbow;
                        dc.PushOpacity(.92*Span(w,.06,.8));
                        for(int j=0;j<colors.Length;j++) Arc(dc,134-j*8,Pi+.24,2.65*Out(w*3),BowEdge,colors[j]);
                        dc.Pop();
                        return;
                    case Accent.Flash:
                        FX.Put(dc,FX.Glow,x,y,136*Bell(u),0,.91);
                        ShineAt(dc,x,y,38*Math.Pow(Bell(u),6),1);
                        return;
                    case Accent.Lamp: case Accent.Firefly:
                        FX.Put(dc,FX.Glow,x,y,76*Bell(u),0,.6);
                        break;
                    case Accent.Firework:
                        Firework(dc,w);
                        return;
                    case Accent.Compass: case Accent.Sand:
                        bool sand=kind==Accent.Sand;
                        double phase=t%1.52/1.52;
                        dc.PushOpacity(Span(phase,.1,.49)*.73);
                        Dot(dc,0,0,118*(.36+.64*Out(phase)),null,sand?Gold:Ink.Sky,3.6);
                        dc.Pop();
                        for(int j=0;j<4;j++)
                        {
                            double a=j*Pi/2+.63+.52*phase;
                            if(sand) ShineAt(dc,118*Math.Sin(a),118*Math.Cos(a),19*Bell(phase),Fade(phase),phase);
                            else FX.Put(dc,FX.Blue,118*Math.Sin(a),118*Math.Cos(a),1.12*Bell(phase),phase,Fade(phase));
                        }
                        if(sand)
                            for(int i=0;i<8;i++) Dot(dc,x+7*Math.Sin(i*3),y+50*((u+i/8.0)%1)-20,3,Gold);
                        else ShineAt(dc,110*Math.Cos(3*t),110*Math.Sin(3*t),20,1);
                        return;
                }
                for(int i=0;i<4;i++)
                {
                    double n=((t-i*.36)%1.44)/1.44;
                    if(n<=0) continue;
                    int d=i%2==1?1:-1;
                    dc.PushOpacity(Fade(n));
                    Particle(dc,kind,t,i,d,n,x,y);
                    dc.Pop();
                }
            }

            private static void Particle(DrawingContext dc,Accent kind,double t,int i,int d,double n,double ax,double ay)
            {
                double q=Bell(n),x=ax+d*(25+47*q)+13*Math.Sin(9*n+i),y=ay-163*n+12*Math.Cos(i*2);
                double sx=d*(64+39*q),sy=52-212*n;
                switch(kind)
                {
                    case Accent.Hearts: Heart(dc,x,y,14+8*q,.2*Math.Sin(9*n),1,d==1); break;
                    case Accent.Paw: FX.Put(dc,Paw,sx,sy,1,d*.42); break;
                    case Accent.Cloud: case Accent.Popcorn:
                        bool cloud=kind==Accent.Cloud;
                        for(int k=-1;k<=1;k++)
                            Dot(dc,x+14*k,y+(k==0?-8:0),k==0?16:12,cloud?Ivory:Lemon,cloud?Ink.Sky:Gold,2);
                        break;
                    case Accent.Leaf: case Accent.Maple:
                        FX.Put(dc,kind==Accent.Leaf?Leaf:Maple,sx,sy,1,d*n*3);
                        break;
                    case Accent.Daisy: FX.Put(dc,Flower,sx,sy,(16+6*q)/20,n*1.9); break;
                    case Accent.Petal: FX.Put(dc,Petal,sx,-sy-66,1,6*n); break;
                    case Accent.Bubbles:
                        Dot(dc,x,y,14+8*q,Ink.Bubble,Ivory,6);
                        Dot(dc,x,y,14+8*q,null,Ink.Aqua,2);
                        Dot(dc,x-8,y-8,4.5,Ivory);
                        break;
                    case Accent.Honey: FX.Put(dc,Honey,sx,-sy-63,14.0/15,.18); break;
                    case Accent.Snow: case Accent.Globe: FX.Put(dc,Flake,sx,-sy-60,(14+4*q)/20,2*n); break;
                    case Accent.Music: FX.Put(dc,d==1?CoralNote:BlueNote,x,y,1,.2*Math.Sin(n*8)); break;
                    case Accent.Sleep: FX.Put(dc,Sleep,x,y); break;
                    case Accent.Rain: case Accent.Drizzle:
                        FX.Put(dc,Water,sx-23*n,-sy-73,kind==Accent.Rain?1:11.0/15,.2);
                        break;
                    case Accent.Drops: case Accent.Splash: case Accent.Fountain:
                        FX.Put(dc,Water,ax+d*(8+89*n),ay-(kind==Accent.Fountain?115:78)*q,1,d*.6);
                        break;
                    case Accent.Letter: case Accent.Album: FX.Put(dc,Mail,sx,sy,.84,.26*d); break;
                    case Accent.Lamp: case Accent.Firefly:
                        FX.Put(dc,FX.Glow,sx,sy,33,0,.81);
                        Dot(dc,sx,sy,7,Lemon,Gold,2);
                        break;
                    case Accent.Stars: FX.Put(dc,Charm,sx,sy,17.0/27,t+i); break;
                }
            }
        }
    }
}
