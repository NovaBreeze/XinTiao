using System.Windows.Media;

namespace XinTiao
{
    // Presentation only. A replay gets the original journal entry, never a salary session.
    internal sealed partial class RewardAct : IPoseEffect
    {
        private enum ActionKind { Bite, Sip, Warm, Toast, Cuddle, Smell, Music, Play, Read, TryOn, Inspect, Fly, Shades, Trophy }
        private readonly ActionKind _kind;
        private readonly ImageSource _item;
        private readonly bool _special;
        private readonly double _length;
        internal readonly string Name, Line;
        private readonly GiftMotion _gift;
        internal readonly string Art;
        internal ImageSource Artwork { get { return _item; } }
        internal GiftMotion Style { get { return _gift; } }
        internal string Kind { get { return _gift == null ? _kind.ToString() : _gift.Effect.ToString(); } }

        // Use the intact cels without the tap props (butterfly, flowers, etc.).
        // Selecting a reward never advances the user's shuffled click sequence.
        internal Pose Stance
        {
            get
            {
                if (_gift != null) return _gift.Pose;
                switch (_kind)
                {
                    case ActionKind.Bite:
                    case ActionKind.Smell:
                    case ActionKind.Cuddle:
                    case ActionKind.Music: return Pose.Shy;
                    case ActionKind.Play:
                    case ActionKind.TryOn:
                    case ActionKind.Shades: return Pose.Peace;
                    case ActionKind.Toast:
                    case ActionKind.Trophy: return Pose.Blossom;
                    default: return Pose.Butterfly;
                }
            }
        }

