using System;
using System.Windows;
using System.Windows.Media;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal sealed partial class CampusAct
    {
        // Freeze repeated props. The timeline only moves the complete drawings.
        private static class Props
        {
            internal static readonly Pen BeadEdge=FX.Stroke(Warm,1.7),Ink=FX.Stroke(FX.ColorBrush("956347"),2.9);
            internal static readonly Drawing CharmChain=FX.Art(dc=>{
                LineTo(dc,0,0,0,54,Warm,6);
                for(int j=0;j<5;j++) dc.DrawEllipse(Lemon,BeadEdge,new Point(0,j*10+4),4.6,4.6);
            });
            internal static readonly Drawing Note=FX.Art(dc=>{
                var box=new Rect(-61,-69,122,138);
                dc.DrawRoundedRectangle(Ivory,FX.Stroke(Ivory,12),box,11,11);
                dc.DrawRoundedRectangle(FX.ColorBrush("FFF2C7"),FX.Stroke(FX.ColorBrush("B57845"),3),box,11,11);
                Path(dc,"M-31 -81L32 -79L29 -57L-33 -59Z",FX.ColorBrush("EFAA8D"));
                for(int j=0;j<3;j++)
                {
                    double y=-29+j*33;
                    LineTo(dc,-9,y,37,y,FX.ColorBrush("C89D6D"),4);
                    Dot(dc,-35,y,11,Ivory,FX.ColorBrush("D8AD7E"),2.5);
                }
            });
            internal static readonly Brush Check=FX.ColorBrush("4C9872"), Pencil=FX.ColorBrush("DA8963"),
                Hand=FX.ColorBrush("C7442E"), Rim=FX.ColorBrush("D09B64");
            internal static readonly Drawing Alarm=FX.Art(dc=>{
                Path(dc,"M-39 45L-51 61L0 18L50 61L40 44",null,Warm,11);
                for(int side=-1;side<=1;side+=2)
                {
                    Push(dc,side*45,-48,1,side*.72,1);
                    const string bell="M-27 0C-28 -38 28 -38 27 0Z";
                    Path(dc,bell,FX.ColorBrush("FC9978"),Ivory,11);
                    Path(dc,bell,FX.ColorBrush("FC9978"),Warm,4);
                    Pop(dc);
                }
                Dot(dc,0,0,61,Gold,Ivory,11); Dot(dc,0,0,61,null,Warm,4); Dot(dc,0,0,51,Ivory,Warm,3);
                for(int i=0;i<12;i++) Dot(dc,42*Math.Sin(Tau*i/12),-42*Math.Cos(Tau*i/12),i%3!=0?1.9:3.7,Warm);
                LineTo(dc,0,0,0,-29,Warm,5);
            });
            internal static readonly Pen StemBorder=FX.Stroke(Ivory,13),Stem=FX.Stroke(FX.ColorBrush("558441"),8),
                StemLight=FX.Stroke(FX.ColorBrush("AACA54"),4);
            internal static readonly Drawing Leaf=FX.Art(dc=>{
                Path(dc,"M0 0Q26 -26 54 -9Q32 16 0 0Z",FX.ColorBrush("93CA56"),FX.ColorBrush("5B874C"),3);
                LineTo(dc,3,-1,33,-5,Lemon,3);
            });
            internal static readonly Drawing Flower=FX.Art(dc=>{
                for(int i=0;i<7;i++)
                {
                    Push(dc,0,0,1,i*Tau/7,1);
                    Dot(dc,0,-28,15,FX.ColorBrush("FFF4AA"),FX.ColorBrush("D88A39"),2.5,19);
                    Pop(dc);
                }
                Dot(dc,0,0,22,Gold,FX.ColorBrush("BE7138"),3);
                for(int s=-1;s<=1;s+=2) Dot(dc,8*s,-3,2.6,FX.ColorBrush("8E452C"));
                Path(dc,"M-5 5Q0 12 5 5",null,Warm,2.5);
            });
            internal static readonly Drawing Dew=FX.Art(dc=>{
                Path(dc,"M0 -23C-12 -7 -18 0 -17 9C-13 31 15 30 17 8C17 -1 9 -9 0 -23Z",FX.ColorBrush("8ADADC"),Ivory,4);
                Dot(dc,-7,6,4,Ivory);
            });
            internal static readonly Brush Orange=FX.ColorBrush("F59C41"),Ember=FX.ColorBrush("F2A054"),
                Trail=FX.ColorBrush("8AEDAA56"),Hit=FX.ColorBrush("F6C849");
            private static Drawing Paper(string color)
            { return FX.Art(dc=>Path(dc,"M-9 -13L10 -11L8 13L-10 7Z",FX.ColorBrush(color),Ivory,3)); }
            internal static readonly Drawing[] Confetti={Paper("F77A61"),Paper("FFD85E"),Paper("70C7BA")};
            internal static readonly double[] Sizes={29,13,18,38,22,10};
            internal static readonly Drawing Bubble=FX.Art(dc=>{
                var fill=new LinearGradientBrush(Color.FromArgb(207,224,255,255),Color.FromArgb(201,112,198,226),90);
                fill.GradientStops.Add(new GradientStop(Color.FromArgb(128,159,232,241),.49));
                Dot(dc,0,0,30,fill,Ivory,6); Dot(dc,0,0,29,null,FX.ColorBrush("55B6C6"),2.6);
                Path(dc,"M-20 -7Q-17 -17 -9 -19",null,Brushes.White,6);
                Dot(dc,14,15,4,Ivory);
            });
            internal static readonly Drawing Slice=FX.Art(dc=>{
                Dot(dc,0,0,39,FX.ColorBrush("FFCF4B"),Ivory,7);
                Dot(dc,0,0,39,null,FX.ColorBrush("D89633"),2);
                Dot(dc,0,0,31,FX.ColorBrush("FFE680"),Ivory,3);
                for(int k=0;k<8;k++) LineTo(dc,0,0,31*Math.Sin(k*Pi/4),31*Math.Cos(k*Pi/4),Ivory,3);
                Dot(dc,0,0,5,Ivory);
            });
            internal static readonly double[] Hits={.17,.515,.797};
            internal static readonly Drawing Shuttle=FX.Art(dc=>{
                const string feathers="M-16 -8L-43 -71Q0 -91 43 -71L16 -8Z", cork="M-19 -16C-25 30 25 30 19 -16Z";
                var edge=FX.ColorBrush("A06948");
                Path(dc,feathers,Ivory,Ivory,10);
                Path(dc,feathers,FX.ColorBrush("FFFDF3"),edge,3);
                for(int j=-1;j<=1;j++) LineTo(dc,j*8,-16,j*22,-76,FX.ColorBrush("B9C9C6"),3);
                Path(dc,"M-33 -51Q0 -64 33 -51",null,FX.ColorBrush("C3D8D1"),3);
                Path(dc,cork,FX.ColorBrush("FFE0A1"),Ivory,10);
                Path(dc,cork,FX.ColorBrush("FFDF99"),edge,3);
                Path(dc,"M-20 -23H20L18 -10H-18Z",Red,Warm,3);
                Dot(dc,-7,-3,4,Ivory);
            });
            internal static readonly Drawing Fish=FX.Art(dc=>{
                Dot(dc,0,0,42,FX.ColorBrush("FFCC66"),Ivory,9,30);
                Dot(dc,0,0,42,null,Warm,3.5,30);
                Path(dc,"M0 -28Q-11 0 0 28",null,FX.ColorBrush("D68531"),3);
                Path(dc,"M-29 -2Q-22 -13 -13 -3",null,Warm,4);
                Dot(dc,-22,9,7,FX.ColorBrush("F49353"),null,0,4);
                Path(dc,"M8 -9Q19 -2 8 6 M21 -9Q32 -2 21 6",null,FX.ColorBrush("D68435"),3.5);
            });
            internal static readonly Pen SteamEdge=FX.Stroke(FX.ColorBrush("6EEDAD74"),11),
                Steam=FX.Stroke(FX.ColorBrush("FFF9EB"),5.5),TailEdge=FX.Stroke(Ivory,9),Tail=FX.Stroke(Warm,3.2);
            internal static readonly Brush Fin=FX.ColorBrush("FFC55E");
        }

        private static void Bag(DrawingContext dc,double t)
        {
            double swing=-.24-.34*Math.Sin(t*Tau*2)*Math.Exp(-2.15*t)-.08*Math.Sin(t*Tau*3);
            Push(dc,109,545,1,swing,1);
            dc.DrawDrawing(Props.CharmChain);
            FX.Put(dc,Charm,0,69,26.0/27,-swing*.5);
            ShineAt(dc,13,54,14,Bell((t-.08)/.22));
            Pop(dc);
            ShineAt(dc,-108,543,17,Bell((t-.49)/.2),t*.4);
        }

        private static void Ribbon(DrawingContext dc,double age)
        {
            double t=age/3.9%1;
            ShineAt(dc,85,228,18,Bell((t-.72)/.22),-.22);
            ShineAt(dc,66,209,7,Bell((t-.78)/.16));
        }

        private static class Greetings
        {
            internal static readonly Brush Peach=FX.ColorBrush("FF9764");
            internal static readonly Drawing Heart=Sweet(false),Pink=Sweet(true);
            internal static readonly Drawing Halo=FX.Art(dc=>Dot(dc,0,0,82,
                new RadialGradientBrush(Color.FromArgb(160,255,176,136),Color.FromArgb(0,255,176,136))));
            // Start in seconds, signed final x, height and radius.
            internal static readonly double[,] Trail={
                {0,-264,286,34},{.16,253,336,31},{.48,-215,165,18},
                {.66,288,215,17},{.87,-291,266,22},{1.1,226,238,23}
            };

            private static Drawing Sweet(bool rose)
            {
                return FX.Art(dc=>{
                    var colors=new LinearGradientBrush { StartPoint=new Point(0,-24),EndPoint=new Point(3,24),
                        MappingMode=BrushMappingMode.Absolute };
                    colors.GradientStops.Add(new GradientStop(rose?Color.FromRgb(255,180,173):Color.FromRgb(255,137,122),0));
                    colors.GradientStops.Add(new GradientStop(rose?Color.FromRgb(255,144,142):Color.FromRgb(250,75,80),.45));
                    colors.GradientStops.Add(new GradientStop(rose?Color.FromRgb(246,101,109):Color.FromRgb(211,31,69),1));
                    const string shape="M0 29C-9 22 -33 8 -33 -9C-33 -29 -12 -34 0 -19C12 -34 33 -29 33 -9C33 8 9 22 0 29Z";
                    Path(dc,shape,colors,Ivory,8);
                    Path(dc,shape,colors,FX.ColorBrush(rose?"D1484A":"A92732"),2.8);
                    Path(dc,"M-23 -9Q-23 -16 -16 -18",null,FX.ColorBrush("FFF8E9"),5.7);
                    Dot(dc,-9,-18,2.2,Ivory);
                });
            }
        }

        private static void WaveAccents(DrawingContext dc,double age)
        {
            for(int i=0;i<2;i++)
            {
                double u=(age/2.26-i*.43)/.38;
                Rays(dc,-177,504,-2.44,u,Greetings.Peach);
                ShineAt(dc,-237,568,17,Bell(u),u*.4);
                ShineAt(dc,208,340,18,Bell(u-.23),-u*.22);
            }
            WaveStar(dc,age-.32,-225,385,26);
            WaveStar(dc,age-.66,-267,451,13);
            WaveStar(dc,age-1.32,231,425,19);
        }

        private static void WaveStar(DrawingContext dc,double elapsed,double x,double y,double radius)
        {
            double u=elapsed/.72;
            if(u>0 && u<1) ShineAt(dc,x,y-31*Out(u),radius*Bell(u),1,-.4+u*.8);
        }

        private static void HeartAccents(DrawingContext dc,double age)
        {
            for(int i=0;i<2;i++)
            {
                double v=(age-.1-i*.83)/.72;
                if(v<=0 || v>=1) continue;
                double pulse=Bell(v);
                FX.Put(dc,Greetings.Halo,0,597,1,0,.74*pulse);
                ShineAt(dc,-23,582,15*pulse,1,.18);
                ShineAt(dc,32,612,8*pulse,1,-.18);
                for(int side=-1;side<=1;side+=2)
                    ShineAt(dc,side*(102+48*Out(v)),611-62*v,15*pulse,1,.45*side);
            }
            var trail=Greetings.Trail;
            for(int i=0;i<trail.GetLength(0);i++)
            {
                double u=(age-trail[i,0])/1.24;
                if(u<=0 || u>=1) continue;
                double side=Math.Sign(trail[i,1]);
                double x=side*(50+(Math.Abs(trail[i,1])-50)*Out(u*1.68)+Math.Sin(u*6+i)*14);
                double y=600-(600-trail[i,2])*u-48*Bell(u);
                double scale=trail[i,3]*Out(u/.38)*(1+.085*Math.Sin(u*11))/32;
                FX.Put(dc,i%3==2?Greetings.Pink:Greetings.Heart,x,y,scale,
                    side*(.13+.21*Math.Sin(u*6)),Span(u,.115,.70));
                ShineAt(dc,x-side*37,y+30,10,Bell((u-.15)/.82),-.2);
            }
        }

        private static void Notes(DrawingContext dc,double t)
        {
            for(int j=0;j<3;j++)
            {
                double n=Clamp((t-.06-j*.22)/.17);
                if(n<=0 || t>=.97) continue;
                dc.PushOpacity(1-LayeredPose.Ease((t-.8)/.17));
                var ink=new StreamGeometry();
                using(var g=ink.Open())
                {
                    g.BeginFigure(new Point(-78,561+j*8),false,false);
                    for(int m=1;m<=24*n;m++)
                        g.LineTo(new Point(-78+m*(61-j*5)/24.0,561+j*8-m*.09+1.8*Math.Sin(m*1.8)),true,false);
                }
                dc.DrawGeometry(null,Props.Ink,ink);
                if(n<1) Rays(dc,-72,486,-2.18,n,Props.Pencil);
                dc.Pop();
            }
            double a=Span(t,.14,.74);
            Push(dc,212+25*a,534-112*a-9*Math.Sin(t*Tau),.65+.35*a,-.11+.05*Math.Sin(t*Tau),a);
            dc.DrawDrawing(Props.Note);
            for(int j=0;j<3;j++)
            {
                double v=Clamp((t-.2-j*.22)/.08),y=-29+j*33;
                if(v<=0) continue;
                LineTo(dc,-45,y,-45+9*Clamp(v*3),y+9*Clamp(v*3),Props.Check,6);
                if(v>1.0/3) LineTo(dc,-36,y+9,-36+19*(v*1.5-.5),y+9-23*(v*1.5-.5),Props.Check,6);
            }
            ShineAt(dc,61,-59,24,Bell((t-.68)/.2),.16);
            Pop(dc);
            ShineAt(dc,-17,560,12,Bell((t-.72)/.14));
        }

        private static void Clock(DrawingContext dc,double t)
        {
            double a=Span(t,.21,.72),s=Out(t/.21);
            double tick=Math.Floor(t*8)+LayeredPose.Ease((t*8%1)*5);
            LineTo(dc,19,510,19+11*Math.Sin(tick*.64),510-10*Math.Cos(tick*.64),Props.Hand,2.4);
            for(int i=0;i<2;i++) Dot(dc,168+23*i,412-34*i,.1+(6+3*i)*a,Ivory,Props.Rim,2);
            Push(dc,202+53*s,338-58*s,.5+.5*s+.055*Math.Sin(6*Pi*t),.15+.066*Math.Sin(Tau*t*4),a);
            dc.DrawDrawing(Props.Alarm);
            LineTo(dc,0,0,30*Math.Sin(tick*.63),-30*Math.Cos(tick*.63),Red,5);
            Dot(dc,0,0,6,Red);
            Rays(dc,49,-43,-.72,(t-.26)/.26,Red);
            Rays(dc,-43,-46,-2.25,(t-.55)/.22,Red);
            Pop(dc);
            ShineAt(dc,13,504,16,Bell((t-.08)/.21));
        }

        private static void Sprout(DrawingContext dc,double t)
        {
            double a=LayeredPose.Ease((t-.1)/.29)*(1-LayeredPose.Ease((t-.81)/.18)),u=Math.Sin(Tau*2*t);
            double x=22+185*a,y=484-76*a-7*u;
            if(a>0)
            {
                var stem=new StreamGeometry();
                using(var g=stem.Open())
                {
                    g.BeginFigure(new Point(20,486),false,false);
                    g.BezierTo(new Point(60+41*a,500),new Point(x-30,y+20),new Point(x,y),true,false);
                }
                dc.DrawGeometry(null,Props.StemBorder,stem);
                dc.DrawGeometry(null,Props.Stem,stem);
                dc.DrawGeometry(null,Props.StemLight,stem);
                FX.Put(dc,Props.Leaf,x-55,y+43,a,.28-.26*u);
                double b=Span((t-.26)/.62,.19,.86);
                FX.Put(dc,Props.Flower,x,y,b*(1+.057*Math.Sin(Tau*3*t)),.2*u-.25*(1-b));
            }
            for(int i=0;i<3;i++)
            {
                double n=(t-.34-.09*i)/.35;
                ShineAt(dc,221+i*27+Math.Sin(n*Pi)*8,367+21*i-Out(n)*68,16-i*2,Bell(n),.2*n);
            }
            double dew=(t-.36)/.44;
            FX.Put(dc,Props.Dew,-39-179*Out(dew),454-102*Bell(dew)+40*Clamp(dew),Bell(dew),-.45+Clamp(dew));
            ShineAt(dc,38,450,15,Bell((t-.04)/.23),.12);
        }

        private static void Grade(DrawingContext dc,double t)
        {
            for(int dir=-1;dir<=1;dir+=2)
            {
                Rays(dc,dir*188,155,dir<0?-2.46:-.64,(t-.04)/.29,Props.Orange);
                for(int k=0;k<6;k++)
                {
                    double n=(t-.075-.031*k)/(.63+k%3*.06);
                    if(n<=0 || n>=1) continue;
                    double x=dir*(99+(153+k*73%104)*Out(n)+14*Math.Sin(n*Tau+k));
                    double y=476-(205+k*42)*4*n*(1-n)+178*n;
                    double a=Span(n,.14,.64);
                    if(k==1 || k==4) FX.Put(dc,Charm,x,y,(k==4?36:22)/27.0,n*3*dir,a);
                    else FX.Put(dc,Props.Confetti[k%3],x,y,a,n*6*dir);
                }
            }
            for(int j=0;j<3;j++) ShineAt(dc,39,513+j*19,14,Bell((t-.1-j*.08)/.21));
            ShineAt(dc,-49,473,19,Bell((t-.29)/.31),.18);
            ShineAt(dc,47,461,23,Bell((t-.48)/.3),-.24);
            ShineAt(dc,65,445,11,Bell((t-.53)/.23));
        }

        private static void Soda(DrawingContext dc,double t)
        {
            for(int k=0;k<5;k++)
            {
                double n=(t*3+k*.22)%1;
                Dot(dc,14*Math.Sin(n*Tau+k*2),561-33*n,.4+3*Bell(n),Ivory);
            }
            for(int side=-1;side<=1;side+=2)
                for(int k=0;k<6;k++)
                {
                    double n=(t-.035-k*.061-(side==1?.045:0))/.58;
                    if(n<=0 || n>=1) continue;
                    double x=side*(42+Out(n*1.64)*(187+23*(k%3))+Math.Sin(n*Tau+k+side)*21);
                    double y=498-(220+(k*83+side*31)%162)*n;
                    FX.Put(dc,Props.Bubble,x,y,Props.Sizes[k]*(.55+.45*Out(n*3))/30,.12,Span(n,.13,.86));
                    if(k==3 || k==0) FX.Put(dc,FX.Shine,x,y,1.28,.16,Bell((n-.8)*5));
                }
            double v=(t-.13)/.76;
            FX.Put(dc,Props.Slice,124+149*Out(v),460-184*Bell(v)-127*Clamp(v),Span(v,.31,.75),v*3.3);
            ShineAt(dc,-23,468,13,Bell((t-.1)/.23));
            ShineAt(dc,24,537,17,Bell((t-.48)/.27));
        }

        // The three contacts use the same timestamps as the wrist impulses.
        private static Point Flight(double t,out double angle)
        {
            double q;
            if(t<.17) { q=t/.17; angle=.4-.1*q; return new Point(348-130*q,143+243*q*q); }
            if(t>.797) { q=(t-.797)/.203; angle=.5+1.4*q; return new Point(218+234*q,386-253*q*(2-q)); }
            bool first=t<.515;
            q=first?(t-.17)/.345:(t-.515)/.282;
            angle=.37+.36*Math.Sin(q*Tau);
            return new Point(218+(first?85:59)*Math.Sin(q*Pi),386-(first?255:189)*4*q*(1-q));
        }

        private static void Rally(DrawingContext dc,double t)
        {
            double angle;
            for(int k=7;k>0;k--)
            {
                var p=Flight(Math.Max(0,t-k*.008),out angle);
                Dot(dc,p.X,p.Y,7-.74*k,Props.Trail,Ivory,1);
            }
            foreach(double hit in Props.Hits)
            {
                double d=(t-hit)/.145;
                if(d<0 || d>=1) continue;
                Rays(dc,235,399,-.49,d,Gold);
                Push(dc,209,402,1,-.71,Bell(d));
                Dot(dc,0,0,18+Out(d)*42,null,Props.Hit,6,7+Out(d)*19);
                Pop(dc);
                ShineAt(dc,210,394,32,Bell(d),.6);
            }
            var ball=Flight(t,out angle);
            FX.Put(dc,Props.Shuttle,ball.X,ball.Y,.94,angle,Span(t,.09,.904));
        }

        private static void Treat(DrawingContext dc,double t)
        {
            for(int i=0;i<2;i++)
            {
                double n=(t-i*.093)/.68;
                if(n<=0 || n>=1) continue;
                Push(dc,88+i*31+110*Out(n),476-65*Clamp(n),.92-.14*i,0,Span(n,.36,.58));
                double v=8*Math.Sin(n*7+i);
                var steam=new StreamGeometry();
                using(var g=steam.Open())
                {
                    g.BeginFigure(new Point(),false,false);
                    g.BezierTo(new Point(-6+v,-19),new Point(24+v,-23),new Point(15,-42),true,true);
                    g.BezierTo(new Point(9,-57),new Point(9,-62),new Point(18+v,-76),true,true);
                }
                dc.DrawGeometry(null,Props.SteamEdge,steam);
                dc.DrawGeometry(null,Props.Steam,steam);
                Pop(dc);
            }
            for(int j=0;j<5;j++)
            {
                double n=(t-.106-j*.05)/.45;
                if(n<=0 || n>=1) continue;
                Push(dc,61+Out(n)*(62+17*j),455-75*Bell(n)+156*n*n,Bell(n),n*5,1);
                Dot(dc,0,0,6+j%3,Gold,Warm,2.5,5);
                Pop(dc);
            }
            double q=(t-.17)/.75;
            if(q>0 && q<1)
            {
                Push(dc,-90-Out(q)*192,472-181*Clamp(q)+18*Math.Sin(q*Tau*2),Span(q,.23,.75),.3*Math.Sin(q*8)+.24,1);
                double v=8*Math.Sin(q*Tau*4);
                var fin=new StreamGeometry();
                using(var g=fin.Open())
                {
                    g.BeginFigure(new Point(26,0),true,true);
                    g.LineTo(new Point(64,-27+v),true,false);
                    g.LineTo(new Point(58,v),true,false);
                    g.LineTo(new Point(63,24+v),true,false);
                }
                dc.DrawGeometry(Props.Fin,Props.TailEdge,fin);
                dc.DrawGeometry(Props.Fin,Props.Tail,fin);
                dc.DrawDrawing(Props.Fish);
                Pop(dc);
            }
            ShineAt(dc,-210,240,19,Bell((t-.39)/.38));
            ShineAt(dc,-167,259,10,Bell((t-.46)/.32));
            Rays(dc,149,340,-.42,(t-.24)/.4,Props.Ember);
        }
    }
}
