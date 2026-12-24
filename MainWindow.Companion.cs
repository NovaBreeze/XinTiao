using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace XinTiao
{
    public partial class MainWindow
    {
        private readonly CompanionSchedule _schedule = new CompanionSchedule();
        private DailyAction _daily;
        private Page _dailyOrigin;
        private int _drinkLine, _stretchLine, _sleepLine, _lookLine;

        [DllImport("kernel32.dll")]
        private static extern bool QueryUnbiasedInterruptTime(out long ticks);

        private static TimeSpan AwakeNow()
        {
            long ticks;
            // 100 ns units, excluding system sleep and hibernation.
            QueryUnbiasedInterruptTime(out ticks);
            return TimeSpan.FromTicks(ticks);
        }

        private bool TryDaily(DateTime local, TimeSpan now)
        {
            bool available = !_closing && IsVisible && _page == Page.Pet && !_pressed && !_dragging &&
                !_hover && !PetLayer.ContextMenu.IsOpen && _pending.Count == 0 && (!_reaction.IsEnabled || LiveTyping);
            var next = _schedule.Poll(local,now,available && !_away && !_welcomePending,!_unattended);
            if (next == DailyAction.None) return false;
            PlayDaily(next);
            SavePreferences();
            return true;
        }

        private static readonly string[] Drinks =
        {
            "我接好水啦，你也喝一口吧。", "来，和我的小杯子碰个杯！", "忙到现在啦，一起喝点水吧。"
        };
        private static readonly string[] Breaks =
        {
            "坐了好一会儿啦，起来伸个懒腰？", "我数一二三，一起伸伸胳膊！", "陪我站起来走两步吧。"
        };
        private static readonly string[] Naps =
        {
            "唔……我眯一小会儿。", "眼皮有点重，借我靠一下。", "呼……刚才梦见你啦。"
        };
        private static readonly string[] Looks =
        {
            "眼睛歇一歇，陪我看看远处吧。", "抬头看一看，远处的云像什么？", "先放下屏幕，一起望望窗外吧。"
        };

        private void PlayDaily(DailyAction action)
        {
            if (action == DailyAction.None) return;
            var line = CompanionAct.For(_outfit,action).Line ?? NextDailyLine(action);
            React(Pose.Idle,line,CompanionAct.Duration(action),daily:action);
        }

        private string NextDailyLine(DailyAction action)
        {
            switch (action)
            {
                case DailyAction.Morning: return _salary.Working ? "早安，今天也陪你一起忙。" : "早呀，今天也见到你啦！";
                case DailyAction.Evening: return _salary.Working ? "天黑啦，忙完早点休息哦。" : "晚上好，今天辛苦啦。";
                case DailyAction.Water: return Drinks[_drinkLine++ % Drinks.Length];
                case DailyAction.Stretch: return Breaks[_stretchLine++ % Breaks.Length];
                case DailyAction.Nap: return Naps[_sleepLine++ % Naps.Length];
                case DailyAction.EyeRest: return Looks[_lookLine++ % Looks.Length];
                default: throw new ArgumentOutOfRangeException("action");
            }
        }

        private void AnswerDaily(DailyAction action)
        {
            var reply = _outfit == CampusAct.Outfit ? CampusAct.Recess.Reply(action) : null;
            if (reply != null)
            {
                React(reply.PoseId,reply.Line,reply.Duration);
                return;
            }
            switch (action)
            {
                case DailyAction.Nap: React(Pose.Peace,"嗯？醒啦，我在听呢！",2300); break;
                case DailyAction.Water: React(Pose.Heart,"叮！碰杯成功。",2200); break;
                case DailyAction.Stretch: React(Pose.Blossom,"一、二、三，伸个大懒腰！",2500); break;
                case DailyAction.EyeRest: React(Pose.Shy,"我看见啦，那朵云好像小兔子！",2300); break;
                case DailyAction.Morning: React(Pose.Heart,"收下今天的第一颗心吧！",2200); break;
                case DailyAction.Evening: React(Pose.Heart,"送你一个晚安抱抱。",2200); break;
            }
        }

        private sealed class DailyOption
        {
            public DailyAction Action { get; set; }
            public ImageSource Icon { get { return DailyArt.Icon(Action); } }
            public string Label { get; set; }
            public string Schedule { get; set; }
            public bool Adjustable { get; set; }
            public bool Active { get; set; }
        }

        private DailyOption Option(DailyAction action,string label,string when = null)
        {
            return new DailyOption { Action=action, Label=label, Adjustable=when==null, Active=_schedule.Enabled(action),
                Schedule=when ?? ("上班每 "+_schedule.Interval(action)+" 分钟") };
        }

        private void FillDailyRows() { DailyRows.ItemsSource = DailyOptions(); }

        private DailyOption[] DailyOptions()
        {
            return new[]
            {
                Option(DailyAction.Morning,"早安问候","06:00 – 11:00"),
                Option(DailyAction.Evening,"晚间问候","18:00 – 22:00"),
                Option(DailyAction.Water,"提醒喝水"),
                Option(DailyAction.Stretch,"久坐提醒"),
                Option(DailyAction.Nap,"打瞌睡","午间和深夜"),
                Option(DailyAction.EyeRest,"护眼休息")
            };
        }

        private void Companion_Click(object sender,RoutedEventArgs e)
        {
            _dailyOrigin = _page;
            ShowPage(Page.Companion);
        }

        private void DailyDone_Click(object sender,RoutedEventArgs e)
        {
            ShowPage(_dailyOrigin==Page.Settings || _dailyOrigin==Page.Pay ? _dailyOrigin : Page.Pet);
        }

        private void DailyPreview_Click(object sender,RoutedEventArgs e)
        {
            var option = (DailyOption)((Button)sender).DataContext;
            ShowPage(Page.Pet);
            PlayDaily(option.Action);
        }

        private void DailyToggle_Click(object sender,RoutedEventArgs e)
        {
            var button=(ToggleButton)sender;
            var option=(DailyOption)button.DataContext;
            _schedule.SetEnabled(option.Action,button.IsChecked==true,AwakeNow());
            SavePreferences();
        }

        private void Interval_Click(object sender,RoutedEventArgs e)
        {
            var option = (DailyOption)((Button)sender).DataContext;
            _schedule.NextInterval(option.Action,AwakeNow());
            FillDailyRows();
            SavePreferences();
        }
    }
}
