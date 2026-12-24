using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using IOPath = System.IO.Path;

namespace XinTiao
{
    // Financial state and reward selection are independent of the pet's animation queue.
    internal sealed class SalarySession
    {
        internal sealed class Item
        {
            public readonly string Name, Emoji, Glyph;
            public Item(string name, string emoji, string glyph) { Name = name; Emoji = emoji; Glyph = glyph; }
        }
        // The legacy pools below only decode unversioned journal lines.
        // New draws use the full current catalogue, independent of the old money tiers.
        private static Item I(string name, string emoji, string glyph) { return new Item(name, emoji, glyph); }
        private static readonly Item[][] LegacyDaily =
        {
            new[] { I("棒棒糖","🍭","糖"), I("纸巾","🧻","纸"), I("气球","🎈","球") },
            new[] { I("辣条","🌶","辣"), I("烤肠","🌭","肠"), I("瓜子","🥜","瓜") },
            new[] { I("汽水","🥤","汽"), I("薯片","🍟","薯"), I("包子","🥟","包") },
            new[] { I("茶叶蛋","🥚","蛋"), I("豆腐脑","🥣","腐"), I("烤冷面","🍜","面") },
            new[] { I("雪糕","🍦","糕"), I("豆浆","🥛","浆"), I("油条","🥖","条") },
            new[] { I("奶茶","🧋","茶"), I("咖啡","☕","咖"), I("柠檬水","🍋","柠") },
            new[] { I("煎饼果子","🥞","饼"), I("炒饭","🍚","饭"), I("汉堡","🍔","堡") },
            new[] { I("外卖","🍱","盒"), I("炸鸡","🍗","鸡"), I("披萨","🍕","萨") },
            new[] { I("电影票","🎟","票"), I("漫画书","📖","书"), I("游戏会员","🎮","游") },
            new[] { I("巧克力","🍫","巧"), I("水果","🍎","果"), I("防晒霜","🧴","霜") },
            new[] { I("火锅","🍲","锅"), I("烤肉","🍖","肉"), I("自助餐","🍣","鲜") },
            new[] { I("鲜花","💐","花"), I("抱枕","🛋","枕"), I("台灯","💡","灯") },
            new[] { I("T 恤","👕","恤"), I("围巾","🧣","巾"), I("帽子","🧢","帽") },
            new[] { I("口红","💄","妆"), I("钢笔","✒","笔"), I("雨伞","☂","伞") },
            new[] { I("牛仔裤","👖","裤"), I("衬衫","👔","衫"), I("双肩包","🎒","包") },
            new[] { I("海鲜大餐","🦞","虾"), I("机械键盘","⌨","键"), I("健身月卡","🏋","卡") },
            new[] { I("羽绒服","🧥","袄"), I("四件套","🛏","床"), I("行李箱","🧳","箱") },
            new[] { I("墨镜","🕶","镜"), I("游戏机","🎮","机"), I("好酒","🍷","酒") }
        };
        private static readonly Item[] LegacyCumulative =
        {
            I("耳机","🎧","耳"),
            I("手表","⌚","表"),
            I("球鞋","👟","鞋"),
            I("手机","📱","机"),
            I("旅行","✈","游"),
            I("人体工学椅","💺","椅"),
            I("钻戒","💍","戒"),
            I("小车","🚗","车"),
            I("房子的首付","🏠","房")
        };
        private static readonly Item[] LegacySurprise =
        {
            I("奶茶","🧋","茶"), I("炸鸡","🍗","鸡"), I("咖啡","☕","咖"), I("蛋糕","🍰","糕"),
            I("鲜花","💐","花"), I("巧克力","🍫","巧"), I("薯片","🍟","薯"), I("雪糕","🍦","糕"),
            I("汽水","🥤","汽"), I("烤肠","🌭","肠"), I("包子","🥟","包"), I("水果","🍎","果"),
            I("抱枕","🛋","枕"), I("台灯","💡","灯"), I("雨伞","☂","伞"), I("围巾","🧣","巾")
        };

        internal sealed class JournalEntry
        {
            public string Line; public Item Item; public bool Cumulative;
        }
        internal sealed class Reward
        {
            public JournalEntry Entry; public string Emoji, Title, Subtitle;
            public bool Surprise, Cumulative; public double Seconds;
        }

