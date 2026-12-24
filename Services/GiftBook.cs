using System;
using System.Collections.Generic;
using System.Linq;

namespace XinTiao
{
    // The saved key describes the draw slot and the edition. Unversioned
    // records stay in the original collection, including its shared items.
    internal sealed class GiftBook
    {
        private static readonly Dictionary<string, GiftBook> ByRecord = new Dictionary<string, GiftBook>();
        private static readonly Dictionary<string, GiftBook> ByName = new Dictionary<string, GiftBook>();
        internal readonly string Art, Dialogue;
        private readonly SalarySession.Item _item;
        private readonly string _record;

        private GiftBook(string slot, string art, string name, string dialogue)
        {
            Art = art;
            Dialogue = dialogue;
            _item = new SalarySession.Item(name, "🎁", name.Substring(0,1));
            _record = slot + "@2";
            ByRecord.Add(_record,this);
            ByName.Add(name,this);
        }

        internal static GiftBook Find(string name)
        {
            GiftBook gift;
            ByName.TryGetValue(name, out gift);
            return gift;
        }

        internal static SalarySession.JournalEntry Read(string record)
        {
            GiftBook gift;
            return ByRecord.TryGetValue(record,out gift) ? gift.Entry() : null;
        }

        internal static SalarySession.JournalEntry Award(string slot)
        {
            return ByRecord[slot + "@2"].Entry();
        }

        // Collection order is the illustration number, independent of draw order.
        internal static IEnumerable<GiftBook> Catalog
        {
            get { return ByRecord.Values.OrderBy(g => g.Art, StringComparer.Ordinal); }
        }

        internal static bool IsCurrent(string record) { return ByRecord.ContainsKey(record); }

        internal SalarySession.JournalEntry Entry()
        {
            return new SalarySession.JournalEntry { Line=_record, Item=_item, Cumulative=_record[0]=='c' };
        }

