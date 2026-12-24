using System;
using System.Windows;
using System.Windows.Media;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal sealed partial class CampusAct
    {
        internal sealed partial class BondScene
        {
            internal static readonly BondScene Pinwheel=new BondScene("Pinwheel",3.5,423.5,CampusArt.Stage(0.88951,0.89232,-300.70063,61.26907),445,625,Wind);
            internal static readonly BondScene IcePop=new BondScene("IcePop",-1.8,426.2,CampusArt.Stage(0.88951,0.90208,-725.85373,56.35711),967,659,Summer);
            internal static readonly BondScene Cups=new BondScene("Cups",22.1,423.5,CampusArt.Stage(0.8845,0.89143,-1186.11639,59.82962),1503,542,Telephone);
            internal static readonly BondScene Umbrella=new BondScene("Umbrella",11,423,CampusArt.Stage(0.82,0.82,-334.4,-20.92),610,728,Shower);
            // Reserve about 40 desktop units for the track above the hover controls.
            // Move the frame once, so hovering never resizes or moves the passenger.
            internal static readonly BondScene Train=new BondScene("Train",-13.6,426.5,CampusArt.Stage(0.80409,0.77397,-833.00994,35.15936),1210,752,Tickets,122);

            private readonly Lazy<LayeredPose> _figure;
            private readonly Lazy<ImageSource> _portrait;
            private readonly Action<DrawingContext,double,bool> _paint;
            private readonly MatrixTransform _sheet;
            private readonly Point _wrist;
            internal readonly string Key;
            internal LayeredPose Figure { get { return _figure.Value; } }
            internal ImageSource Portrait { get { return _portrait.Value; } }

            private BondScene(string name,double eyeX,double eyeY,MatrixTransform sheet,
                int wristX,int wristY,Action<DrawingContext,double,bool> paint,double spaceBelow=0)
            {
                Key=Outfit+"-Bond-"+name;
                _paint=paint;
                _wrist=new Point(wristX,wristY);
                _sheet=sheet;
                _figure=new Lazy<LayeredPose>(()=>Cel(Key,eyeX,eyeY,spaceBelow));
                // The blades, second cup and train are animated props. Include them
                // in the book and its locked silhouette instead of showing the blank cel.
                _portrait=new Lazy<ImageSource>(delegate {
                    var image=new DrawingImage(FX.Art(dc=>{
                        Figure.Paint(dc,0,2.44,0,0);
                        Paint(dc,2.44,false);
                    }));
                    image.Freeze();
                    return image;
                });
            }

            internal Matrix Motion(double t)
            {
                double lift=this==Train ? 0 : 2.1*Bell(t/.57)+1.06*Bell(t/5);
                return new Matrix(1,0,0,1,0,-lift);
            }

            internal void Ground(DrawingContext dc,double lift)
            {
                dc.PushTransform(new ScaleTransform(this==Train ? 1.58 : 1,1));
                FX.Put(dc,Shade,0,CampusArt.Foot,149-.96*lift,0,1-lift/66);
                dc.Pop();
            }

            internal void Paint(DrawingContext dc,double t,bool reply)
            {
                dc.PushTransform(_sheet);
                _paint(dc,t,reply);
                double s=1/_sheet.Matrix.M11;
                Flicker(dc,_wrist.X,_wrist.Y,t,11*s,1.78,.25);
                Flicker(dc,_wrist.X-15*s,_wrist.Y+5*s,t,8*s,1.78,-.105);
                dc.Pop();
                if(this==Train) Railway(dc,t,reply);
            }

            private static class Ink
            {
                internal static readonly Brush Brown=ColorOf("793E32"),Coral=ColorOf("FF8877"),Rose=ColorOf("FF9EA6"),
                    Mint=ColorOf("84D8C3"),Teal=ColorOf("398F9E"),Blue=ColorOf("70BDE9");
            }

            private static void Box(DrawingContext dc,double x,double y,double w,double h,double r,Brush fill,Brush edge=null,double width=2.8)
            {
                dc.DrawRoundedRectangle(fill,FX.Stroke(edge??Ink.Brown,width),new Rect(x,y,w,h),r,r);
            }

            private static void HeartAt(DrawingContext dc,double x,double y,double radius,double angle,double u,bool pink=true)
            {
                FX.Put(dc,pink?Greetings.Pink:Greetings.Heart,x,y,radius/32,angle,Fade(u));
            }

            private static readonly Drawing Rotor=FX.Art(dc=>{
                string[] colors={"FF9C95","E44B54","FFF0A0","F59736","91EBDE","48AFA8","AEDCFF","688EDB"};
                for(int i=0;i<8;i+=2)
                {
                    Outline(dc,"M-3 2Q-37 -16 -46 -68Q-19 -50 14 -57Q34 -33 3 2Z",
                        Gradient(-42,-65,5,0,colors[i],colors[i+1]),Ink.Brown,2.7);
                    Path(dc,"M-44 -65Q-13 -40 0 -1Q-28 -23 -44 -65Z",ColorOf(colors[i+1]),Ink.Brown,2);
                    Path(dc,"M-15 -48Q-1 -46 8 -49",null,Ivory,4);
                    dc.PushTransform(new RotateTransform(90));
                }
                for(int i=0;i<4;i++) dc.Pop();
                Dot(dc,0,0,13,Gold,Ink.Brown);
                Dot(dc,-4,-5,4,Ivory);
            });

            private static Drawing Leaf(Brush color)
            {
                return FX.Art(dc=>{
                    Outline(dc,"M-22 4Q-13 -30 24 -10Q18 21 -22 4Z",color,ColorOf("538567"),2);
                    Path(dc,"M-20 4Q0 -3 8 -4",null,ColorOf("578459"),2);
                });
            }
            private static readonly Drawing[] Leaves={Leaf(Ink.Mint),Leaf(ColorOf("BCE293"))};
            private static readonly Pen BreezeRim=FX.Stroke(Ivory,9),TealWind=FX.Stroke(Ink.Teal,5),
                WarmWind=FX.Stroke(Gold,5),RedWind=FX.Stroke(Ink.Coral,5);

            private static void Wind(DrawingContext dc,double t,bool reply)
            {
                double angle=Pi*.12+Tau*((reply?5:2)*t/5-(reply ? .48:.23)*Math.Sin(Tau*t/5));
                for(int j=0;j<(reply?8:4);j++)
                {
                    double u=(t-.065-j*(reply ? .435:.95))/1.75;
                    if(u<=0 || u>=1) continue;
                    FX.Put(dc,Leaves[j%2],-49+302*u,393-215*u-40*Bell(u)+44*Math.Sin(j*8),
                        .8+.35*Bell(u),1.7*u+.27*j,Fade(u));
                }
                for(int j=0;j<2;j++)
                {
                    double u=(t+.5*j)%1.63/1.63;
                    Push(dc,91,442,1,0,Bell(u)*.85);
                    Arc(dc,92+u*21,-2.76+u*.81,.45+Bell(u)*.66,BreezeRim,j==1?TealWind:WarmWind);
                    Arc(dc,99+u*16,.28+u*.69,.41+Bell(u)*.6,BreezeRim,j==1?WarmWind:RedWind);
                    Pop(dc);
                }
                FX.Put(dc,Rotor,90,443,1,angle);
                Flicker(dc,16,511,t,17,1.28,.2);
                Flicker(dc,157,356,t,13,1.46,.64);
                if(!reply) return;
                for(int j=0;j<3;j++)
                {
                    double u=(t-.4-j*1.19)/1.74;
                    HeartAt(dc,560+77*Bell(u),507-237*u,17+12*Bell(u),.25*Math.Sin(5*u),u);
                }
                Rays(dc,566,551,.45,(t-1.8)/.93,Gold);
            }

            private static readonly Drawing Ice=FX.Art(dc=>{
                var wood=ColorOf("FFCE86");
                Box(dc,-6,22,12,85,6,wood,Ivory,9);
                Box(dc,-6,22,12,85,6,wood,Ink.Brown,3);
                Outline(dc,"M-28 35V-22Q-28 -42 -12 -42H12Q28 -42 28 -22V35Q28 41 21 41H-21Q-28 41 -28 35Z",
                    Gradient(0,-43,0,40,"FFF2D2","FFF3CD","FFB4A8","F26172"),Ink.Brown,3.5);
                Path(dc,"M-26 -14 Q-22 -21 -17 -15T-3 -15T10 -15T26 -15V35Q26 39 20 39H-21Q-26 39 -26 35Z",
                    Gradient(0,-17,0,42,"FFB3AC","FC5D70"));
                for(int s=-1;s<=1;s+=2) Box(dc,10*s-4,-23,8,49,4,ColorOf("2FE96672"),ColorOf("FFDBC7"),1.8);
                Path(dc,"M-20 -23Q-20 -33 -11 -33",null,Ivory,5);
            });
            private static readonly Drawing Frost=FX.Art(dc=>{
                for(int n=0;n<3;n++)
                {
                    dc.PushTransform(new RotateTransform(60*n));
                    LineTo(dc,0,-14,0,14,Ivory,7);
                    LineTo(dc,0,-14,0,14,Ink.Blue,3.5);
                    dc.Pop();
                }
                Dot(dc,0,0,4,Ivory);
            });

            private static void Summer(DrawingContext dc,double t,bool reply)
            {
                double reach=reply?Ease((t-.22)/1.19)*Ease((4.28-t)/1.56):0;
                double x=1021-236*reach,y=483+44*reach+64*Math.Sin(Pi*reach)+5*Math.Cos(t*5);
                FX.Put(dc,Ice,x,y,1+.07*Bell(t/.56),.13+.04*Math.Cos(7*t)-.38*reach);
                if(reply)
                {
                    double u=(t-1.29)/.95;
                    Rays(dc,675,512,Pi,u,Gold);
                    ShineAt(dc,757,502,27*Bell(u),1);
                    for(int i=0;i<3;i++)
                    {
                        double p=(t-1.5-.415*i)/1.95;
                        HeartAt(dc,1049+75*Bell(p)+26*Math.Sin(i*4+p*7),560-266*p,18+12*Bell(p),.23*Math.Sin(p*9),p,i%2==0);
                    }
                }
                else
                {
                    Rays(dc,1060,460,-.77,(t-.3)/1.02,Gold);
                    Flicker(dc,x+54,y+29,t,17,1.52,.03);
                }
                for(int i=0;i<9;i++)
                {
                    double u=(t-.4*i)/1.58;
                    if(u<=0 || u>=1) continue;
                    int d=i%2==1?1:-1;
                    FX.Put(dc,Frost,816+d*(209+94*Bell(u)),602-209*u+37*Math.Cos(i),.45+.6*Bell(u),Pi*u,Fade(u));
                }
                Flicker(dc,713,486,t,12,1.32,.14);
            }
        }
    }
}