        // Successive gaps grow by ¥2,000: 4k, 6k, 8k ... 20k.
        private static readonly int[] Milestones = { 4000, 10000, 18000, 28000, 40000, 54000, 70000, 88000, 108000 };
        private readonly Random _random;
        private readonly RewardSchedule _rewards;
        private GiftDraw _dailyDraw = new GiftDraw(54), _surpriseDraw = new GiftDraw(16);
        private int _claimed;
        private readonly List<JournalEntry> _journal = new List<JournalEntry>();
        private int _cumulativeEarned, _saveSeconds;
        private string _storageDir, _iniPath, _logPath, _lastStartDate = "";
        private double _salary, _workdays = 21.75, _hours = 8, _today, _total;
        private long _lastClock;
        private bool _working;
        private readonly Func<long> Clock;
        private readonly Func<DateTime> _localNow;
        internal event Action<Reward> Earned;
        internal double Salary { get { return _salary; } }
        internal double Workdays { get { return _workdays; } }
        internal double Hours { get { return _hours; } }
        internal double Today { get { return _today; } }
        internal double Total { get { return _total; } }
        internal bool Working { get { return _working; } }
        internal string StorageDir { get { return _storageDir; } }
        internal IEnumerable<JournalEntry> Journal { get { return _journal; } }
        internal static int MilestoneAmount(int index) { return Milestones[index]; }
        internal bool Claimed(int index) { return (_claimed & (1 << index)) != 0; }
        internal bool NewWorkday { get { return !_working && _lastStartDate != LocalDate(); } }
        internal double DailyRemaining { get { return _rewards.DailyRemaining; } }
        internal double DailyProgress { get { return _rewards.DailyProgress; } }
        private string StorageError;
        private string _reportedError;
        internal string TakeStorageError()
        {
            if (StorageError == _reportedError) return null;
            _reportedError = StorageError;
            return StorageError;
        }

        [DllImport("kernel32.dll")]
        private static extern void GetSystemTimePreciseAsFileTime(out long time);
        private static long SystemClock() { long now; GetSystemTimePreciseAsFileTime(out now); return now; }
        private string LocalDate() { return _localNow().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture); }
        private static bool Positive(double value) { return !double.IsNaN(value) && !double.IsInfinity(value) && value > 0; }
        internal double Rate { get { return _salary / (_workdays * _hours * 3600.0); } }

        internal SalarySession(string directory, Func<long> clock = null, Random random = null, Func<DateTime> localNow = null)
        {
            _random = random ?? new Random();
            _rewards = new RewardSchedule(_random);
            _localNow = localNow ?? (() => DateTime.Now);
            Clock = clock ?? SystemClock;
            _storageDir = directory;
            LoadState();
        }

        internal void Configure(double salary, double workdays, double hours)
        {
            if (!Positive(salary) || salary > 1e12 || !Positive(workdays) || workdays > 366 ||
                !Positive(hours) || hours > 168 || !Positive(salary / (workdays * hours * 3600)))
                throw new ArgumentOutOfRangeException("salary");
            if (_working) StopWorking();
            _salary = salary;
            _workdays = workdays;
            _hours = hours;
            StartWorking();
        }

        // Accrual uses timestamp deltas, never tick counts; wall-clock time includes system sleep.
        private double Accrue(long now)
        {
            double seconds = (now - _lastClock) / (double)TimeSpan.TicksPerSecond;
            _lastClock = now;
            if (seconds <= 0) return 0;
            double earned = Rate * seconds;
            _today += earned;
            _total += earned;
            return seconds;
        }

        internal void Tick()
        {
            Settle();
            if (_working && ++_saveSeconds >= 10) { _saveSeconds = 0; SaveState(); }
        }

        private void CheckRewards(double seconds)
        {
            // Total income is the durable eligibility queue. A crossed milestone
            // survives cooldowns, restarts and revised thresholds without duplicates.
            int due = 0;
            while (due < Milestones.Length && Claimed(due)) ++due;
            bool pending = due < Milestones.Length && _total >= Milestones[due];
            switch (_rewards.Advance(_lastClock, seconds, pending))
            {
                case RewardSchedule.Kind.Daily:
                    int hour = _localNow().Hour;
                    int chapter = hour < 6 ? 5 : hour < 10 ? 0 : hour < 12 ? 1 :
                                  hour < 15 ? 2 : hour < 19 ? 3 : 4;
                    EnqueueDaily(_dailyDraw.Pick(_random, chapter));
                    break;
                case RewardSchedule.Kind.Surprise:
                    EnqueueSurprise(_surpriseDraw.Pick(_random));
                    break;
                case RewardSchedule.Kind.Souvenir:
                    EnqueueCumulative(due);
                    break;
            }
        }

