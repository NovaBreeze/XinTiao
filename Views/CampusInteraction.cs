using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal sealed partial class CampusAct
    {
        // All registration values are in the approved sheets' original pixels.
        // The same uniform transform fits the drawing, wrist and interactive props.
        internal sealed partial class Reaction
        {
            private static readonly Dictionary<InteractionKind,Reaction> ClipsByKind=CreateReactions();

            private static Dictionary<InteractionKind,Reaction> CreateReactions()
            {
                var clips=new[] {
                    // Eye anchor, prop registration, then wrist in prop coordinates.
                    new Reaction(InteractionKind.Pat,-4.5,418.5,CampusArt.Stage(0.90751,0.89383,-311.27547,56.803),420,617,"唔，再摸两下嘛。"),
                    new Reaction(InteractionKind.Cheek,-0.9,423,CampusArt.Stage(0.88902,0.886,-715.63489,59.15609),930,606,"咦，这里有颗小桃子？"),
                    new Reaction(InteractionKind.Near,3.4,411.5,CampusArt.Stage(0.87657,0.8743,-1180.81734,69.21241),0,0,"我听着呢，悄悄说。"),
                    new Reaction(InteractionKind.Hold,-3.6,425.2,CampusArt.Stage(0.91635,0.92059,-243.71595,44.8726),304,638,"小熊也分你抱一会儿。"),
                    new Reaction(InteractionKind.Typing,0.9,436.7,CampusArt.Stage(0.9204,0.91106,-728.96823,36.67445),918,660,"你敲一下，我弹一下。"),
                    new Reaction(InteractionKind.Away,0.8,544.5,CampusArt.Stage(0.75857,0.75959,-290.50765,44.0727),532,990,"我听会儿歌，等你回来。"),
                    new Reaction(InteractionKind.Back,4.9,424.6,CampusArt.Stage(0.55131,0.56561,-261.87295,48.10951),725,988,"回来啦！这首歌分你听。"),
                    new Reaction(InteractionKind.Chase,3.9,421.6,CampusArt.Stage(0.775,0.7719,-300.7,55.6688),480,751,"它会停在哪儿呢？"),
                    new Reaction(InteractionKind.Bloom,-1.6,425.5,CampusArt.Stage(0.78141,0.78091,-814.23419,50.15105),1134,781,"一打开，春天就跑出来啦！"),
                    new Reaction(InteractionKind.Charge,9.9,421.5,CampusArt.Stage(0.92366,0.91784,-1217.63614,51.52501),1485,539,"充满啦，给你颁个奖！")
                };
                var result=new Dictionary<InteractionKind,Reaction>();
                foreach(var clip in clips) result.Add(clip._kind,clip);
                return result;
            }

            internal static Reaction For(InteractionKind kind) { return ClipsByKind[kind]; }
            private readonly InteractionKind _kind;
            private readonly Lazy<LayeredPose> _figure;
            private readonly Point _wrist;
            private readonly Matrix _stage, _inverse;
            internal readonly MatrixTransform Transform;
            internal readonly string Line;
            internal LayeredPose Figure { get { return _figure.Value; } }

            private Reaction(InteractionKind kind,double eyeX,double eyeY,MatrixTransform transform,
                int wristX,int wristY,string line)
            {
                _kind=kind;
                Line=line;
                _wrist=new Point(wristX,wristY);
                _figure=new Lazy<LayeredPose>(()=>Cel(Outfit+"-"+kind,eyeX,eyeY));
                Transform=transform;
                // FollowGarden supplies points in the original 432 x 388 interaction stage.
                double s=305/CampusArt.Height;
                var m=Transform.Matrix;
                m.Scale(s,s);
                m.Translate(216,358-CampusArt.Bottom*s);
                _stage=m;
                m.Invert();
                _inverse=m;
            }

            internal Point ToStage(Point p) { return _stage.Transform(p); }
            internal Point FromStage(Point p) { return _inverse.Transform(p); }

            internal void Ground(DrawingContext dc,double lift)
            {
                double width=_kind==InteractionKind.Away?1.48:_kind==InteractionKind.Typing?1.24:1;
                dc.PushTransform(new ScaleTransform(width,1));
                FX.Put(dc,Shade,0,CampusArt.Foot,149-.96*lift,0,1-lift/66);
                dc.Pop();
            }

            internal void Bracelet(DrawingContext dc,double t)
            {
                if (_wrist.X==0) return;
                double s=1/Transform.Matrix.M11;
                Flicker(dc,_wrist.X,_wrist.Y,t,12*s,1.54,.17);
                Flicker(dc,_wrist.X-16*s,_wrist.Y+4*s,t,8*s,1.54,-.19);
            }

            internal static double Lift(InteractionKind kind,double age,double duration,double sinceStroke)
            {
                if (kind==InteractionKind.Typing || kind==InteractionKind.Away) return 0;
                if (kind==InteractionKind.Pat) return 2.1*Bell(sinceStroke/.83);
                return 2.3*Bell(age/.59)+1.1*Bell(age/duration);
            }

            private static class Ink
            {
                internal static readonly Brush Rose=ColorOf("FF918B"), Sky=ColorOf("82D7EE"),
                    Aqua=ColorOf("57BFD3"), Brown=ColorOf("823F32");
            }
        }
    }

    internal sealed partial class InteractionAct
    {
        public void Ground(DrawingContext dc,Matrix motion,Size size)
        {
            if (_campus!=null && !Finished) _campus.Ground(dc,-motion.OffsetY);
        }

        private Matrix CampusMotion(double t)
        {
            double lift=CampusAct.Reaction.Lift(Kind,t,Duration*.001,t-Latest(t).At);
            return new Matrix(1,0,0,1,0,-lift);
        }

        // Keep live rhythms on the existing input clock. A new key or stroke
        // extends the reaction, while resting music can loop indefinitely.
        private void PaintCampus(DrawingContext dc,double age)
        {
            double duration=Duration*.001,t=age,end=duration;
            if (!Preview || Collecting)
            {
                if (Kind==InteractionKind.Away) t%=duration;
                else if (Typing || Kind==InteractionKind.Pat) end=Latest(t).At+duration;
                else if (GardenPointer && _lastMove>=0) end=_lastMove+TailMilliseconds*.001;
            }
            double fade=LayeredPose.Ease(t/(duration*.039))*LayeredPose.Ease((end-t)/(duration*.056));
            if (fade<=0) return;
            dc.PushTransform(_campus.Transform);
            dc.PushOpacity(fade);
            switch (Kind)
            {
                case InteractionKind.Pat:
                    foreach (var beat in _beats) _campus.Paw(dc,t-beat.At,beat.Index);
                    break;
                case InteractionKind.Cheek: _campus.Peach(dc,t); break;
                case InteractionKind.Near: _campus.Listen(dc,t); break;
                case InteractionKind.Hold: _campus.Bear(dc,t); break;
                case InteractionKind.Typing:
                    foreach (var beat in _beats) _campus.Piano(dc,t-beat.At,beat.Index,Preview);
                    if (Preview) _campus.Fanfare(dc,t);
                    break;
                case InteractionKind.Away: _campus.Headphones(dc,t); break;
                case InteractionKind.Back: _campus.Welcome(dc,t); break;
                case InteractionKind.Chase:
                    _campus.Butterfly(dc,t,_campus.FromStage(ButterflyAt(t)),Settled(t),LandingAge(t),_lastMove>=0);
                    break;
                case InteractionKind.Bloom:
                    _campus.Envelope(dc,t);
                    foreach(var p in _flowers) _campus.Scatter(dc,_campus.FromStage(p.Position),t-p.At,p.Index);
                    break;
                case InteractionKind.Charge:
                    _campus.Medal(dc,t);
                    break;
            }
            _campus.Bracelet(dc,t);
            dc.Pop();
            dc.Pop();
        }
    }
}
