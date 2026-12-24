using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal sealed partial class CampusAct
    {
        // Illustrations are separate from poses used to replay older journal entries.
        internal static class Portraits
        {
            internal static readonly BitmapSource Menu = CampusArt.Load("JK-Menu");
            internal static readonly BitmapSource Found = CampusArt.Load("JK-Found");
            internal static readonly BitmapSource Searching = CampusArt.Load("JK-Searching");
            internal static readonly BitmapSource Purse = CampusArt.Load("JK-Purse");
        }

        internal sealed partial class Recess : ICampusAction
        {
            private readonly MatrixTransform _stage;
            internal readonly Pose PoseId;
            public string Line { get; private set; }
            public int Duration { get; private set; }
            public LayeredPose Figure { get { return _figure.Value; } }
            private readonly Lazy<LayeredPose> _figure;
            private readonly Action<DrawingContext,double> _paint;
            private readonly double _lift;
            private readonly Point _wrist;

            private Recess(Pose pose,string line,int duration,double lift,double eyeX,double eyeY,Point wrist,
                MatrixTransform stage,Action<DrawingContext,double> paint,Action<DrawingContext,double> behind=null)
            {
                PoseId=pose; Line=line; Duration=duration; _lift=lift; _wrist=wrist;
                _stage=stage;
                _paint=paint;
                Action<DrawingContext,double> background=null;
                if(behind!=null) background=(dc,t)=>{
                    dc.PushTransform(_stage);
                    behind(dc,t);
                    dc.Pop();
                };
                _figure=new Lazy<LayeredPose>(()=>Cel(Outfit+"-"+pose,eyeX,eyeY,behind:background));
            }

            private static readonly Recess Paper = new Recess(Pose.PaperPlane,"接好，里面藏着一句悄悄话。",2650,5.2,
                18.3,423.4,new Point(434.7,671.8),CampusArt.Stage(1.04118,0.9751,-374.37059,20.77419),null,Plane);
            private static readonly Recess Gum = new Recess(Pose.BubbleGum,"噗！你也闻到草莓味了吗？",2450,3.7,
                0,428.2,new Point(423,650.2),CampusArt.Stage(1.05988,0.96988,-381.55689,25.39052),Bubbles);
            private static readonly Recess Chalkboard = new Recess(Pose.ChalkCat,"猜猜我画的是谁？",2720,5.4,
                2.5,420.4,new Point(501.3,564.7),CampusArt.Stage(1.02907,0.97448,-370.78488,24.99016),Chalk);
            private static readonly Recess Leader = new Recess(Pose.WalkReply,"走吧，一起去散散步！",2500,6,
                0,432.2,new Point(466.8,622.56),CampusArt.Stage(1.00283,0.99871,-361.00567,13.65507),Walk);
            private static readonly Recess Lookout = new Recess(Pose.KiteReply,"看见啦，风筝飞得好高！",2300,3.2,
                16.1,416.5,new Point(463.428,613.728),CampusArt.Stage(1.01143,1.00793,-364.12571,11.9968),Kite);
            private static readonly Recess Kitten = new Recess(Pose.WakeReply,"嗯？醒啦，我在听呢！",2300,2.2,
                -13.9,534.8,new Point(427.64,772.97),CampusArt.Stage(0.96986,0.98164,-349.27123,16.30839),Awake);

            private static readonly Recess[] All={Paper,Gum,Chalkboard,Leader,Lookout,Kitten};

            internal static Recess Find(Pose pose)
            {
                foreach(var clip in All) if(clip.PoseId==pose) return clip;
                return null;
            }

            internal static Recess Reply(DailyAction action)
            {
                switch(action)
                {
                    case DailyAction.Stretch: return Leader;
                    case DailyAction.EyeRest: return Lookout;
                    case DailyAction.Nap: return Kitten;
                    default: return null;
                }
            }

            public Matrix Motion(double age)
            {
                double b=Bell(age/.48), lift=_lift*b*b;
                if(PoseId==Pose.BubbleGum)
                {
                    double pop=Bell((age-1.51)/.32);
                    lift+=3.3*pop*pop;
                }
                return new Matrix(1,0,0,1,0,-lift);
            }

            public void Ground(DrawingContext dc,Matrix motion,Size size)
            {
                double width=145*((PoseId==Pose.WakeReply?1.44:1.02)+motion.OffsetY*.008);
                FX.Put(dc,Shade,0,CampusArt.Foot,width);
            }

            public void Paint(DrawingContext dc,double age)
            {
                dc.PushTransform(_stage);
                if(PoseId==Pose.WalkReply)
                    FX.Put(dc,Charms,_wrist.X,_wrist.Y,1,-.2+.23*Math.Sin(8*age)*Math.Exp(-age));
                Flash(dc,_wrist.X-4,_wrist.Y+12,8,age,.11,SilverLight);
                Flash(dc,_wrist.X+5,_wrist.Y+17,8.5,age,1.11,SilverLight);
                if(_paint!=null) _paint(dc,age);
                dc.Pop();
            }
        }
    }
}
