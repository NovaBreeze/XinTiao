using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace XinTiao
{
    internal enum InteractionKind { Pat, Cheek, Near, Hold, Typing, Away, Back, Chase, Bloom, Charge }

    // Coordinates use the approved 432 x 388 stage. Align the shoe line and
    // the keyboard to the same cel so no joint or facial feature needs a warp.
    internal sealed partial class InteractionAct : ITimedCut, IGroundEffect
    {
        private static readonly Dictionary<string,LayeredPose> Poses = new Dictionary<string,LayeredPose>();
        private static readonly double[] Pats = { 0, .83, 1.62 };
        private static readonly double[] TypingDemo = {
            0,.23,.47,.71,1.01,1.19,1.36,1.57,1.85,2.08,2.27,2.5,3.21,3.44,3.68,3.96
        };
        private readonly bool _white;
        private readonly CampusAct.Reaction _campus;
        private readonly List<Beat> _beats = new List<Beat>();
        private int _sequence;
        internal readonly InteractionKind Kind;
        internal readonly bool Preview, Collecting;
        private readonly int _side;
        internal bool Typing { get { return Kind==InteractionKind.Typing; } }
        internal readonly LayeredPose Figure;
        internal bool Finished;
        internal int Duration
        {
            get
            {
                switch (Kind)
                {
                    case InteractionKind.Cheek: return 2150;
                    case InteractionKind.Near: return 2240;
                    case InteractionKind.Hold: return 2620;
                    case InteractionKind.Typing: return Preview ? 5500 : 1550;
                    case InteractionKind.Away: return 4800; // Live rest keeps looping after its caption fades.
                    case InteractionKind.Back: return 3750;
                    case InteractionKind.Chase: return 5000;
                    case InteractionKind.Bloom: return 4000;
                    case InteractionKind.Charge: return 3180;
                    case InteractionKind.Pat: return Collecting ? PatCharge.RestMilliseconds : Preview ? 3400 : 2060;
                    default: return Preview ? 3400 : 2060;
                }
            }
        }
        internal string Line
        {
            get
            {
                if (_campus!=null) return Collecting ? "唔，好舒服呀。" : _campus.Line;
                switch (Kind)
                {
                    case InteractionKind.Cheek: return _white ? "脸都红啦……" : "哼，偷袭我！";
                    case InteractionKind.Near: return _white ? "你来啦。" : "嗨，看到你啦！";
                    case InteractionKind.Hold: return _white ? "嗯？怎么啦？" : "要抱抱！";
                    case InteractionKind.Typing: return _white ? "把今天写成一封信。" : "哒哒哒，跟上啦！";
                    case InteractionKind.Away: return _white ? "泡杯茶，等你。" : "我就眯一下……";
                    case InteractionKind.Back: return _white ? "给你，温度刚好。" : "呀，你回来啦！";
                    case InteractionKind.Chase: return _white ? "来闻闻花香吧。" : "小蝴蝶，等等我！";
                    case InteractionKind.Bloom: return _white ? "呼，接住花瓣呀。" : "送你一场花雨！";
                    case InteractionKind.Charge: return _white?"为你点亮啦。":"喜欢满出来啦！";
                    default: return _white ? "让我再靠一会儿。" : "嘿嘿，再摸一下嘛！";
                }
            }
        }

        private struct Beat
        {
            public double At, X;
            public int Index;
        }

        internal static LayeredPose PoseFor(string outfit, InteractionKind kind)
        {
            if (outfit==CampusAct.Outfit) return CampusAct.Reaction.For(kind).Figure;
            string key = outfit + "-" + kind;
            LayeredPose figure;
            if (Poses.TryGetValue(key,out figure)) return figure;
            bool white = outfit == "White";
            var image = PoseArt.Load(key,"Interaction");
            Rect box;
            Point eyes;
            if (kind==InteractionKind.Chase)
            {
                box = white ? Frame(1035,1520,513,1495,300.0/1490) : Frame(1050,1498,501,1463,292.0/1444);
                eyes = white ? new Point(232,158) : new Point(228,163);
            }
            else if (kind==InteractionKind.Bloom)
            {
                box = white ? Frame(1035,1520,519,1501,300.0/1496) : Frame(1035,1520,507,1495,300.0/1490);
                eyes = white ? new Point(209,165) : new Point(214,161);
            }
            else if (kind==InteractionKind.Charge)
            {
                box = white ? Frame(1035,1520,518,1499,293.0/1493) : Frame(1035,1520,475,1484,293.0/1474);
                eyes = white ? new Point(216,171) : new Point(231,161);
            }
            else if (kind==InteractionKind.Away)
            {
                box = white ? Frame(1254,1254,609,1227,260.0/1213) : Frame(1254,1254,587,1240,257.0/1214);
                eyes = white ? new Point(230,209) : new Point(207,210);
            }
            else if (kind==InteractionKind.Back)
            {
                box = white ? Frame(1254,1254,617,1227,260.0/1213) : Frame(1254,1254,591,1237,258.0/1218);
                eyes = white ? new Point(226,199) : new Point(206,198);
            }
            else if (kind==InteractionKind.Cheek)
            {
                box = white ? Frame(1038,1516,501,1482,300.0/1473) : Frame(1035,1520,518,1489,300.0/1478);
                eyes = white ? new Point(217,172) : new Point(214,165);
            }
            else if (kind==InteractionKind.Near)
            {
                box = white ? Frame(1035,1520,518,1498,300.0/1490) : Frame(1035,1520,525,1493,300.0/1481);
                eyes = white ? new Point(210,155) : new Point(215,164);
            }
            else if (kind==InteractionKind.Hold)
            {
                box = white ? Frame(1035,1520,518,1483,300.0/1474) : Frame(1035,1520,519,1494,300.0/1481);
                eyes = white ? new Point(211,156) : new Point(216,166);
            }
            else if (kind==InteractionKind.Typing && white)
            {
                box = Frame(1254,1254,590,1217,252.0/1186);
                eyes = new Point(226,218);
            }
            else if (kind==InteractionKind.Typing)
            {
                box = Frame(1184,1328,592,1319,265.0/1310);
                eyes = new Point(216,198);
            }
            else if (white)
            {
                box = Frame(1035,1520,522,1497,301.0/1487);
                eyes = new Point(222,163);
            }
            else
            {
                box = Frame(1035,1520,488,1486,301.0/1473);
                eyes = new Point(221,154);
            }
            figure = new LayeredPose(key,image,new Rect(93,53,246,305),eyes,new ImageDrawing(image,box));
            Poses.Add(key,figure);
            return figure;
        }

        private static Rect Frame(double width,double height,double center,double foot,double scale)
        {
            return new Rect(216-center*scale,354-foot*scale,width*scale,height*scale);
        }

        internal InteractionAct(string outfit,InteractionKind kind,bool preview,int side,bool collecting=false)
        {
            Kind = kind;
            Preview = preview;
            Collecting=collecting;
            _white = outfit == "White";
            if (outfit==CampusAct.Outfit) _campus=CampusAct.Reaction.For(kind);
            _side = side==0 ? (_white ? 1 : -1) : Math.Sign(side);
            Figure = PoseFor(outfit,kind);
            if (kind==InteractionKind.Chase) _flight=new List<TrailPoint>();
            if (kind==InteractionKind.Bloom) _flowers=new List<TrailPoint>();
            if (collecting || !preview || !(Typing || kind==InteractionKind.Pat)) return;
            var pattern = Typing ? TypingDemo : Pats;
            for (int i=0;i<pattern.Length;i++)
                AddBeat(pattern[i],Typing || i==0 ? 0 : i==1 ? 28 : -18);
        }

        // Live beats use the figure's own monotonic clock. Never restart the
        // pose on each stroke. Only keep the particles that are still visible.
        internal bool AddBeat(double time,double x)
        {
            if (!Preview || Collecting)
                while (_beats.Count>0 && time-_beats[0].At>1.85) _beats.RemoveAt(0);
            int i = _sequence;
            _sequence = Typing ? (i+1)%(_campus==null ? 12 : CampusAct.Reaction.KeyCount) : i+1;
            _beats.Add(new Beat { At=time, X=x, Index=i });
            return Typing && _white && i==11;
        }

        private Beat Latest(double time)
        {
            for (int i=_beats.Count-1;i>=0;i--)
                if (_beats[i].At<=time) return _beats[i];
            return new Beat { At=-5 };
        }

        public bool VisibleAt(double time) { return !Finished; }

        private static double Bump(double age,double length)
        {
            if (age<0 || age>=length) return 0;
            double s = Math.Sin(Math.PI*age/length);
            return s*s;
        }

        public Matrix Motion(double time)
        {
            if (Finished) return Matrix.Identity;
            if (Collecting)
            {
                double age=time-Latest(time).At;
                double dip=3*Bump(age,.20)-1.2*Bump(age-.15,.25);
                return new Matrix(1,0,0,1,0,dip*Figure.Bounds.Height/228);
            }
            if (_campus!=null) return CampusMotion(time);
            if (GardenPointer || Kind==InteractionKind.Charge) return GardenMotion(time);
            if (Kind==InteractionKind.Away || Kind==InteractionKind.Back)
            {
                bool rest=Kind==InteractionKind.Away;
                double breath=Math.Sin(time*2*Math.PI/4.8+(_white?.7:0))*(rest?1.28:.8);
                double settle=rest?2.15*Bump(time,.47):-(_white?3.1:6.2)*Bump(time,_white?.52:.42);
                if (!rest || Preview) settle+=1.4*Ease(1+(time-Duration*.001)/.135);
                return new Matrix(1,0,0,1,0,settle-breath);
            }
            if (Kind!=InteractionKind.Pat && !Typing)
            {
                double kick=Bump(time,.405);
                double height=Kind==InteractionKind.Cheek?3.2:!_white?5.5:Kind==InteractionKind.Hold?2.4:2.6;
                return new Matrix(1,0,0,1,Kind==InteractionKind.Cheek?-_side*3.7*kick:0,
                    -height*kick-.72*Math.Sin(2*time+(_white?.65:0)));
            }
            var beat = Latest(time);
            double elapsed = time-beat.At;
            double nuzzle = Typing ? 0 : Bump(elapsed,.44);
            double dx = nuzzle*(beat.X*.04+(beat.Index%2==0 ? 1.4 : -1.4));
            double lift = Bump(time,.44)*(Typing ? 2 : 5.4) + nuzzle*1.7
                + .83*Math.Sin(1.96*time+(_white ? .66 : 0));
            if (Typing && elapsed>=0 && elapsed<.18) lift -= .74*Math.Sin(Math.PI*elapsed/.18);
            return new Matrix(1,0,0,1,dx,-lift);
        }

        public void Paint(DrawingContext dc,double time)
        {
            if (Finished) return;
            if (_campus!=null) { PaintCampus(dc,time); return; }
            switch (Kind)
            {
                case InteractionKind.Chase: DrawChase(dc,time); return;
                case InteractionKind.Bloom: DrawBloom(dc,time); return;
                case InteractionKind.Charge: DrawCharge(dc,time); return;
                case InteractionKind.Cheek: Cheek(dc,time); return;
                case InteractionKind.Near: Near(dc,time); return;
                case InteractionKind.Hold: Hold(dc,time); return;
                case InteractionKind.Away:
                case InteractionKind.Back: PaintAbsence(dc,time); return;
            }
            if (Typing && _white) Letter(dc,Latest(time),time);
            foreach (var beat in _beats)
            {
                double age = time-beat.At;
                if (age<0 || age>1.82) continue;
                if (Typing) Strike(dc,beat.Index,age);
                else Caress(dc,beat,age);
            }
        }
    }
}
