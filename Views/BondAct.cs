using System;
using System.Windows;
using System.Windows.Media;

namespace XinTiao
{
    // The dresses use the original 432 x 388 stage. JK uses its own full-body
    // coordinates for both the hand-drawn props and the overlay animations.
    internal sealed partial class BondAct : ITimedCut, IGroundEffect
    {
        internal sealed class Entry
        {
            internal readonly string Name, Line, Reply, Key;
            private readonly Rect _frame;
            private LayeredPose _pose;
            internal readonly CampusAct.BondScene Campus;
            internal ImageSource Portrait { get { return Campus==null ? (ImageSource)Figure.Art : Campus.Portrait; } }

            internal Entry(CampusAct.BondScene campus,string name,string line,string reply)
            {
                Campus=campus;
                Key=campus.Key;
                Name=name; Line=line; Reply=reply;
            }

            internal Entry(string key,string name,string line,string reply,int center,int foot,int height,int width=1035,int full=1520)
            {
                Key=key; Name=name; Line=line; Reply=reply;
                bool moon=key=="white-moon";
                double s=(moon?276.0:292.0)/height;
                _frame=new Rect(216-center*s,(moon?341:354)-foot*s,width*s,full*s);
            }

            internal LayeredPose Figure
            {
                get
                {
                    if (_pose==null)
                    {
                        if (Campus!=null) return _pose=Campus.Figure;
                        var art=PoseArt.Load(Key,"Bond");
                        _pose=new LayeredPose(Key,art,new Rect(93,53,246,305),new Point(216,165),new ImageDrawing(art,_frame));
                    }
                    return _pose;
                }
            }
        }

        private static readonly Entry[] Book={
            new Entry("red-bell","摇铃问好","叮铃，认识你啦！","听见你啦！",511,1493,1483),
            new Entry("white-mail","雏菊来信","有封信，给你的。","信里藏着一朵花。",499,1483,1474),
            new Entry("red-cake","草莓切片","第一口留给你！","草莓也给你！",485,1495,1491),
            new Entry("white-cookie","月牙饼干","月亮缺了一小口。","另一半归你啦。",514,1492,1486),
            new Entry("red-camera","拍张合照","看这里，笑一个！","洗好啦，收好哦。",506,1494,1488),
            new Entry("white-paint","画一道虹","想要什么颜色？","那就全都给你！",516,1496,1492),
            new Entry("red-music","为你弹唱","写了首歌给你。","这句一起唱吧。",476,1482,1471),
            new Entry("white-box","天鹅八音盒","替我拧一下发条？","小天鹅醒啦！",516,1499,1494),
            new Entry("red-spark","心形烟花","我们许个愿吧！","愿望替你收好啦。",510,1492,1488,1038,1516),
            new Entry("white-moon","月牙秋千","坐上来，看星星。","流星，快看！",616,1250,1241,1254,1254)
        };
        internal const int Duration=5000;
        private static readonly Entry[] CampusBook={
            new Entry(CampusAct.BondScene.Pinwheel,"早安风车","早呀，送你一阵风。","再吹一下，它转得好快！"),
            new Entry(CampusAct.BondScene.IcePop,"一人一半","刚好掰开了，这半给你。","碰个棒冰，夏天快乐！"),
            new Entry(CampusAct.BondScene.Cups,"纸杯暗号","喂，听得见吗？","两短一长，暗号对啦！"),
            new Entry(CampusAct.BondScene.Umbrella,"同撑一把伞","往我这边靠靠，别淋湿啦。","咦，伞下又挤进来一位！"),
            new Entry(CampusAct.BondScene.Train,"星光列车","两张票，一起回家吧。","你看，每一站都是我们呀。")
        };
        internal static Entry For(string outfit,int level)
        {
            return outfit==CampusAct.Outfit ? CampusBook[level] : Book[2*level+(outfit=="White"?1:0)];
        }
        internal readonly int Level;
        internal readonly Entry Scene;
        internal readonly bool Replied;
        internal string IdleLine
        {
            get
            {
                // During passive playback there is no prompt to respond.
                if (Scene.Campus==CampusAct.BondScene.Cups) return "两短一长，我们的暗号。";
                switch (_index)
                {
                    case 4: return "把今天也拍下来啦。";
                    case 5: return "给你画一道彩虹。";
                    case 7: return "小天鹅跳起舞啦。";
                    default: return Scene.Line;
                }
            }
        }
        private readonly int _index;
        internal bool Finished;
        internal BondAct(string outfit,int level,bool reply)
        {
            Level=level;
            Scene=For(outfit,level);
            _index=Scene.Campus!=null ? -1 : 2*level+(outfit=="White"?1:0);
            Replied=reply;
        }

        public bool VisibleAt(double age) { return !Finished; }
        public void Ground(DrawingContext dc,Matrix motion,Size size)
        {
            if (!Finished && Scene.Campus!=null) Scene.Campus.Ground(dc,-motion.OffsetY);
        }

        public Matrix Motion(double age)
        {
            if (Finished) return Matrix.Identity;
            if (Scene.Campus!=null) return Scene.Campus.Motion(age);
            double wave=age*2*Math.PI/5, kick=Math.Sin(Math.PI*Clamp((age-.08)/.87));
            double lift=_index==9?6*Math.Sin(wave):1.1*(1-Math.Cos(wave))+3.5*kick*kick;
            return new Matrix(1,0,0,1,0,-lift);
        }

        public void Paint(DrawingContext dc,double age)
        {
            if (Finished || age<0 || age>=5) return;
            if (Scene.Campus!=null) { Scene.Campus.Paint(dc,age,Replied); return; }
            switch (_index)
            {
                case 0: Bell(dc,age); break;
                case 1: Letter(dc,age); break;
                case 2: Cake(dc,age); break;
                case 3: Biscuit(dc,age); break;
                case 4: Photo(dc,age); break;
                case 5: Rainbow(dc,age); break;
                case 6: Song(dc,age); break;
                case 7: MusicBox(dc,age); break;
                case 8: Wishes(dc,age); break;
                case 9: Night(dc,age); break;
            }
        }
    }
}
