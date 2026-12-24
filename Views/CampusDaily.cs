using System;
using System.Windows;
using System.Windows.Media;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal sealed partial class CampusAct
    {
        internal sealed class Daily : CompanionAct, IGroundEffect
        {
            private readonly MatrixTransform _stage;
            private readonly Point _stars;
            private readonly Action<DrawingContext,double> _accents;

            private Daily(DailyAction action, LayeredPose figure, MatrixTransform stage, string line, Point stars,
                Action<DrawingContext,double> accents) : base(action,figure,line)
            {
                _stage = stage;
                _stars = stars;
                _accents = accents;
            }

            internal static Daily Create(string key, DailyAction action)
            {
                switch(action)
                {
                    case DailyAction.Morning:
                        return new Daily(action,Cel(key,4.9,433.7),CampusArt.Stage(1.03509,0.97744,0.14035,32.28),
                            "早呀！吐司还热着呢。",new Point(83,628),Breakfast);
                    case DailyAction.Evening:
                        return new Daily(action,Cel(key,4.9,430.8),CampusArt.Stage(1.02017,1.00088,0.18156,1.54266),
                            "今天辛苦啦，弹首歌给你听。",new Point(105,625),Music);
                    case DailyAction.Water:
                        return new Daily(action,Cel(key,0.8,425.8),CampusArt.Stage(1.00855,0.98381,-0.08547,28.11119),
                            "刚好温温的，喝一口吧。",new Point(89,636),WarmCup);
                    case DailyAction.Stretch:
                        return new Daily(action,Cel(key,5.4,420.1),CampusArt.Stage(1,1.00248,0,13.74512),
                            "课间啦，起来陪我走两步吧！",new Point(78,616),Walk);
                    case DailyAction.EyeRest:
                        return new Daily(action,Cel(key,11.8,417.3),CampusArt.Stage(0.9916,0.99162,0.05042,18.24767),
                            "歇歇眼睛，看远处那只风筝！",new Point(109,615),Kite);
                    case DailyAction.Nap:
                        return new Daily(action,Cel(key,6.2,543.4),CampusArt.Stage(0.98061,0.98417,0,14.73584),
                            "嘘……让我陪小橘眯一会儿。",new Point(64,775),CatNap);
                    default: throw new ArgumentOutOfRangeException("action");
                }
            }

            public override Matrix Motion(double age)
            {
                double lift = Action==DailyAction.Morning ? 2.9*Bell(age/.49) :
                              Action==DailyAction.Stretch ? 1.9*Bell(age/.46) : 0;
                return new Matrix(1,0,0,1,0,-lift);
            }

            public void Ground(DrawingContext dc, Matrix motion, Size size)
            {
                double width = Action==DailyAction.Nap ? 1.4 : Action==DailyAction.Evening ? 1.18 : 1;
                dc.PushTransform(new ScaleTransform(width,1));
                FX.Put(dc,Shade,0,CampusArt.Foot,149);
                dc.Pop();
            }

            public override void Paint(DrawingContext dc, double age)
            {
                double length = Duration(Action)*.001;
                double fade = LayeredPose.Ease(age/.25)*LayeredPose.Ease((length-age)/.41);
                if (fade<=0) return;
                dc.PushTransform(_stage);
                dc.PushOpacity(fade);
                _accents(dc,age);
                double u = age/length;
                ShineAt(dc,_stars.X,_stars.Y,8,Bell((u-.11)/.23)+Bell((u-.6)/.14),.12);
                dc.Pop(); dc.Pop();
            }

            private static void Glimmer(DrawingContext dc,double x,double y,double t,double period,double r)
            {
                double u = t/period%1;
                ShineAt(dc,x+4*Math.Sin(u*Tau),y-9*Bell(u),r*Bell(u),Bell(u),u*.62-.31);
            }

            private static Brush Tint(string a,string b,string c,double middle)
            {
                var brush = new LinearGradientBrush { EndPoint=new Point(.35,1) };
                brush.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString("#"+a),0));
                brush.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString("#"+b),middle));
                brush.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString("#"+c),1));
                return brush;
            }

            // Keep fixed paths and brushes off the animation clock.
            private static readonly Brush ToastRay=FX.ColorBrush("FA9052"), SunRay=FX.ColorBrush("FF9C27"),
                FlagRay=FX.ColorBrush("F7A13E"), Mist=FX.ColorBrush("7DD9EC");
            private static readonly Drawing Sun = FX.Art(dc => {
                Dot(dc,0,0,32,Tint("FFF99B","FFD34E","FF9E37",.56),Ivory,11);
                Dot(dc,0,0,32,null,FX.ColorBrush("CF691C"),3.5);
                Path(dc,"M-20 -11 Q-13 -23 -4 -23",null,Ivory,5);
            });

            private static void Breakfast(DrawingContext dc,double t)
            {
                CampusAct.Rays(dc,-123,585,-2.72,(t-.04)/.8,ToastRay);
                CampusAct.Rays(dc,-123,585,-2.72,(t-1.88)/.8,ToastRay);
                double u=t/3.9;
                Push(dc,-246-12*Bell(u),310-72*Out(u*2.8)+10*Math.Sin(t*3.2),
                    .82*Span(u,.135,.83),.13*Math.Sin(t*2.3),1);
                FX.Put(dc,FX.Glow,0,0,93,0,.42);
                for(int n=0;n<8;n++)
                {
                    double a=n*Pi/4+t*.34, e=55+5*Math.Sin(t*5+n), x=Math.Cos(a), y=Math.Sin(a);
                    LineTo(dc,43*x,43*y,e*x,e*y,Ivory,14);
                    LineTo(dc,43*x,43*y,e*x,e*y,SunRay,8);
                }
                dc.DrawDrawing(Sun);
                Pop(dc);
                Glimmer(dc,218,421,t,1.33,20);
                Glimmer(dc,236,454,t+.45,1.78,10);
                Glimmer(dc,-182,519,t+.31,1.95,14);
                Glimmer(dc,155,578,t,1.91,16);
            }

            private static readonly Drawing Moon = FX.Art(dc => {
                FX.Put(dc,FX.Glow,0,0,79,0,.35);
                const string shape="M-7 -46C-68 -30 -48 53 6 44Q39 42 45 11C11 26 -21 -5 -7 -46Z";
                Path(dc,shape,Lemon,Ivory,11);
                Path(dc,shape,Gold,FX.ColorBrush("B96630"),3.6);
                Path(dc,"M-20 -27 Q-34 -11 -27 10",null,Lemon,5);
                ShineAt(dc,20,-17,14,1,.2);
            });

            private static Drawing Quaver(string color)
            {
                return FX.Art(dc => {
                    const string shape="M-3 -22Q-2 -28 4 -25Q11 -14 23 -13Q28 -11 24 -6Q18 -1 7 -7L7 12C7 28 -24 34 -24 17Q-24 4 -3 5Z";
                    Path(dc,shape,Ivory,Ivory,10);
                    Path(dc,shape,FX.ColorBrush(color),FX.ColorBrush("904149"),3.5);
                    Path(dc,"M-17 16 Q-15 11 -9 11",null,Ivory,3);
                });
            }
            private static readonly Drawing[] MusicNotes={Quaver("FA747D"),Quaver("87CDD7"),Quaver("FFBE52")};
            private static readonly double[] Rhythm={.17,.56,.98,1.38,1.76,2.15,2.54,2.9,3.28};
            private static readonly Drawing Strum=FX.Art(dc =>
                Path(dc,"M-18 -14 Q-5 -1 -10 8",null,FX.ColorBrush("FFF1AD"),4.6));

            private static void Music(DrawingContext dc,double t)
            {
                foreach(double at in Rhythm)
                {
                    double p=(t-at)/.28;
                    if(p<=0 || p>=1) continue;
                    FX.Put(dc,Strum,-9,616+p*12,1,0,Bell(p));
                    ShineAt(dc,-18,611+p*15,11,Bell(p),.3);
                }
                for(int i=0;i<6;i++)
                {
                    double p=(t-.12-.47*i)/1.42;
                    if(p<=0 || p>=1) continue;
                    int side=i%2==0 ? 1 : -1;
                    double x=side*(128+132*Out(p*1.29)+23*Math.Sin(5*p+i)), y=615-316*p-28*Bell(p);
                    FX.Put(dc,MusicNotes[i%3],x,y,1.18*(.82+.18*Math.Sin(6*p+i)),
                        side*.28+.2*Math.Sin(8*p+i),Span(p,.19,.65));
                    ShineAt(dc,x+35*side,y+48,12,Bell(p),p*.8);
                }
                FX.Put(dc,Moon,259,238-17*Math.Sin(t*2),Span(t/3.9,.21,.87),.2*Math.Sin(t*1.8));
                Glimmer(dc,-205,221,t+.36,1.6,14);
                Glimmer(dc,287,308,t+.84,2.45,14);
            }

            private static readonly Drawing Steam = FX.Art(dc => {
                const string curve="M0 0 C21 -18 -16 -32 1 -55";
                Path(dc,curve,null,FX.ColorBrush("52C78455"),12);
                Path(dc,curve,null,FX.ColorBrush("FFFDF5"),7);
            });
            private static readonly Drawing Drop = FX.Art(dc => {
                const string shape="M0 -31C-3 -19 -23 -5 -23 9A23 22 0 0 0 23 9C23 -4 5 -22 0 -31Z";
                Path(dc,shape,Ivory,Ivory,9);
                Path(dc,shape,Tint("A3E9FF","67D5F0","2EB3E0",.64),FX.ColorBrush("307F98"),3);
                Path(dc,"M-13 11 Q-16 5 -8 -4",null,FX.ColorBrush("F5FEFF"),5);
            });

            private static void WarmCup(DrawingContext dc,double t)
            {
                for(int j=0;j<3;j++)
                {
                    double p=(t-.32-j*1.04)/2.18;
                    if(p<=0 || p>=1) continue;
                    int s=j%2==0 ? -1 : 1;
                    double x=s*(183+45*Out(p)+14*Math.Sin(t*3)),y=650-166*p;
                    FX.Put(dc,Drop,x,y,(j==0 ? 25 : 19)/28.0,s*.26,Span(p,.25,.62));
                    Dot(dc,x+s*27,y+24,5.2*Bell(p),Mist,Ivory,3*Bell(p));
                }
                Glimmer(dc,-250,364,t+.59,2.21,16);
                Glimmer(dc,202,417,t,2.43,12);
                Glimmer(dc,-52,599,t,2.28,11);
                for(int n=0;n<2;n++)
                {
                    double u=(t/2.34+n*.48)%1;
                    FX.Put(dc,Steam,47+n*13+Math.Sin(u*4+n)*4+u*10,554-u*36,.48,.17,.89*Bell(u));
                }
            }

            private static readonly double[,] Steps={{124,856,1.27},{184,878,1.18},{210,818,.92},{273,810,.75}};
            private static readonly Drawing Print = FX.Art(dc => {
                var fill=Tint("FFC062","FF8960","EE6550",.61);
                var edge=FX.ColorBrush("AF4C30");
                const string sole="M-13 1C-22 -10 -18 -32 -4 -33C12 -34 21 -15 13 -4L9 1Q0 5 -13 1Z "+
                    "M-9 11Q0 14 10 9Q17 25 4 28Q-11 30 -9 11Z";
                Path(dc,sole,fill,Ivory,10);
                Path(dc,sole,fill,edge,2.9);
                Path(dc,"M-11 -16Q-10 -24 -4 -25",null,FX.ColorBrush("FFF4D6"),3.6);
            });

            private static void Walk(DrawingContext dc,double t)
            {
                for(int j=0;j<Steps.GetLength(0);j++)
                {
                    double u=t-.51-j*.58;
                    if(u<=0 || u>=2.78) continue;
                    double x=Steps[j,0],y=Steps[j,1],a=Steps[j,2];
                    double pop=Bell(u/.34),fade=LayeredPose.Ease((2.78-u)/.88);
                    double w=(.82-j*.026)*(.55+.45*LayeredPose.Ease(u/.14)+.24*pop)*(.77+.23*fade);
                    Push(dc,x,y,w,a,fade*LayeredPose.Ease(u/.1));
                    if(j%2==1) dc.PushTransform(new ScaleTransform(-1,1));
                    FX.Put(dc,FX.Glow,0,0,53*pop,0,.5);
                    dc.DrawDrawing(Print);
                    if(j%2==1) dc.Pop();
                    Pop(dc);
                    if(u<.62) ShineAt(dc,x+Math.Cos(a)*29+8,y-30-10*Out(u/.46),13*Bell(u/.62),1,.21);
                }
                CampusAct.Rays(dc,-263,485,-2.76,(t-.05)/1.05,FlagRay);
                CampusAct.Rays(dc,-263,485,-2.76,(t-3.28)/1.05,FlagRay);
                Glimmer(dc,-249,352,t,2.22,17);
                Glimmer(dc,-286,386,t+.21,2.22,9);
                Glimmer(dc,267,409,t+.61,1.92,18);
                Glimmer(dc,237,501,t+.88,2.23,13);
            }

            private static readonly Drawing Diamond=FX.Art(dc => {
                const string kite="M0 -75L66 -16L0 81L-66 -16Z";
                Path(dc,kite,FX.ColorBrush("FF7661"),Ivory,14);
                Path(dc,"M0 -75V-16H-66ZM0 -16H66L0 81Z",FX.ColorBrush("FFE9A0"));
                Path(dc,"M0 -75V81M-66 -16H66",null,Ivory,4.5);
                Path(dc,kite,null,FX.ColorBrush("95431E"),4.3);
                ShineAt(dc,0,-16,21,1);
            });
            private static Drawing Bow(string color)
            {
                return FX.Art(dc=>{
                    const string shape="M0 0Q-32 -23 -21 13L0 2Q31 23 21 -13Z";
                    Path(dc,shape,Ivory,Ivory,9);
                    Path(dc,shape,FX.ColorBrush(color),FX.ColorBrush("964E2B"),3);
                    Dot(dc,0,0,4,Gold);
                });
            }
            private static readonly Drawing CoralBow=Bow("FF8666"), MintBow=Bow("79DACE");
            private static readonly Drawing Wind=FX.Art(dc=>{
                const string curve="M-11 0C70 4 63 -43 38 -28C29 -20 49 -12 63 -26";
                Path(dc,curve,null,Ivory,10);
                Path(dc,curve,null,FX.ColorBrush("78CACA"),4.5);
            });
            private static readonly Pen CordRim=FX.Stroke(FX.ColorBrush("FFFBEC"),7),
                CordInk=FX.Stroke(FX.ColorBrush("BF7C43"),3), TailRim=FX.Stroke(Ivory,10),
                TailInk=FX.Stroke(FX.ColorBrush("B66241"),4.4);

            private static void Curve(DrawingContext dc,Point start,Point a,Point b,Point end,Pen rim,Pen ink)
            {
                var path=new StreamGeometry();
                using(var g=path.Open())
                {
                    g.BeginFigure(start,false,false);
                    g.BezierTo(a,b,end,true,false);
                }
                path.Freeze();
                dc.DrawGeometry(null,rim,path);
                dc.DrawGeometry(null,ink,path);
            }

            private static void Kite(DrawingContext dc,double t)
            {
                double u=t/5, rise=LayeredPose.Ease((t-.12)/2.36), back=LayeredPose.Ease((t-3.46)/1.6);
                double x=247+34*Bell(u)-12*Math.Sin(t*3.05), y=398-240*rise+96*back+16*Math.Cos(t*3.98);
                double k=(.87-.18*rise+.13*back)*LayeredPose.Ease(t/.39);
                // The cord starts at the spool in the right hand, below the curl.
                Curve(dc,new Point(150,507),new Point(237-10*Math.Sin(t*3),537),
                    new Point(x+72*Bell(u),y+158),new Point(x,y),CordRim,CordInk);
                Push(dc,x,y,k,.29-.24*Math.Sin(t*3),1);
                Curve(dc,new Point(0,71),new Point(-11,129),new Point(36-26*Math.Sin(t*3),138),
                    new Point(9,186),TailRim,TailInk);
                for(int m=0;m<3;m++)
                {
                    double xx=(m==0?0:m==1?9:10)-(m==0?2:m==1?10:6)*Math.Sin(t*3);
                    FX.Put(dc,m==1?MintBow:CoralBow,xx,m==0?98:m==1?136:175,
                        1-m*.115,-.29*Math.Sin(t*3-m*.74));
                }
                dc.DrawDrawing(Diamond);
                Pop(dc);
                dc.PushTransform(new ScaleTransform(-1,1));
                for(int i=0;i<2;i++)
                {
                    double p=(t/2.45+i*.32)%1;
                    FX.Put(dc,Wind,253+26*Math.Cos(p*4+i),330+86*i-p*100,1,0,Bell(p)*.95);
                }
                Glimmer(dc,254,202,t,2.02,18);
                Glimmer(dc,-236,518,t+.41,1.71,17);
                dc.Pop();
            }

            private static readonly Drawing SleepBubble=FX.Art(dc=>{
                var fill=new LinearGradientBrush(Color.FromArgb(208,237,255,255),Color.FromArgb(188,129,206,239),42);
                Dot(dc,0,0,19,fill,FX.ColorBrush("8A655C"),2.2);
                Dot(dc,-6,-8,4.7,Ivory);
            });
            private static readonly Drawing SleepMark=FX.Art(dc=>{
                const string z="M-16 -18 L18 -18 -17 19 17 19";
                Path(dc,z,null,Ivory,17);
                Path(dc,z,null,FX.ColorBrush("8263B2"),10);
            });

            private static void CatNap(DrawingContext dc,double t)
            {
                double alpha=LayeredPose.Ease((t-.3)/.7)*LayeredPose.Ease((6.84-t)/.65);
                if(alpha<=0) return;
                dc.PushOpacity(alpha);
                double puff=.5-.5*Math.Cos(Tau*t/2.4);
                FX.Put(dc,SleepBubble,-18+4*puff,716-8*puff,.20+.49*puff,0,.91);
                for(int n=0;n<3;n++)
                {
                    double p=(t/3.35+n/3.0)%1;
                    FX.Put(dc,SleepMark,229+57*p+13*Math.Sin(t*2+n),504-262*p,
                        .54+.71*p,.2*Math.Sin(p*6+n),Span(p,.16,.74));
                }
                Glimmer(dc,-257,401,t,2.82,16);
                Glimmer(dc,-283,431,t+.58,2.82,9);
                double v=t/3.42%1;
                FX.Put(dc,Greetings.Pink,-239-20*Bell(v),684-122*v,(15+7*Bell(v))/32,-.17,Span(v,.24,.6));
                dc.Pop();
            }
        }
    }
}
