using System;
using System.Windows;
using System.Windows.Media;
using Drift = XinTiao.RewardAct.GiftMotion.Drift;
using FX = XinTiao.TapEffects;

namespace XinTiao
{
    internal sealed partial class CampusAct
    {
        internal sealed partial class Harvest : IPoseEffect, IGroundEffect
        {
            // One immutable cel per chapter. The art number belongs to the
            // collection, independent of salary level or the order of journal entries.
            private enum Scene { Tray, Lens, Picnic, Map, Blanket, Stamp, Magic, Album }
            private sealed class Illustration
            {
                internal readonly Scene Kind;
                internal readonly MatrixTransform Transform;
                internal readonly Point Wrist;
                internal readonly Lazy<LayeredPose> Figure;
                internal readonly int LastArt;
                internal Illustration(Scene scene,int lastArt,double eyeX,double eyeY,
                    MatrixTransform transform,int wristX,int wristY)
                {
                    Kind=scene;
                    LastArt=lastArt;
                    Wrist=new Point(wristX,wristY);
                    Transform=transform;
                    Figure=new Lazy<LayeredPose>(()=>Cel(Outfit+"-Harvest-"+scene,eyeX,eyeY));
                }
            }

            private static readonly Illustration[] Chapters=CreateChapters();
            private static Illustration[] CreateChapters()
            {
                return new[] {
                    new Illustration(Scene.Tray,    9,74.5,423.3,CampusArt.Stage(1.01556,1.00656,-292.09551,61.31299), 434,549),
                    new Illustration(Scene.Lens,   18,-59.8,426.6,CampusArt.Stage(0.9981,1.00299,-895.23131,63.9785), 959,509),
                    new Illustration(Scene.Picnic, 27,-66.3,496.9,CampusArt.Stage(1.01289,0.96712,-1428.62867,59.1096),1471,679),
                    new Illustration(Scene.Map,    36,-61.1,418.6,CampusArt.Stage(1.02042,0.96084,-421.33863,87.54878), 469,589),
                    new Illustration(Scene.Blanket,45,66.6,487.5,CampusArt.Stage(1.02184,0.93144,-832.57283,91.01306), 978,636),
                    new Illustration(Scene.Stamp,  54,93,432,CampusArt.Stage(0.957,0.957,-1284.09,72.195),1515,589),
                    new Illustration(Scene.Magic,  70,100.3,431.7,CampusArt.Stage(0.85942,0.84228,-318.32509,69.93902), 641,659),
                    new Illustration(Scene.Album,  79,71.3,423.1,CampusArt.Stage(0.85203,0.82979,-883.8251,79.59357),1302,704)
                };
            }

            private readonly Illustration _scene;
            private readonly RewardAct.GiftMotion _style;
            private readonly ImageSource _image;
            private readonly Rect _icon;
            internal LayeredPose Figure { get { return _scene.Figure.Value; } }
            private bool Seated { get { return _scene.Kind==Scene.Picnic || _scene.Kind==Scene.Blanket; } }

            internal static Harvest For(RewardAct reward)
            {
                int art;
                if(reward.Style==null || !int.TryParse(reward.Art,out art) || art<1) return null;
                foreach(var chapter in Chapters)
                    if(art<=chapter.LastArt) return new Harvest(chapter,reward);
                return null;
            }

            private Harvest(Illustration scene,RewardAct reward)
            {
                _scene=scene;
                _style=reward.Style;
                _image=reward.Artwork;
                double k=100/Math.Max(_image.Width,_image.Height);
                double x=_image.Width*k, y=_image.Height*k;
                _icon=new Rect(-x,-y,2*x,2*y);
            }

            public Matrix Motion(double age)
            {
                if(Seated) return Matrix.Identity;
                double lift=2.5*Bell(age/.59)+1.3*Bell(age/(_scene.Kind==Scene.Album?6:4));
                return new Matrix(1,0,0,1,0,-lift);
            }

            public void Ground(DrawingContext dc,Matrix motion,Size size)
            {
                double lift=-motion.OffsetY;
                if(Seated) dc.PushTransform(new ScaleTransform(1.67,1));
                FX.Put(dc,Shade,0,CampusArt.Foot,149-.96*lift,0,1-lift/66);
                if(Seated) dc.Pop();
            }

            public void Paint(DrawingContext dc,double age)
            {
                dc.PushTransform(_scene.Transform);
                switch(_scene.Kind)
                {
                    case Scene.Tray: Breakfast(dc,age); break;
                    case Scene.Lens: Inspect(dc,age); break;
                    case Scene.Picnic: Picnic(dc,age); break;
                    case Scene.Map: Route(dc,age); break;
                    case Scene.Blanket: Dream(dc,age); break;
                    case Scene.Stamp: Seal(dc,age); break;
                    case Scene.Magic: Magic(dc,age); break;
                    case Scene.Album: Seasons(dc,age); break;
                }
                double s=1/_scene.Transform.Matrix.M11;
                Point w=_scene.Wrist;
                Flicker(dc,w.X,w.Y,age,11*s,1.66,.3);
                Flicker(dc,w.X-13*s,w.Y+3*s,age,8*s,1.66,.012);
                dc.Pop();
            }

            // The sticker and its accents move together. The person's hand and
            // fingers remain part of the original illustration throughout.
            private void Prize(DrawingContext dc,double t,double x,double y,double size,
                double angle=0,double alpha=1,double drift=1)
            {
                if(size<=.01 || alpha<=.001) return;
                double u=Tau*t,h=0,scale=1,tilt=0;
                switch(_style.Movement)
                {
                    case Drift.Hop: h=-19*Bell((t%1.31)/.55); break;
                    case Drift.Beat: scale+=.057*Bell((t%1.05)/.38); break;
                    case Drift.Wobble: tilt=.117*Math.Sin(1.5*u); break;
                    case Drift.Sway: tilt=.117*Math.Sin(.63*u); break;
                    case Drift.Float: h=-12*Math.Sin(u*.56); break;
                    case Drift.Tick: tilt=.07*Math.Tanh(6*Math.Sin(u)); break;
                    case Drift.Fly: h=11*Math.Cos(u*.9); tilt=.074*Math.Sin(u*.85); break;
                    case Drift.Bob: h=-7*Math.Sin(.98*u); break;
                    case Drift.Peek: h=-14*Bell((t%1.85)/1.24); break;
                }
                Push(dc,x,y+h*drift,size/200*(1+(scale-1)*drift),angle+tilt*drift,alpha);
                FX.Put(dc,FX.Glow,0,0,148,0,.43);
                dc.DrawImage(_image,_icon);
                if(t>.22) Accents(dc,t-.22);
                Pop(dc);
            }
        }
    }
}
