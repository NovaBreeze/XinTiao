using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    // The original layered JK clips and the full-body idle drawings share
    // a timer, but each owns its own artwork and effects.
    internal interface ICampusClip : IPoseEffect, IGroundEffect
    {
        int Duration { get; }
        LayeredPose Figure { get; }
    }

    internal interface ICampusAction : ICampusClip
    {
        string Line { get; }
    }

    internal sealed partial class CampusAct : ICampusAction
    {
        internal const string Outfit = "JK";
        internal readonly Pose PoseId;
        public int Duration { get; private set; }
        public string Line { get; private set; }
        private readonly int _lift;
        private readonly CampusArt _art;
        private readonly Action<DrawingContext,double> _paint;
        private readonly Lazy<LayeredPose> _figure;
        private bool Backpack { get { return PoseId==Pose.Idle || PoseId==Pose.Greet || PoseId==Pose.Heart; } }
        public LayeredPose Figure { get { return _figure.Value; } }

        private CampusAct(Pose pose,int duration,CampusArt art,int lift,Action<DrawingContext,double> paint,string line=null)
        {
            PoseId=pose; Duration=duration; Line=line;
            _art=art; _lift=lift; _paint=paint;
            _figure=new Lazy<LayeredPose>(()=>Backpack
                ? new LayeredPose(Outfit+"-"+pose,art.Image,CampusArt.Frame,art.Eyes,animateBody:PaintBackpack)
                : Fit(Outfit+"-"+pose,CampusArt.Frame,art,null));
        }

        private static readonly CampusAct[] Clips = {
            new CampusAct(Pose.Idle,     3900,CampusArt.Idle,      0,Ribbon),
            new CampusAct(Pose.Work,     4400,CampusArt.Work,      0,Notes),
            new CampusAct(Pose.Watch,    3100,CampusArt.Watch,     6,Clock),
            new CampusAct(Pose.Seedling, 3800,CampusArt.Seedling,  5,Sprout),
            new CampusAct(Pose.Grade,    2400,CampusArt.Grade,    20,Grade,"满分！这颗星星给你。"),
            new CampusAct(Pose.Soda,     2400,CampusArt.Soda,      7,Soda,"柠檬汽水，分你一口！"),
            new CampusAct(Pose.Badminton,2400,CampusArt.Badminton,10,Rally,"接好啦，轮到你了！"),
            new CampusAct(Pose.Taiyaki,  2400,CampusArt.Taiyaki,   9,Treat,"趁热吃，里面是红豆呀。"),
            new CampusAct(Pose.Greet,    2260,CampusArt.Idle,     12,WaveAccents),
            new CampusAct(Pose.Heart,    2400,CampusArt.Idle,     10,HeartAccents)
        };

        // The stationary card is frame zero, including the chain and bag charm.
        internal static readonly Lazy<ImageSource> Wardrobe=new Lazy<ImageSource>(delegate {
            var picture=new DrawingImage(FX.Art(dc=>Original(Pose.Idle).PaintBackpack(dc,0)));
            picture.Freeze();
            return picture;
        });

        internal static ICampusAction For(Pose pose)
        {
            return (ICampusAction)Original(pose) ?? Recess.Find(pose);
        }

        private static CampusAct Original(Pose pose)
        {
            foreach(var clip in Clips) if(clip.PoseId==pose) return clip;
            return null;
        }

        // Shared effects keep their own stage coordinates and timing.
        internal static LayeredPose Register(string key,Rect frame,Pose pose=Pose.Stand)
        {
            var clip=Original(pose);
            var art=clip!=null ? clip._art : pose==Pose.Rest ? CampusArt.Rest : CampusArt.Stand;
            return Fit(key,frame,art,clip);
        }

        private static LayeredPose Fit(string key,Rect frame,CampusArt art,CampusAct still)
        {
            double s=frame.Height/CampusArt.Height, x=frame.X+frame.Width/2, y=frame.Bottom-CampusArt.Bottom*s;
            var body=FX.Art(dc=>{
                dc.PushTransform(new MatrixTransform(s,0,0,s,x,y));
                dc.DrawImage(art.Image,art==CampusArt.Idle ? CampusArt.Canvas : CampusArt.Placement(art.Image));
                if(still!=null)
                {
                    if(still.Backpack) dc.PushTransform(art.Props);
                    still.Bracelet(dc,0);
                    if(still.Backpack) dc.Pop();
                }
                dc.Pop();
            });
            return new LayeredPose(key,art.Image,frame,new Point(x+art.Eyes.X*s,y+art.Eyes.Y*s),body);
        }

        // Eye anchors use stage coordinates, not the sprite's trimmed bounds.
        private static LayeredPose Cel(string key,double eyeX,double eyeY,double spaceBelow=0,
            Action<DrawingContext,double> behind=null)
        {
            var image=CampusArt.Load(key);
            var bounds=CampusArt.Placement(image);
            var eyes=new Point(eyeX,eyeY);
            var frame=CampusArt.Frame;
            frame.Y+=spaceBelow;
            if(behind==null)
                return new LayeredPose(key,image,frame,eyes,new ImageDrawing(image,bounds));
            return new LayeredPose(key,image,frame,eyes,animateBody:(dc,t)=>{
                behind(dc,t);
                dc.DrawImage(image,bounds);
            });
        }

        private double Progress(double age)
        {
            double p=age*1000/Duration;
            return PoseId==Pose.Idle || PoseId==Pose.Work ? p%1 : Clamp(p);
        }

        public Matrix Motion(double age)
        {
            double t=Progress(age);
            double lift=_lift*Bell(age/(PoseId==Pose.Greet?.31:.32));
            if(Backpack) lift+=3.3*Breath(age);
            if(PoseId==Pose.Greet) lift+=3.4*Bell((age-.6)/.32);
            if(PoseId==Pose.Heart) lift+=4*Bell((age-.87)/.29);
            if(PoseId==Pose.Taiyaki) lift+=4*Bell((t-.3)/.29);
            return new Matrix(1,0,0,1,0,-lift);
        }

        private static readonly Drawing Shade=FX.Art(dc=>{
            var fill=new RadialGradientBrush();
            fill.GradientStops.Add(new GradientStop(Color.FromArgb(77,129,60,39),0));
            fill.GradientStops.Add(new GradientStop(Color.FromArgb(48,162,82,52),.69));
            fill.GradientStops.Add(new GradientStop(Color.FromArgb(0,158,72,41),1));
            dc.DrawEllipse(fill,null,new Point(),1,.137);
        });

        public void Ground(DrawingContext dc,Matrix motion,Size size)
        {
            if(size.Height<=114) return; // The wardrobe card supplies its own shadow.
            double lift=-motion.OffsetY;
            FX.Put(dc,Shade,0,CampusArt.Foot,(PoseId==Pose.Work?215:Backpack?149:148)-lift*.96,0,1-lift/56);
        }

        public void Paint(DrawingContext dc,double age)
        {
            if(Backpack) { _paint(dc,age); return; }
            double t=Progress(age);
            Bracelet(dc,t);
            dc.PushTransform(_art.Props);
            _paint(dc,t);
            dc.Pop();
        }

        private const double Pi=Math.PI, Tau=2*Pi;
        private static double Clamp(double x) { return Math.Max(0,Math.Min(1,x)); }
        private static double Out(double x) { return 1-Math.Pow(1-Clamp(x),3); }
        private static double Bell(double x) { return x<=0 || x>=1 ? 0 : Math.Sin(Pi*x); }
        private static double Span(double x,double start,double end)
        { return LayeredPose.Ease(x/start)*LayeredPose.Ease((1-x)/(1-end)); }

        private static readonly Brush Warm=FX.ColorBrush("A9542E"), Gold=FX.ColorBrush("FFCB51"),
            Ivory=FX.ColorBrush("FFFCF2"), Lemon=FX.ColorBrush("FFF4A8"), Red=FX.ColorBrush("E85C46");

        private static double Ease(double u) { return LayeredPose.Ease(u); }
        private static double Fade(double u) { return Span(u,.15,.68); }
        private static Brush ColorOf(string hex) { return FX.ColorBrush(hex); }

        private static Brush Gradient(double x,double y,double x2,double y2,params string[] colors)
        {
            var brush=new LinearGradientBrush { MappingMode=BrushMappingMode.Absolute,
                StartPoint=new Point(x,y),EndPoint=new Point(x2,y2) };
            for(int i=0;i<colors.Length;i++)
                brush.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString("#"+colors[i]),(double)i/(colors.Length-1)));
            return brush;
        }

        private static void Outline(DrawingContext dc,string shape,Brush fill,Brush edge,double width=3)
        {
            Path(dc,shape,fill,Ivory,width+7);
            Path(dc,shape,fill,edge,width);
        }

        private static void Flicker(DrawingContext dc,double x,double y,double t,double r,double period,
            double phase=0,Drawing light=null)
        {
            double u=(t+phase)/period%1, pulse=Bell(u);
            FX.Put(dc,light??Spark,x+3*Math.Sin(Tau*u),y-6*pulse,r/20*Math.Pow(pulse,1.4),.52*u-.26,pulse);
        }

        private static void Arc(DrawingContext dc,double r,double start,double arc,Pen rim,Pen ink)
        {
            var shape=new StreamGeometry();
            using(var g=shape.Open())
            {
                g.BeginFigure(new Point(r*Math.Cos(start),r*Math.Sin(start)),false,false);
                g.ArcTo(new Point(r*Math.Cos(start+arc),r*Math.Sin(start+arc)),new Size(r,r),0,
                    false,SweepDirection.Clockwise,true,false);
            }
            shape.Freeze();
            dc.DrawGeometry(null,rim,shape);
            dc.DrawGeometry(null,ink,shape);
        }

        private static void Push(DrawingContext dc,double x,double y,double scale,double angle,double alpha)
        {
            double a=scale*Math.Cos(angle), b=scale*Math.Sin(angle);
            dc.PushTransform(new MatrixTransform(a,b,-b,a,x,y));
            dc.PushOpacity(Clamp(alpha));
        }
        private static void Pop(DrawingContext dc) { dc.Pop(); dc.Pop(); }
        private static void Dot(DrawingContext dc,double x,double y,double r,Brush fill,Brush stroke=null,double width=3,double height=0)
        { dc.DrawEllipse(fill,stroke==null?null:FX.Stroke(stroke,width),new Point(x,y),r,height>0?height:r); }
        private static void LineTo(DrawingContext dc,double x,double y,double x1,double y1,Brush brush,double width)
        { dc.DrawLine(FX.Stroke(brush,width),new Point(x,y),new Point(x1,y1)); }
        private static void Path(DrawingContext dc,string path,Brush fill,Brush stroke=null,double width=3)
        { dc.DrawGeometry(fill,stroke==null?null:FX.Stroke(stroke,width),Geometry.Parse(path)); }

        private static readonly Drawing Spark=FX.Art(dc=>{
            FX.Put(dc,FX.Glow,0,0,38,0,.5);
            Path(dc,"M0,-25 Q3,-4 19,0 Q3,4 0,25 Q-3,4 -19,0 Q-3,-4 0,-25Z",Gold,Ivory,3);
            Dot(dc,0,0,4,Ivory);
        });
        private static void ShineAt(DrawingContext dc,double x,double y,double r,double alpha,double angle=0)
        { FX.Put(dc,Spark,x,y,r/20,angle,alpha); }

        private static Geometry Star(double radius)
        {
            var shape=new StreamGeometry();
            using(var g=shape.Open())
                for(int i=0;i<10;i++)
                {
                    double r=radius*(i%2==0?1:.52);
                    var p=new Point(Math.Sin(i*Pi/5)*r,-Math.Cos(i*Pi/5)*r);
                    if(i==0) g.BeginFigure(p,true,true); else g.LineTo(p,true,true);
                }
            shape.Freeze();
            return shape;
        }
        private static readonly Drawing Charm=FX.Art(dc=>{
            var g=Star(27);
            dc.DrawGeometry(Gold,FX.Stroke(Ivory,11),g);
            dc.DrawGeometry(Gold,FX.Stroke(Warm,3.2),g);
            Path(dc,"M-14 -5L-6 -7L-2 -15",null,Ivory,4);
        });

        private static void Rays(DrawingContext dc,double x,double y,double angle,double n,Brush color)
        {
            if(n<=0 || n>=1) return;
            for(int k=-1;k<=1;k++)
            {
                double a=angle+k*.51,d=15+Out(n)*27,e=d+(k==0?47:33)*Bell(n);
                var dir=new Vector(Math.Cos(a),Math.Sin(a));
                var p=new Point(x,y);
                dc.DrawLine(FX.Stroke(Ivory,13*Bell(n)),p+d*dir,p+e*dir);
                dc.DrawLine(FX.Stroke(color,7*Bell(n)),p+d*dir,p+e*dir);
            }
        }
    }
}