        private void EnqueueDaily(int index)
        {
            var entry = GiftBook.Award("d" + index / 3 + ":" + index % 3);
            Enqueue(new Reward { Seconds = 4, Entry = entry, Emoji = entry.Item.Emoji,
                                 Title = "今日收获：" + entry.Item.Name + "！" });
        }

        private void EnqueueCumulative(int index)
        {
            var entry = GiftBook.Award("c" + index);
            _cumulativeEarned++;
            Enqueue(new Reward
            {
                Seconds = 6, Cumulative = true, Emoji = entry.Item.Emoji,
                Title = "累计收获：" + entry.Item.Name + "！",
                Subtitle = "第 " + _cumulativeEarned + " 件纪念品",
                Entry = entry
            });
        }

        private void EnqueueSurprise(int index)
        {
            var entry = GiftBook.Award("s" + index);
            Enqueue(new Reward { Seconds = 4, Surprise = true, Entry = entry, Emoji = entry.Item.Emoji,
                                 Title = "惊喜时刻：" + entry.Item.Name + "！" });
        }

        private void Record(JournalEntry entry)
        {
            _journal.Add(entry);
            if (!GiftBook.IsCurrent(entry.Line)) return;
            string[] key = entry.Line.Split(':', '@');
            int index = int.Parse(key[0].Substring(1), CultureInfo.InvariantCulture);
            if (entry.Cumulative) _claimed |= 1 << index;
            else if (entry.Line[0] == 's') _surpriseDraw.Record(index);
            else _dailyDraw.Record(3 * index + int.Parse(key[1], CultureInfo.InvariantCulture));
        }

        private void Enqueue(Reward reward)
        {
            // Commit before notifying the UI. Hiding the window or interrupting a
            // reaction must never discard an earned item.
            if (reward.Entry != null)
            {
                Record(reward.Entry);
                try { File.AppendAllText(_logPath, reward.Entry.Line + Environment.NewLine, new UTF8Encoding(false)); }
                catch (IOException e) { StorageError = e.Message; }
                catch (UnauthorizedAccessException e) { StorageError = e.Message; }
                SaveState();
            }
            if (Earned != null) Earned(reward);
        }

        internal void StartWorking()
        {
            if (_working || !Positive(_salary)) return;
            string date = LocalDate();
            // A workday boundary is this button click, never midnight.
            if (_lastStartDate != date)
            {
                _today = 0;
                _rewards.StartDay(Clock());
                Enqueue(new Reward { Seconds = 4, Emoji = "🌅", Title = "新的一天，幸运！暴富！" });
            }
            _lastStartDate = date;
            _working = true;
            _lastClock = Clock();
            SaveState();
        }

        internal void StopWorking()
        {
            if (!_working) return;
            Settle();
            _working = false;
            SaveState();
        }

        internal void Close()
        {
            Settle();
            SaveState();
        }

        private void Settle()
        {
            if (!_working) return;
            CheckRewards(Accrue(Clock()));
        }

        internal void Reset(bool total)
        {
            Settle();
            File.WriteAllText(_logPath, "", new UTF8Encoding(false));
            _journal.Clear();
            _cumulativeEarned = 0;
            _today = 0;
            if (total) _total = 0;
            _dailyDraw = new GiftDraw(54);
            _surpriseDraw = new GiftDraw(16);
            // A deliberate journal reset does not reissue trophies for income already kept.
            _claimed = 0;
            for (int i = 0; i < Milestones.Length && Milestones[i] <= _total; ++i) _claimed |= 1 << i;
            _rewards.StartDay(Clock());
            SaveState();
        }

        internal string WorkTitle()
        {
            if (_total >= 1000000) return "百万富翁";
            if (_total >= 500000) return "半个财务自由";
            if (_total >= 100000) return "万元户";
            if (_total >= 20000) return "存钱罐达人";
            if (_total >= 5000) return "小有积蓄";
            if (_total >= 1000) return "奶茶自由";
            return "萌新打工人";
        }