        static GiftBook()
        {
            // 早安，分你一半
            new GiftBook("d0:0", "01", "爱心吐司", "最后一笔，果酱挤多啦。");
            new GiftBook("d0:1", "02", "小熊煎蛋", "先吃哪只耳朵，你来挑。");
            new GiftBook("d0:2", "03", "云朵牛奶", "喝完记得擦掉白胡子哦。");
            new GiftBook("d1:0", "04", "挨在一起的樱桃", "一人一颗，数到三再吃。");
            new GiftBook("d1:1", "05", "给你剥的橘子", "橘子上的白丝我也挑掉了。");
            new GiftBook("d1:2", "06", "兔耳苹果", "苹果也竖起耳朵听你说话啦。");
            new GiftBook("d2:0", "07", "猫咪拿铁", "小声点，奶泡里睡了两只猫。");
            new GiftBook("d2:1", "08", "桃子咕嘟水", "最大那颗泡泡，刚碰到我鼻尖！");
            new GiftBook("d2:2", "09", "叠叠松饼", "最上面那块，蜂蜜最多。");
            // 桌上开了花
            new GiftBook("d3:0", "10", "雏菊悄悄话", "不许当着我的面念哦。");
            new GiftBook("d3:1", "11", "猫爪便签", "替我在你桌上占个小角落。");
            new GiftBook("d3:2", "12", "飞到你那边", "瞄准了好久，才落在你手边。");
            new GiftBook("d4:0", "13", "发芽铅笔", "画着画着，春天就长出来了。");
            new GiftBook("d4:1", "14", "第一朵小花", "今天它开花啦，你先看。");
            new GiftBook("d4:2", "15", "瓢虫卷笔刀", "嘘，小瓢虫在嚼铅笔呢。");
            new GiftBook("d5:0", "16", "趴趴小助理", "这份文件，我让它替你看着。");
            new GiftBook("d5:1", "17", "春日胶带", "把今天喜欢的事都贴好吧。");
            new GiftBook("d5:2", "18", "小小传声筒", "喂，听得到我说想你吗？");
            // 今天去野餐
            new GiftBook("d6:0", "19", "爱心便当", "盖上盖子前，偷偷加了颗心。");
            new GiftBook("d6:1", "20", "多做的三明治", "说好只做一份的，没忍住。");
            new GiftBook("d6:2", "21", "出逃的饭团", "抓到啦，就是它想去晒太阳。");
            new GiftBook("d7:0", "22", "西瓜最甜的一口", "最甜的那一口，给你挖好啦。");
            new GiftBook("d7:1", "23", "草莓双子冰棒", "从中间掰开，我们一人一半。");
            new GiftBook("d7:2", "24", "小鸭柠檬茶", "小鸭子说，今天想泡个冰水澡。");
            new GiftBook("d8:0", "25", "口袋里的风车", "风来的时候，替我转三圈。");
            new GiftBook("d8:1", "26", "三叶草花冠", "编小了，先借小兔子戴戴。");
            new GiftBook("d8:2", "27", "藏花的野餐篮", "你找找，面包底下还有一束。");
            // 绕点远路回家
            new GiftBook("d9:0", "28", "两个人的晴雨伞", "往我这边站，肩膀都淋湿啦。");
            new GiftBook("d9:1", "29", "踩水小黄靴", "前面那个水洼，留给我踩！");
            new GiftBook("d9:2", "30", "雨后信使", "它走得慢，信倒是准时到了。");
            new GiftBook("d10:0", "31", "末排爆米花", "片头还没放完，怎么就见底了？");
            new GiftBook("d10:1", "32", "听一首老歌", "左耳给你，右耳归我。");
            new GiftBook("d10:2", "33", "把你拍进黄昏", "三、二、一，别躲呀！");
            new GiftBook("d11:0", "34", "捞一尾月光", "水里那颗星星也一起捞走吧。");
            new GiftBook("d11:1", "35", "分你一朵烟花", "嘘，要亮了，一起许愿。");
            new GiftBook("d11:2", "36", "再坐一圈吧", "到最高的地方，我有话告诉你。");
            // 把夜晚捂热
            new GiftBook("d12:0", "37", "小熊热水袋", "被窝我先替你暖好啦。");
            new GiftBook("d12:1", "38", "牵手手套", "一人一只，剩下的手怎么办呀？");
            new GiftBook("d12:2", "39", "兔兔棉拖", "它们从门口一路等到现在。");
            new GiftBook("d13:0", "40", "一碗小星星", "再捞一颗，就能凑齐北斗七星。");
            new GiftBook("d13:1", "41", "半夜的布丁", "嘘，冰箱里最后一个。");
            new GiftBook("d13:2", "42", "会打哈欠的茶壶", "壶嘴冒的热气，像不像哈欠？");
            new GiftBook("d14:0", "43", "陪你读到这页", "读到这一页，我也有点困了。");
            new GiftBook("d14:1", "44", "床头的小蘑菇", "怕黑的话，就留一盏吧。");
            new GiftBook("d14:2", "45", "替我抱抱你", "今天的抱抱，先寄存在它这里。");
            // 替你收好的小事
            new GiftBook("d15:0", "46", "同一根红线", "打了两个结，这下不容易散了。");
            new GiftBook("d15:1", "47", "四叶草口袋", "找了好久，运气都装给你。");
            new GiftBook("d15:2", "48", "两半拼起来", "原来缺的那一块在你这儿。");
            new GiftBook("d16:0", "49", "给你的那首歌", "副歌那句，我偷偷练了好多遍。");
            new GiftBook("d16:1", "50", "心跳发条鸟", "它只会唱我教的那一小句。");
            new GiftBook("d16:2", "51", "不会谢的花", "纸折的花，可以陪你好久。");
            new GiftBook("d17:0", "52", "小小邮局", "明天的信，我今天就写好了。");
            new GiftBook("d17:1", "53", "两把回家钥匙", "小房子那把归你，小猫归我。");
            new GiftBook("d17:2", "54", "舍不得丢的铁盒", "你随手画的星星，我还留着呢。");
            // 口袋里的小奇迹
            new GiftBook("s0", "55", "晚霞瓶", "刚才你在忙，我就装了一点晚霞回来。");
            new GiftBook("s1", "56", "萤火小夜灯", "嘘，有一只睡着了。");
            new GiftBook("s2", "57", "盖好被子的月亮", "它说，今天你也该早点睡。");
            new GiftBook("s3", "58", "行星八音盒", "它绕了好远，还是转回你身边。");
            new GiftBook("s4", "59", "彩虹裁缝", "刚补好的彩虹，线头还没剪。");
            new GiftBook("s5", "60", "下雨的茶杯", "今天的雨，刚好够泡一杯茶。");
            new GiftBook("s6", "61", "云朵邮差", "查收一下，天上寄来的信。");
            new GiftBook("s7", "62", "顺风玻璃铃", "听，风替我叫了你一声。");
            new GiftBook("s8", "63", "鲸鱼的梦", "它说梦里的海，是蓝莓味的。");
            new GiftBook("s9", "64", "深海的月光", "原来海底也有一个小月亮。");
            new GiftBook("s10", "65", "泡泡水母", "轻轻戳一下，烦恼就破啦。");
            new GiftBook("s11", "66", "会找你的罗盘", "奇怪，它的指针怎么又指着你？");
            new GiftBook("s12", "67", "流星荷包", "拉紧袋口，愿望就不会漏啦。");
            new GiftBook("s13", "68", "借来的一分钟", "借来一分钟，陪我发会儿呆吧。");
            new GiftBook("s14", "69", "星星糖葫芦", "最亮的那颗，裹了双份糖。");
            new GiftBook("s15", "70", "夜班小列车", "下一站，枕头的另一边。");
            // 和你一起的四季
            new GiftBook("c0", "71", "靠窗的两张车票", "靠窗的位置给你。回程也给你。");
            new GiftBook("c1", "72", "夹住春天的书签", "车窗开了一下，春天就掉进书里了。");
            new GiftBook("c2", "73", "写给夏天的帆船", "猜猜它会先漂到谁那边？");
            new GiftBook("c3", "74", "听海的贝壳", "回家这么久，浪还在里面呢。");
            new GiftBook("c4", "75", "没拍到我们的合照", "按快门的时候，咱俩跑哪儿去啦？");
            new GiftBook("c5", "76", "两人份烤栗子", "想起来了！我们跑去追栗子车了。");
            new GiftBook("c6", "77", "半截红围巾", "咦，还有一半落在哪儿了？");
            new GiftBook("c7", "78", "初雪那晚的小屋", "看，另一半在这儿。我们到家啦。");
            new GiftBook("c8", "79", "下次也坐靠窗吧", "翻到最后一页了吗？票我买好啦。");
        }
    }
}