        internal RewardAct(string name, double seconds, bool special)
        {
            Name = name;
            _item = RewardIcon.Get(name);
            _length = seconds;
            _special = special;
            var gift = GiftBook.Find(name);
            if (gift != null)
            {
                Art = gift.Art;
                Line = gift.Dialogue;
                _gift = GiftMotion.For(gift.Art);
                return;
            }
            switch(name)
            {
                case "棒棒糖": _kind=ActionKind.Bite; Line="给你留一颗草莓味的！"; break;
                case "纸巾": _kind=ActionKind.Cuddle; Line="给你擦擦汗，辛苦啦。"; break;
                case "气球": _kind=ActionKind.Fly; Line="看，爱心飞起来了！"; break;
                case "辣条": _kind=ActionKind.Bite; Line="嘶，好辣！再来一根！"; break;
                case "烤肠": _kind=ActionKind.Bite; Line="烤得滋滋响呢。"; break;
                case "瓜子": _kind=ActionKind.Bite; Line="咔嚓，陪你嗑一会儿。"; break;
                case "汽水": _kind=ActionKind.Sip; Line="咕嘟咕嘟，满嘴泡泡！"; break;
                case "薯片": _kind=ActionKind.Bite; Line="咔嚓！这片超脆！"; break;
                case "包子": _kind=ActionKind.Warm; Line="刚出笼的，吹一吹。"; break;
                case "茶叶蛋": _kind=ActionKind.Bite; Line="剥好啦，分你一半！"; break;
                case "豆腐脑": _kind=ActionKind.Warm; Line="好嫩呀，你吃甜的咸的？"; break;
                case "烤冷面": _kind=ActionKind.Warm; Line="多加了一个蛋！"; break;
                case "雪糕": _kind=ActionKind.Bite; Line="唔，冰到牙啦！"; break;
                case "豆浆": _kind=ActionKind.Sip; Line="早上的第一口豆浆。"; break;
                case "油条": _kind=ActionKind.Bite; Line="脆脆的，蘸点豆浆吧。"; break;
                case "奶茶": _kind=ActionKind.Sip; Line="吸到一颗大珍珠！"; break;
                case "咖啡": _kind=ActionKind.Sip; Line="一小口，精神啦！"; break;
                case "柠檬水": _kind=ActionKind.Sip; Line="哇，有一点点酸！"; break;
                case "煎饼果子": _kind=ActionKind.Bite; Line="趁热咬一口！"; break;
                case "炒饭": _kind=ActionKind.Warm; Line="米饭粒粒都好香！"; break;
                case "汉堡": _kind=ActionKind.Bite; Line="这么大，一口吃不下啦。"; break;
                case "外卖": _kind=ActionKind.Warm; Line="午饭到啦，先歇一会。"; break;
                case "炸鸡": _kind=ActionKind.Bite; Line="最脆的那块留给你！"; break;
                case "披萨": _kind=ActionKind.Bite; Line="芝士拉得好长呀！"; break;
                case "电影票": _kind=ActionKind.Inspect; Line="坐在一起看，好不好？"; break;
                case "漫画书": _kind=ActionKind.Read; Line="等一下，下一页就揭晓了！"; break;
                case "游戏会员": _kind=ActionKind.Play; Line="一起组队吧！"; break;
                case "巧克力": _kind=ActionKind.Bite; Line="化在嘴里啦。"; break;
                case "水果": _kind=ActionKind.Bite; Line="这一口又甜又脆！"; break;
                case "防晒霜": _kind=ActionKind.Inspect; Line="出门前记得涂一点。"; break;
                case "火锅": _kind=ActionKind.Warm; Line="咕嘟咕嘟，开锅啦！"; break;
                case "烤肉": _kind=ActionKind.Bite; Line="烤得刚刚好！"; break;
                case "自助餐": _kind=ActionKind.Warm; Line="第一盘，先尝尝这个！"; break;
                case "鲜花": _kind=ActionKind.Smell; Line="好香呀，送你一朵。"; break;
                case "抱枕": _kind=ActionKind.Cuddle; Line="软乎乎的，抱紧一点。"; break;
                case "台灯": _kind=ActionKind.Inspect; Line="我给你留盏小灯。"; break;
                case "T 恤": _kind=ActionKind.TryOn; Line="这个颜色衬我吗？"; break;
                case "围巾": _kind=ActionKind.TryOn; Line="围起来暖暖的。"; break;
                case "帽子": _kind=ActionKind.TryOn; Line="戴上它去晒太阳吧！"; break;
                case "口红": _kind=ActionKind.Inspect; Line="是樱桃色的呀！"; break;
                case "钢笔": _kind=ActionKind.Inspect; Line="第一笔，写你的名字。"; break;
                case "雨伞": _kind=ActionKind.Inspect; Line="下雨也可以一起走啦。"; break;
                case "牛仔裤": _kind=ActionKind.TryOn; Line="试试这条牛仔裤！"; break;
                case "衬衫": _kind=ActionKind.TryOn; Line="明天穿它上班吧。"; break;
                case "双肩包": _kind=ActionKind.Cuddle; Line="把今天的收获都装起来。"; break;
                case "海鲜大餐": _kind=ActionKind.Warm; Line="哇，好大的虾！"; break;
                case "机械键盘": _kind=ActionKind.Play; Line="哒哒哒，听这个声音！"; break;
                case "健身月卡": _kind=ActionKind.Inspect; Line="起来一起伸个懒腰吧！"; break;
                case "羽绒服": _kind=ActionKind.TryOn; Line="蓬蓬的，像朵云。"; break;
                case "四件套": _kind=ActionKind.Cuddle; Line="想钻进被窝啦。"; break;
                case "行李箱": _kind=ActionKind.Inspect; Line="装好啦，随时出发！"; break;
                case "墨镜": _kind=ActionKind.Shades; Line="嘿，我酷不酷？"; break;
                case "游戏机": _kind=ActionKind.Play; Line="这关交给我！"; break;
                case "好酒": _kind=ActionKind.Toast; Line="为今天的努力干杯！"; break;
                case "耳机": _kind=ActionKind.Music; Line="这首歌，想和你一起听。"; break;
                case "手表": _kind=ActionKind.Inspect; Line="每一秒都有在努力。"; break;
                case "球鞋": _kind=ActionKind.TryOn; Line="换上新鞋，去散步吧！"; break;
                case "手机": _kind=ActionKind.Play; Line="给我们拍张合照！"; break;
                case "旅行": _kind=ActionKind.Fly; Line="纸飞机，带我们去远方！"; break;
                case "人体工学椅": _kind=ActionKind.Trophy; Line="这下可以舒服地坐啦。"; break;
                case "钻戒": _kind=ActionKind.Trophy; Line="快看，亮晶晶的！"; break;
                case "小车": _kind=ActionKind.Trophy; Line="嘀嘀，上车兜风去！"; break;
                case "房子的首付": _kind=ActionKind.Trophy; Line="我们攒出一个小家啦！"; break;
                case "蛋糕": _kind=ActionKind.Bite; Line="奶油沾到嘴角啦！"; break;
                default: _kind=ActionKind.Trophy; Line="又有新收获啦！"; break;
            }
        }
    }
}