        private void LoadState()
        {
            _iniPath = IOPath.Combine(_storageDir, "XinTiao.Salary.ini");
            _logPath = IOPath.Combine(_storageDir, "XinTiao.Journal.log");
            Dictionary<string, string> values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                if (File.Exists(_iniPath))
                    foreach (string line in File.ReadAllLines(_iniPath))
                    {
                        int split = line.IndexOf('=');
                        if (split > 0) values[line.Substring(0, split).Trim()] = line.Substring(split + 1).Trim();
                    }
            }
            catch (IOException e) { StorageError = e.Message; }
            catch (UnauthorizedAccessException e) { StorageError = e.Message; }
            Func<string, string> get = key => values.ContainsKey(key) ? values[key] : "";
            double number;
            if (double.TryParse(get("salary"), NumberStyles.Float, CultureInfo.InvariantCulture, out number) && Positive(number)) _salary = Math.Min(number, 1000000000000.0);
            if (double.TryParse(get("workdays"), NumberStyles.Float, CultureInfo.InvariantCulture, out number) && Positive(number) && number <= 366) _workdays = number;
            if (double.TryParse(get("hours"), NumberStyles.Float, CultureInfo.InvariantCulture, out number) && Positive(number) && number <= 168) _hours = number;
            if (double.TryParse(get("today"), NumberStyles.Float, CultureInfo.InvariantCulture, out number) && Positive(number)) _today = number;
            if (double.TryParse(get("total"), NumberStyles.Float, CultureInfo.InvariantCulture, out number) && Positive(number)) _total = number;
            _lastStartDate = get("last_start_date");
            bool savedWorking = get("working") == "1";
            int claimed;
            if (int.TryParse(get("claimed_milestones"), out claimed) && claimed >= 0 && claimed < (1 << Milestones.Length))
                _claimed = claimed;
            LoadJournal();
            _working = savedWorking && _lastStartDate == LocalDate() && Positive(_salary);
            _lastClock = Clock();
            // Legacy saves contain money targets only. Start a fresh interval without backpay.
            if (!_rewards.Restore(get("reward_clock")))
                _rewards.StartDay(_lastClock, _today > 0 && _lastStartDate == LocalDate());
        }

        private void SaveState()
        {
            if (_iniPath == null) return;
            try
            {
                CultureInfo ic = CultureInfo.InvariantCulture;
                StringBuilder text = new StringBuilder();
                text.Append("salary=").AppendLine(_salary.ToString("R", ic));
                text.Append("workdays=").AppendLine(_workdays.ToString("R", ic));
                text.Append("hours=").AppendLine(_hours.ToString("R", ic));
                text.Append("total=").AppendLine(_total.ToString("R", ic));
                text.Append("today=").AppendLine(_today.ToString("R", ic));
                text.Append("last_start_date=").AppendLine(_lastStartDate);
                text.Append("working=").AppendLine(_working ? "1" : "0");
                text.Append("reward_clock=").AppendLine(_rewards.Save());
                text.Append("claimed_milestones=").AppendLine(_claimed.ToString(ic));
                File.WriteAllText(_iniPath, text.ToString(), new UTF8Encoding(false));
            }
            catch (IOException e) { StorageError = e.Message; }
            catch (UnauthorizedAccessException e) { StorageError = e.Message; }
        }

        private void LoadJournal()
        {
            try
            {
                if (!File.Exists(_logPath)) return;
                foreach (string raw in File.ReadLines(_logPath))
                {
                    string line = raw.Trim();
                    JournalEntry entry;
                    if (TryParseEntry(line, out entry)) Record(entry);
                }
            }
            catch (IOException e) { StorageError = e.Message; }
            catch (UnauthorizedAccessException e) { StorageError = e.Message; }
            _cumulativeEarned = _journal.Count(p => p.Cumulative);
        }

        private static bool TryParseEntry(string line, out JournalEntry entry)
        {
            if (line.EndsWith("@2", StringComparison.Ordinal))
            {
                entry = GiftBook.Read(line);
                return entry != null;
            }
            entry = null;
            if (line.Length < 2) return false;
            int index, pick;
            if (line[0] == 'c' && int.TryParse(line.Substring(1), out index) && index >= 0 && index < LegacyCumulative.Length)
                entry = new JournalEntry { Line = line, Cumulative = true, Item = LegacyCumulative[index] };
            else if (line[0] == 's' && int.TryParse(line.Substring(1), out index) && index >= 0 && index < LegacySurprise.Length)
                entry = new JournalEntry { Line = line, Item = LegacySurprise[index] };
            else if (line[0] == 'd')
            {
                int colon = line.IndexOf(':');
                if (colon < 2 || !int.TryParse(line.Substring(1, colon - 1), out index) || !int.TryParse(line.Substring(colon + 1), out pick) ||
                    index < 0 || index >= LegacyDaily.Length || pick < 0 || pick >= LegacyDaily[index].Length) return false;
                entry = new JournalEntry { Line = line, Item = LegacyDaily[index][pick] };
            }
            return entry != null;
        }
    }
}
