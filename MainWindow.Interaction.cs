using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

namespace XinTiao
{
    public partial class MainWindow
    {
        private readonly KeyboardActivity _keyboard;
        private readonly HeadStroke _stroke = new HeadStroke();
        private readonly TypingRhythm _rhythm = new TypingRhythm();
        private readonly DispatcherTimer _letter = new DispatcherTimer();
        private bool _patEnabled = true, _chargeEnabled = true, _typingEnabled = true, _letterInFlight;
        private bool _cheekEnabled = true, _nearEnabled = true, _holdEnabled = true;
        private InteractionAct _interaction;

        private bool LiveTyping
        {
            get { return _interaction != null && _interaction.Typing && !_interaction.Preview; }
        }

        private bool InteractionAvailable { get { return !_away && !_pressed && (_bondAct==null || PlayingIdleBond) && CanPlayInteraction; } }

        private bool CanPlayInteraction
        {
            get
            {
                return !_closing && IsVisible && _page == Page.Pet && !_dragging &&
                    !PetLayer.ContextMenu.IsOpen && _pending.Count == 0 && _motion.CurrentReward == null &&
                    (!_reaction.IsEnabled || _bondAct!=null || (_interaction != null && !_interaction.Preview));
            }
        }

        private void UpdateInteractionInput()
        {
            ClearCharge();
            _bondSample=null;
            ResetAbsence();
            _rhythm.Reset();
            ResetPointer();
            if (_keyboard == null) return;
            if (_closing || !IsVisible || _page != Page.Pet || !_typingEnabled)
                _keyboard.Stop();
            else if (!_keyboard.Start(PresentationSource.FromVisual(this) as HwndSource))
            {
                _typingEnabled = false;
                SavePreferences();
                ShowWarning("请稍后在「互动」里重新开启。","暂时无法开启陪你打字");
            }
        }

        private void CheckPat(Point point,TimeSpan now)
        {
            if (!_patEnabled || !InteractionAvailable || GardenBusy || !Sprite.OnCrown(point))
            {
                _stroke.Reset();
                return;
            }
            if (!_stroke.Move(point.X,now,_chargeEnabled)) return;
            double offset=(point.X-Sprite.ActualWidth/2)*305/Sprite.ActualHeight;
            _schedule.Contact(now);
            if (_chargeEnabled) ChargeStroke(false,offset);
            else PlayInteraction(InteractionKind.Pat,false,offset);
            StartPatCursor();
        }

        private void TypingPulse(TimeSpan now)
        {
            if (_typingEnabled && _away) ReturnFromAbsence(DateTime.Now,now,true);
            if (!_typingEnabled || !InteractionAvailable || (_interaction != null && !LiveTyping))
            {
                _rhythm.Reset();
                return;
            }
            if (!_rhythm.Pulse(now,LiveTyping)) return;
            _schedule.Contact(now);
            PlayInteraction(InteractionKind.Typing,false);
        }

        private void PlayInteraction(InteractionKind kind,bool preview,double offset=0,bool collecting=false)
        {
            _reaction.Stop();
            bool rhythmic=kind==InteractionKind.Pat || kind==InteractionKind.Typing;
            bool extend=rhythmic && (!preview || collecting) && _interaction!=null &&
                _interaction.Kind==kind && _interaction.Preview==preview && _interaction.Collecting==collecting;
            if (!extend)
            {
                StopAmbient();
                _interaction = new InteractionAct(_outfit,kind,preview,Math.Sign(offset),collecting);
                Words.Text = _interaction.Line;
                Words.FontSize = 14;
                Chat.ToolTip = null;
                Gift.Content = null;
                Gift.Visibility = RewardName.Visibility = Visibility.Collapsed;
                _motion.PlayIllustration(_interaction.Figure,_interaction);
                if (kind==InteractionKind.Chase || (kind==InteractionKind.Bloom && !preview)) _gardenClock.Start();
                if (preview && _interaction.Typing && _outfit == "White") StartLetter(2570);
            }
            if (rhythmic && (!preview || collecting) && _interaction.AddBeat(Sprite.PoseAge,offset)) StartLetter(70);
            int duration=_interaction.Duration;
            if (collecting && _charge.Full) duration=PatCharge.PopMilliseconds;
            else if (collecting && preview) duration=PatCharge.DemoMilliseconds;
            _reaction.Interval = TimeSpan.FromMilliseconds(duration);
            _reaction.Start();
            UpdateChrome();
        }

        private void StartLetter(int milliseconds)
        {
            _letter.Stop();
            _letterInFlight = false;
            Words.Text = _interaction.Line;
            _letter.Interval = TimeSpan.FromMilliseconds(milliseconds);
            _letter.Start();
        }

        private void Letter_Tick(object sender,EventArgs e)
        {
            _letter.Stop();
            if (_interaction == null) return;
            if (_letterInFlight) { Words.Text = _interaction.Line; return; }
            _letterInFlight = true;
            Words.Text = "写好啦，给你！";
            _letter.Interval = TimeSpan.FromMilliseconds(1310);
            _letter.Start();
        }

        private void EndInteraction()
        {
            if (_interaction == null) return;
            _interaction.Finished = true;
            _interaction = null;
            StopPatCursor();
            _gardenClock.Stop();
            _letter.Stop();
            _stroke.Reset();
            _rhythm.Reset();
        }

        private sealed class InteractionOption
        {
            public string Label { get; set; }
            public string Hint { get; set; }
            public ImageSource Portrait { get; set; }
            public InteractionKind Kind { get; set; }
            public bool Active { get; set; }
            public DailyOption Daily { get; set; }
            public bool Separate { get { return Daily==null && Kind==InteractionKind.Away; } }
            public bool Adjustable { get { return Interval!=null; } }
            public string Interval { get; set; }
            public string Tip { get { return Separate ? "离开时长可选 1、3、5、10、15 分钟" : "点击切换上班提醒间隔"; } }
        }

        private InteractionOption Option(InteractionKind kind,string label,string hint,bool active)
        {
            return new InteractionOption { Kind=kind, Label=label, Hint=hint,
                Portrait=InteractionAct.PoseFor(_outfit,kind).Art, Active=active };
        }

        private void FillInteractionRows()
        {
            var away=Option(InteractionKind.Away,"离开休息","",_awayEnabled);
            away.Interval="无操作 "+_awayMinutes+" 分钟  ›";
            InteractionRows.ItemsSource = new[] {
                Option(InteractionKind.Pat,"摸摸头","在发顶来回轻抚",_patEnabled),
                Option(InteractionKind.Charge,"摸头充能","轻抚蓄力，停手后回落",_chargeEnabled),
                Option(InteractionKind.Cheek,"戳脸","鼠标停在脸颊 0.45 秒",_cheekEnabled),
                Option(InteractionKind.Near,"靠近","移到她身旁，稍停片刻",_nearEnabled),
                Option(InteractionKind.Hold,"长按","按住不动 0.55 秒",_holdEnabled),
                Option(InteractionKind.Typing,"陪你打字","只感知节奏，不记录输入内容",_typingEnabled),
                away,
                Option(InteractionKind.Back,"回来欢迎","重新移动鼠标或按键",_backEnabled)
            };
        }

        private void FillPocketDaily()
        {
            var rows=Array.ConvertAll(DailyOptions(),d=>new InteractionOption {
                Daily=d, Label=d.Label, Portrait=CompanionAct.For(_outfit,d.Action).Figure.Art,
                Active=d.Active, Hint=d.Adjustable?"":d.Schedule, Interval=d.Adjustable?d.Schedule+"  ›":null
            });
            InteractionRows.ItemsSource=rows;
        }

        private void PocketInterval_Click(object sender,RoutedEventArgs e)
        {
            var button=(Button)sender;
            var row=(InteractionOption)button.DataContext;
            if (row.Separate)
            {
                _awayMinutes=AwayIntervals[(Array.IndexOf(AwayIntervals,_awayMinutes)+1)%AwayIntervals.Length];
                row.Interval="无操作 "+_awayMinutes+" 分钟  ›";
            }
            else
            {
                _schedule.NextInterval(row.Daily.Action,AwakeNow());
                row.Interval="上班每 "+_schedule.Interval(row.Daily.Action)+" 分钟  ›";
            }
            button.Content=row.Interval;
            SavePreferences();
        }

        private void InteractionToggle_Click(object sender,RoutedEventArgs e)
        {
            var toggle=(ToggleButton)sender;
            bool enabled=toggle.IsChecked==true;
            var row=(InteractionOption)toggle.DataContext;
            row.Active=enabled;
            if (row.Daily!=null)
                _schedule.SetEnabled(row.Daily.Action,enabled,AwakeNow());
            else switch (row.Kind)
            {
                case InteractionKind.Pat: _patEnabled=enabled; break;
                case InteractionKind.Cheek: _cheekEnabled=enabled; break;
                case InteractionKind.Near: _nearEnabled=enabled; break;
                case InteractionKind.Hold: _holdEnabled=enabled; break;
                case InteractionKind.Typing:
                    _typingEnabled=enabled;
                    UpdateInteractionInput();
                    toggle.IsChecked=row.Active=_typingEnabled;
                    break;
                case InteractionKind.Away: _awayEnabled=enabled; break;
                case InteractionKind.Back: _backEnabled=enabled; break;
                case InteractionKind.Charge: _chargeEnabled=enabled; break;
            }
            SavePreferences();
        }

        private void InteractionPreview_Click(object sender,RoutedEventArgs e)
        {
            var row=(InteractionOption)((Button)sender).DataContext;
            if (!BeginPocketPreview()) return;
            ClearCharge();
            if (row.Daily!=null) PlayDaily(row.Daily.Action);
            else if (row.Kind==InteractionKind.Charge) { StopAmbient(); ChargeStroke(true,0); }
            else PlayInteraction(row.Kind,true);
        }
    }
}
