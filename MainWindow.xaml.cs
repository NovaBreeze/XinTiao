using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using Drawing = System.Drawing;
using Forms = System.Windows.Forms;

namespace XinTiao
{
    public partial class MainWindow : Window
    {
        private enum Page { Pet, Pay, Closet, Journal, Settings, Companion, Bond }
        private readonly SalarySession _salary;
        private readonly PetAnimator _motion;
        private readonly DispatcherTimer _clock = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        private readonly DispatcherTimer _reaction = new DispatcherTimer();
        private readonly DispatcherTimer _idle = new DispatcherTimer();
        private readonly DispatcherTimer _leave = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(480) };
        private readonly Queue<SalarySession.Reward> _pending = new Queue<SalarySession.Reward>();
        private readonly Random _random = new Random();
        private readonly TapDeck _redTaps = new TapDeck(false), _whiteTaps = new TapDeck(true);
        private readonly ActionDeck<IdleAct> _redIdle = IdleAct.Deck(false), _whiteIdle = IdleAct.Deck(true);
        private readonly ActionDeck<Pose> _campusTaps = new ActionDeck<Pose>(
            Pose.Grade, Pose.Soda, Pose.Badminton, Pose.Taiyaki, Pose.PaperPlane, Pose.BubbleGum,
            Pose.ChalkCat, Pose.Heart, Pose.Chase, Pose.Bloom);
        private readonly ActionDeck<ICampusClip> _campusIdle = new ActionDeck<ICampusClip>(CampusAct.IdleChoices());
        private bool _playingIdle;
        private Page _page;
        private string _outfit = "Red";
        private bool _pressed, _dragging, _hover, _closing;
        private Point _down;
        private Forms.NotifyIcon _tray;
        private bool _menuFromTray;
        private readonly StartupShortcut _startup;
        private string Preferences { get { return Path.Combine(_salary.StorageDir, "XinTiao.ini"); } }
        private bool OnDesktop { get { return IsVisible && (_page == Page.Pet || _page == Page.Closet); } }

        internal MainWindow(string storageDir) : this(Environment.GetFolderPath(Environment.SpecialFolder.Startup,
            Environment.SpecialFolderOption.DoNotVerify), storageDir)
        {
            _keyboard = new KeyboardActivity(delegate { TypingPulse(AwakeNow()); });
            _readInput = LastInputStamp;
            _gardenPosition = delegate { return Mouse.GetPosition(PetLayer); };
            _wake.Tick += delegate { CheckActivity(DateTime.Now,AwakeNow()); };
        }

        internal MainWindow(string startupFolder, string storageDir)
        {
            _salary = new SalarySession(storageDir);
            _startup = new StartupShortcut(startupFolder);
            SourceInitialized += ExcludeFromAltTab;
            InitializeComponent();
            InitializePocket();
            InitializePageCursors();
            Character.MouseLeave += delegate { LeaveFigure(); };
            _gesture.Tick += Gesture_Tick;
            _patCursorTimer.Tick += PatCursor_Tick;
            _letter.Tick += Letter_Tick;
            _gardenClock.Tick += Garden_Tick;
            _chargeClock.Tick += delegate { RefreshCharge(); };
            SalaryBox.TextChanged += Estimate_Changed;
            WorkdaysBox.TextChanged += Estimate_Changed;
            HoursBox.TextChanged += Estimate_Changed;
            _motion = new PetAnimator(this);
            _albumClock.Tick += delegate { StopReplay(); };
            _salary.Earned += OnEarned;
            _clock.Tick += delegate
            {
                _salary.Tick();
                UpdateAmounts();
                var local=DateTime.Now;
                var now=AwakeNow();
                CheckActivity(local,now);
                TryDaily(local,now);
                TickBond(local,now);
            };
            _reaction.Tick += delegate
            {
                if (Resting) { _reaction.Stop(); UpdateChrome(); }
                else if (!Holding) FinishReaction();
            };
            _idle.Tick += Idle_Tick;
            _leave.Tick += delegate
            {
                _leave.Stop();
                _hover = PetLayer.IsMouseOver;
                UpdateChrome();
            };
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (_tray != null) return;
            RestorePreferences();
            InitializeTray();
            LoadBond(DateTime.Now);
            UpdateInteractionInput();
            _clock.Start();
            UpdateAmounts();
            _motion.Run(true);
            var local = DateTime.Now;
            var now = AwakeNow();
            _schedule.Contact(now);
            if (TryDaily(local,now)) return;
            if (CompanionSchedule.GreetingAt(local) != DailyAction.None) Resume();
            else React(Pose.Greet, _salary.Working ? "回来啦，继续陪你！" : "你好呀，今天也一起吧！", 2100);
        }

        private void UpdateAmounts()
        {
            _schedule.SetWorking(_salary.Working, AwakeNow());
            string error = _salary.TakeStorageError();
            if (error != null) ShowWarning(error);
            string next = _salary.Working ? "下班" : "开始上班";
            WorkGlyph.Data = _salary.Working ? StopGlyph : StartGlyph;
            StatusDot.Fill = _salary.Working ? WorkingBrush : RestBrush;
            WorkLabel.Text = next;
            Amount.Text = "¥" + _salary.Today.ToString("N2");
            Status.Text = _salary.Working ? "上班中" : "休息中";
            Balance.ToolTip = _salary.WorkTitle() + "    累计 ¥" + _salary.Total.ToString("N2") + "    每秒 ¥" + _salary.Rate.ToString("N4");
            JournalSummary.Text = "今日 ¥" + _salary.Today.ToString("N2") + "   ·   累计 ¥" + _salary.Total.ToString("N2")
                + Environment.NewLine + _salary.WorkTitle() + "   ·   每秒 ¥" + _salary.Rate.ToString("N4");
            if (_page == Page.Pay) RefreshPay();
            if (PetLayer.ContextMenu.IsOpen) RefreshPocketAmounts();
        }

        // Extend only the transparent area above the desktop. Keep the original
        // 388-unit interaction stage, foot position and saved screen anchor.
        private int _headroomPixels;
        private NativeRect? PrepareDesktop()
        {
            // Keep the transparent headroom through panel switches. Moving the layered
            // window would briefly present the previous page at the new origin.
            if (_page != Page.Pet) return null;
            double space = _outfit == CampusAct.Outfit ? 64 : 0;
            if (PetLayer.Margin.Top == space) return null;
            NativeRect rect;
            if (!GetWindowRect(new WindowInteropHelper(this).Handle, out rect)) return null;
            rect.Top += _headroomPixels;
            _headroomPixels = (int)Math.Round(space * PresentationSource.FromVisual(this).CompositionTarget.TransformToDevice.M22);
            Board.Margin = PetLayer.Margin = new Thickness(0, space, 0, 0);
            rect.Top -= _headroomPixels;
            return rect;
        }

        private void ApplyDesktopBounds(NativeRect? bounds)
        {
            if (!bounds.HasValue) return;
            var rect = bounds.Value;
            var area = Forms.Screen.FromRectangle(Drawing.Rectangle.FromLTRB(rect.Left, rect.Top, rect.Right, rect.Bottom)).WorkingArea;
            SetPageBounds(new WindowInteropHelper(this).Handle, area, rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top);
        }

        // WM_SIZE can render synchronously. Move and resize only once, with the target page ready.
        private static void SetPageBounds(IntPtr hwnd, Drawing.Rectangle area, int x, int y, int width, int height)
        {
            x = Math.Max(area.Left, Math.Min(x, area.Right - width));
            y = Math.Max(area.Top, Math.Min(y, area.Bottom - height));
            const uint noZOrderOrActivation = 0x0004 | 0x0010;
            SetWindowPos(hwnd, IntPtr.Zero, x, y, width, height, noZOrderOrActivation);
        }

        private void UpdateChrome()
        {
            // Partial energy can decay over idle/work. Never cover a different action.
            bool chargePose=_interaction!=null && (_interaction.Collecting || _interaction.Kind==InteractionKind.Charge);
            if (_chargeClock.IsEnabled && !chargePose &&
                (_charge.Full || _reaction.IsEnabled || _bondAct!=null || _away || _playingIdle || _dragging))
                ClearCharge();
            bool controls = _page == Page.Pet && !_dragging && _hover;
            Dock.Visibility = controls ? Visibility.Visible : Visibility.Collapsed;
            bool notice = _noticeSeconds>0 && !_reaction.IsEnabled && !_away && !_pressed && !_playingIdle;
            bool speak = (_reaction.IsEnabled || PlayingIdleBond) && Words.Text.Length > 0;
            Caption.Visibility = _page == Page.Pet && !_dragging && (controls || notice || speak)
                ? Visibility.Visible : Visibility.Collapsed;
            bool highEffects = _bondAct!=null || GardenBusy || (_interaction!=null && _interaction.Collecting);
            Caption.Margin = new Thickness(0,(highEffects ? 4 : 11)-PetLayer.Margin.Top,0,0);
            Chat.Visibility = speak ? Visibility.Visible : Visibility.Collapsed;
            Chat.Margin = new Thickness(14,_bondAct==null ? 7 : 3,14,_bondAct==null ? 7 : 3);
            Balance.Visibility = speak || notice ? Visibility.Collapsed : Visibility.Visible;
            BondNotice.Visibility = notice ? Visibility.Visible : Visibility.Collapsed;
            BondReply.Visibility = _bondAct!=null && !PlayingIdleBond && !_bondAct.Replied ? Visibility.Visible : Visibility.Collapsed;
        }

        private void Pet_Enter(object sender, MouseEventArgs e)
        {
            _leave.Stop();
            _hover = true;
            UpdateChrome();
        }

        private void Pet_Leave(object sender, MouseEventArgs e)
        {
            if (_pressed && !Character.IsMouseCaptured) EndPress();
            _leave.Stop();
            _leave.Start();
        }

        private void ShowPage(Page page)
        {
            if (_page==Page.Pet && page!=Page.Pet) SaveBond();
            _noticeSeconds=0;
            bool leavingAlbum = _page == Page.Journal && page != Page.Journal;
            _schedule.Contact(AwakeNow());
            _daily = DailyAction.None;
            _page = page;
            if (leavingAlbum) CloseAlbum();
            var desktop = PrepareDesktop();
            UpdateInteractionInput();
            _reaction.Stop();
            StopAmbient();
            _leave.Stop();
            _pending.Clear();
            _pressed = false;
            _hover = false;
            bool choosing = page == Page.Closet;
            // Keep the original surface underneath the book, ready to reveal on close.
            PetLayer.IsHitTestVisible = page != Page.Journal;
            PetLayer.Visibility = page == Page.Pet || page == Page.Journal || choosing ? Visibility.Visible : Visibility.Collapsed;
            Board.Visibility = page == Page.Pet || page == Page.Journal ? Visibility.Collapsed : Visibility.Visible;
            PayPanel.Visibility = page == Page.Pay ? Visibility.Visible : Visibility.Collapsed;
            Settings.Visibility = page == Page.Settings ? Visibility.Visible : Visibility.Collapsed;
            CompanionPanel.Visibility = page == Page.Companion ? Visibility.Visible : Visibility.Collapsed;
            BondPanel.Visibility = page == Page.Bond ? Visibility.Visible : Visibility.Collapsed;
            CompanionLink.Visibility = page == Page.Settings || page == Page.Pay ? Visibility.Visible : Visibility.Collapsed;
            Closet.Visibility = choosing ? Visibility.Visible : Visibility.Collapsed;
            if (!choosing)
            {
                Character.ClearValue(MarginProperty);
                Character.Width = 192;
                Character.Height = 228;
                Sparkles.ClearValue(MarginProperty);
            }
            _motion.Run(OnDesktop);
            if (page == Page.Pet) { MeetToday(DateTime.Now); Resume(); }
            else OpenPanel(page);
            ApplyDesktopBounds(desktop);
            _hover = PetLayer.IsMouseOver;
            UpdateChrome();
        }

        private void Resume()
        {
            _daily = DailyAction.None;
            _reaction.Stop();
            StopAmbient();
            if (!OnDesktop || _page != Page.Pet || _dragging) return;
            if (_pending.Count > 0)
            {
                var reward = _pending.Dequeue();
                React(Pose.Reward, reward.Title, (int)(reward.Seconds * 1000), reward.Entry, reward.Subtitle);
                return;
            }
            if (_away && _awayEnabled)
            {
                PlayInteraction(InteractionKind.Away,false);
                if (_restShown)
                {
                    // A reward interrupted a rest that already spoke.
                    _reaction.Stop();
                    UpdateChrome();
                }
                _restShown=true;
                return;
            }
            if (_welcomePending)
            {
                _welcomePending=false;
                PlayInteraction(InteractionKind.Back,false);
                return;
            }
            Words.Text = "";
            Gift.Content = null;
            RewardName.Visibility = Visibility.Collapsed;
            _motion.Show(_outfit, _salary.Working ? Pose.Work : Pose.Idle);
            _idle.Interval = TimeSpan.FromSeconds(_random.Next(15, 29));
            if (!_away) _idle.Start();
            _hover = PetLayer.IsMouseOver;
            UpdateChrome();
        }

        private void React(Pose pose, string message, int milliseconds, SalarySession.JournalEntry entry = null, string subtitle = null, DailyAction daily = DailyAction.None)
        {
            if (_page != Page.Pet || !IsVisible || _dragging) return;
            StopAmbient();
            _reaction.Stop();
            Words.Text = message;
            Words.FontSize = 14;
            Gift.Content = entry == null ? null : RewardIcon.Create(entry.Item);
            Gift.Visibility = RewardName.Visibility = entry == null ? Visibility.Collapsed : Visibility.Visible;
            Chat.ToolTip = subtitle;
            _daily = daily;
            if (daily != DailyAction.None)
            {
                _motion.Accompany(_outfit,daily);
            }
            else if (entry != null)
            {
                _motion.Receive(_outfit, entry.Item.Name, milliseconds / 1000.0, entry.Cumulative || entry.Line.StartsWith("s"));
                RewardName.Text = message;
                Words.Text = _motion.CurrentReward.Line;
                if (Words.Text.Length > 16) Words.FontSize = 13;
            }
            else
            {
                if (_outfit == CampusAct.Outfit && (pose == Pose.Greet || pose == Pose.Heart))
                    milliseconds = CampusAct.For(pose).Duration;
                _motion.Show(_outfit, pose, true);
                if (message.Length != 0) _motion.React(pose);
            }
            _reaction.Interval = TimeSpan.FromMilliseconds(milliseconds);
            _reaction.Start();
            UpdateChrome();
        }

        private void StopAmbient()
        {
            _idle.Stop();
            if (_playingIdle || _interaction != null || _bondAct!=null) _motion.EndIllustration();
            if (_bondAct!=null) { _bondAct.Finished=true; _bondAct=null; }
            EndInteraction();
            _playingIdle = false;
        }

        // All idle decks and passive bond clips finish here. They never
        // reserve the reaction timer used by gestures and scheduled reminders.
        private void Idle_Tick(object sender, EventArgs e)
        {
            if (!_idle.IsEnabled || _away || _closing || !IsVisible || _page != Page.Pet || _dragging || _reaction.IsEnabled) return;
            if (_playingIdle) { Resume(); return; }
            if (_hover || _pressed || PetLayer.ContextMenu.IsOpen || _pending.Count != 0) return;

            ClearCharge();
            _playingIdle = true;
            if (_outfit == CampusAct.Outfit)
            {
                var clip = _campusIdle.Next(_random);
                _motion.PlayCampusIdle(clip);
                _idle.Interval = TimeSpan.FromMilliseconds(clip.Duration);
                return;
            }
            var act = (_outfit == "White" ? _whiteIdle : _redIdle).Next(_random);
            if (act == null)
            {
                _motion.Show(_outfit, _salary.Working ? Pose.Idle : Pose.Work, true);
                _idle.Interval = TimeSpan.FromMilliseconds(_salary.Working ? 6500 : 3700);
            }
            else
            {
                _motion.PlayIllustration(act.Figure,act);
                _idle.Interval = TimeSpan.FromMilliseconds(act.ReturnAt);
            }
        }

        private void OnEarned(SalarySession.Reward reward)
        {
            if (_closing || !IsVisible || reward.Entry == null) return;
            if (_page == Page.Journal) AlbumEarned(reward.Entry);
            if (_page != Page.Pet) return;
            _pending.Enqueue(reward);
            if ((!_reaction.IsEnabled || _daily != DailyAction.None || _interaction != null || _bondAct!=null) && !_dragging) Resume();
        }

        private void Pet_Down(object sender, MouseButtonEventArgs e)
        {
            DirectInput();
            StopHover();
            if (e.ChangedButton != MouseButton.Left || _dragging) return;
            ClearCharge();
            Character.CaptureMouse();
            var now=AwakeNow();
            _schedule.Contact(now);
            _down = e.GetPosition(this);
            _pressed = true;
            BeginPress(now);
            e.Handled = true;
        }

        internal static bool IsDrag(Vector distance)
        {
            return Math.Abs(distance.X) >= SystemParameters.MinimumHorizontalDragDistance ||
                   Math.Abs(distance.Y) >= SystemParameters.MinimumVerticalDragDistance;
        }

        private void Pet_Move(object sender, MouseEventArgs e)
        {
            if (!_pressed)
            {
                if (e.LeftButton == MouseButtonState.Released && e.RightButton == MouseButtonState.Released &&
                    e.MiddleButton == MouseButtonState.Released && e.XButton1 == MouseButtonState.Released &&
                    e.XButton2 == MouseButtonState.Released && Mouse.Captured == null)
                    ObservePointer(e.GetPosition(Sprite),AwakeNow());
                else StopHover();
                return;
            }
            if (e.LeftButton != MouseButtonState.Pressed || !IsDrag(e.GetPosition(this) - _down)) return;
            DragCharacter();
            e.Handled = true;
        }

        private void DragCharacter()
        {
            _gesture.Stop();
            _held = false;
            _pressed = false;
            Character.ReleaseMouseCapture();
            _dragging = true;
            if (_daily != DailyAction.None || _playingIdle || _interaction != null || _bondAct!=null)
            {
                _daily = DailyAction.None;
                _motion.Show(_outfit,Pose.Idle);
            }
            _reaction.Stop();
            StopAmbient();
            UpdateChrome();
            _motion.PickUp();
            try { if (Mouse.LeftButton == MouseButtonState.Pressed) DragMove(); }
            finally
            {
                _dragging = false;
                _motion.Land();
                if (_page == Page.Closet) PreviewDress(); else Resume();
                KeepOnScreen(null);
                SavePreferences();
            }
        }

        private void Pet_LostCapture(object sender, MouseEventArgs e)
        {
            if (_pressed) EndPress();
        }

        private void Pet_Up(object sender, MouseButtonEventArgs e)
        {
            if (!_pressed) return;
            bool tap = !IsDrag(e.GetPosition(this) - _down);
            if (tap && WaitingForHold && AwakeNow()-_pressStart>=_gesture.Interval)
                StartHold();
            if (EndPress())
            {
                if (tap) CreditGesture();
                tap=false;
            }
            Character.ReleaseMouseCapture();
            if (tap)
            {
                if (_page == Page.Closet) ShowPage(Page.Pet);
                else if (_daily != DailyAction.None) AnswerDaily(_daily);
                else if (_motion.CurrentReward == null && _pending.Count == 0) PlayTap();
            }
            e.Handled = true;
        }

        private static readonly string[] Likes = { "分你一颗心！", "嘿嘿，收到啦！", "今天也辛苦啦。", "我一直在呀！" };

        private void PlayTap()
        {
            ActionDeck<Pose> deck = _outfit == CampusAct.Outfit ? _campusTaps : _outfit == "White" ? _whiteTaps : _redTaps;
            Pose pose = deck.Next(_random);
            if (pose == Pose.Chase || pose == Pose.Bloom)
            {
                // These taps earn only their completion credit, never an extra gesture point.
                StartGarden(pose == Pose.Chase ? InteractionKind.Chase : InteractionKind.Bloom);
                return;
            }
            CreditGesture();
            var clip = _outfit == CampusAct.Outfit ? CampusAct.For(pose) : null;
            if (pose == Pose.Heart) React(pose, Likes[_random.Next(Likes.Length)], 2200);
            else if (clip != null) React(pose, clip.Line, clip.Duration);
            else React(pose, TapAct.For(pose).Line, TapAct.Duration);
        }

        private void Wave_Click(object sender, RoutedEventArgs e)
        {
            if (_page != Page.Pet) ShowPage(Page.Pet);
            React(Pose.Greet, "嗨，我在这儿！", 2300);
        }

        private void UpdateOutfit()
        {
            ApplyDesktopBounds(PrepareDesktop());
            OutfitAction.Header = _outfit == CampusAct.Outfit ? "记笔记" : _outfit == "White" ? "翻一页书" : "送一束花";
            OutfitAction.Icon = FindResource(_outfit == CampusAct.Outfit ? "CampusNotebook" :
                _outfit == "Red" ? "PocketBouquet" : "PocketPages");
            var portrait = new Uri("/XinTiao;component/Assets/Tray/" + _outfit + ".ico", UriKind.Relative);
            var previous = _tray.Icon;
            using (var stream = Application.GetResourceStream(portrait).Stream)
                _tray.Icon = new Drawing.Icon(stream, Forms.SystemInformation.SmallIconSize);
            if (previous != null) previous.Dispose();
        }

        private void OutfitAction_Click(object sender, RoutedEventArgs e)
        {
            if (_page != Page.Pet) ShowPage(Page.Pet);
            if (_outfit == CampusAct.Outfit) React(Pose.Work, "这页笔记，我们一起写。", CampusAct.For(Pose.Work).Duration);
            else if (_outfit == "White") React(Pose.Work, "再读一页吧。", 3400);
            else React(Pose.Reward, "这束花送给你！", 2800);
        }

        private void Closet_Click(object sender, RoutedEventArgs e) { ShowPage(Page.Closet); }
        private void Pay_Click(object sender, RoutedEventArgs e) { ShowPage(Page.Pay); }
        private void Back_Click(object sender, RoutedEventArgs e) { ShowPage(Page.Pet); }
        private void Journal_Click(object sender, RoutedEventArgs e) { ShowPage(Page.Journal); }

        private void PreviewDress()
        {
            // The live figure moves to a different card. Never draw the old dress there.
            _motion.Show(_outfit, Pose.Idle, immediate: true);
            Words.Text = "";
            Gift.Visibility = Visibility.Collapsed;
            Chat.ToolTip = null;
            PlaceInCloset();
            UpdateChrome();
        }

        private void Dress_Click(object sender, RoutedEventArgs e)
        {
            _outfit = (string)((Button)sender).Tag;
            UpdateOutfit();
            PreviewDress();
            _motion.React(Pose.Idle);
            SavePreferences();
        }

        private void Work_Click(object sender, RoutedEventArgs e)
        {
            DirectInput();
            if (_salary.Salary <= 0) { Settings_Click(sender, e); return; }
            if (_page != Page.Pet) ShowPage(Page.Pet);
            if (_salary.Working)
            {
                _salary.StopWorking();
                _pending.Clear();
                React(_outfit == "White" ? Pose.Rest : Pose.Greet, "辛苦啦，收工！", 2400);
            }
            else
            {
                _salary.StartWorking();
                React(Pose.Greet, "开工啦，我陪你。", 2100);
            }
            UpdateAmounts();
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            if (!IsVisible) ShowFromTray();
            ShowPage(Page.Settings);
            SalaryBox.Text = _salary.Salary > 0 ? _salary.Salary.ToString("0.##") : "";
            WorkdaysBox.Text = _salary.Workdays.ToString("0.##");
            HoursBox.Text = _salary.Hours.ToString("0.##");
            InputError.Text = "";
            UpdateEstimate();
            SalaryBox.Focus();
            SalaryBox.SelectAll();
        }

        private static bool Number(string text, double max, out double value)
        {
            const NumberStyles style = NumberStyles.Float | NumberStyles.AllowThousands;
            return (double.TryParse(text, style, CultureInfo.CurrentCulture, out value) ||
                    double.TryParse(text, style, CultureInfo.InvariantCulture, out value)) && value > 0 && value <= max;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string error = ConfigureSalary(SalaryBox,WorkdaysBox,HoursBox);
            if (error != null) { InputError.Text = error; return; }
            ShowPage(Page.Pet);
            UpdateAmounts();
            React(Pose.Greet, "开工啦，我陪你。", 2100);
        }

        private void ApplyReset(bool total)
        {
            try { _salary.Reset(total); }
            catch (IOException error) { ShowWarning(error.Message); }
            catch (UnauthorizedAccessException error) { ShowWarning(error.Message); }
            ShowPage(Page.Pet);
            UpdateAmounts();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (_page == Page.Journal && (e.Key == Key.PageUp || e.Key == Key.PageDown))
            {
                TurnPage(e.Key == Key.PageUp ? -1 : 1);
                e.Handled = true;
            }
            if (e.Key == Key.Escape && _page != Page.Pet) { ShowPage(Page.Pet); e.Handled = true; }
        }

        private void Pin_Click(object sender, RoutedEventArgs e) { Topmost = PinMenu.IsChecked; SavePreferences(); }

        private void RefreshStartup()
        {
            try
            {
                StartupMenu.IsChecked = _startup.Enabled;
                StartupMenu.IsEnabled = true;
                StartupMenu.ToolTip = "登录当前 Windows 账户时自动打开桌宠";
            }
            catch (Exception error)
            {
                StartupMenu.IsChecked = false;
                StartupMenu.IsEnabled = false;
                StartupMenu.ToolTip = error.Message;
            }
        }

        private void Startup_Click(object sender, RoutedEventArgs e)
        {
            try { _startup.Enabled = StartupMenu.IsChecked; }
            catch (Exception error)
            {
                RefreshStartup();
                ShowWarning(error.Message, "无法更改开机自启动");
            }
        }

        private void Hide_Click(object sender, RoutedEventArgs e)
        {
            SaveBond();
            if (_page == Page.Journal) StopReplay();
            if (_albumWindow != null) _albumWindow.Hide();
            _daily = DailyAction.None;
            _motion.Run(false);
            StopAmbient();
            _reaction.Stop();
            _pending.Clear();
            Hide();
            UpdateInteractionInput();
        }
        private void Exit_Click(object sender, RoutedEventArgs e) { Close(); }
        internal void RevealExisting()
        {
            if (_closing) return;
            if (!IsVisible) { ShowFromTray(); return; }
            // Leave the current journal page, replay or unsaved form intact.
            var active = _albumWindow != null && _albumWindow.IsVisible ? _albumWindow : this;
            if (active.WindowState == WindowState.Minimized) active.WindowState = WindowState.Normal;
            active.Activate();
        }

        private void ShowFromTray()
        {
            // A tray popup can own focus while the pet is hidden. Close it
            // before restoring the owner so it cannot cover the chosen panel.
            PetLayer.ContextMenu.IsOpen = false;
            if (!IsVisible) Show();
            WindowState = WindowState.Normal;
            Activate();
            ShowPage(Page.Pet);
            KeepOnScreen(null);
        }

        private void InitializeTray()
        {
            _tray = new Forms.NotifyIcon { Text = "XinTiao" };
            UpdateOutfit();
            _tray.MouseUp += Tray_MouseUp;
            _tray.DoubleClick += delegate { ShowFromTray(); };
            _tray.Visible = true;
        }

        private void Reveal_Click(object sender, RoutedEventArgs e) { ShowFromTray(); }

        // ShowInTaskbar alone leaves a borderless WPF window eligible for Alt+Tab.
        // Set the shell style before first show, preserving focus, transparency and pinning.
        private static void ExcludeFromAltTab(object sender, EventArgs e)
        {
            const int GWL_EXSTYLE = -20, WS_EX_TOOLWINDOW = 0x80, WS_EX_APPWINDOW = 0x40000;
            var hwnd = new WindowInteropHelper((Window)sender).Handle;
            int style = GetWindowLong(hwnd, GWL_EXSTYLE);
            if (style == 0 && Marshal.GetLastWin32Error() != 0) return;
            SetWindowLong(hwnd, GWL_EXSTYLE, (style | WS_EX_TOOLWINDOW) & ~WS_EX_APPWINDOW);
        }

        // Extended window styles are 32-bit flags on both x86 and x64.
        [DllImport("user32.dll", EntryPoint="GetWindowLongW", SetLastError=true)]
        private static extern int GetWindowLong(IntPtr hwnd, int index);
        [DllImport("user32.dll", EntryPoint="SetWindowLongW")]
        private static extern int SetWindowLong(IntPtr hwnd, int index, int value);
        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr handle, out NativeRect rect);
        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr handle, IntPtr after, int x, int y, int w, int h, uint flags);
        [StructLayout(LayoutKind.Sequential)]
        private struct NativeRect { public int Left, Top, Right, Bottom; }

        // Store virtual-screen device pixels. WPF DIPs vary across monitors.
        private void KeepOnScreen(Drawing.Point? position)
        {
            var hwnd = new WindowInteropHelper(this).Handle;
            NativeRect bounds;
            if (!GetWindowRect(hwnd, out bounds)) return;
            int width = bounds.Right - bounds.Left, height = bounds.Bottom - bounds.Top;
            var point = position ?? new Drawing.Point(bounds.Left, bounds.Top);
            var area = Forms.Screen.FromRectangle(new Drawing.Rectangle(point.X, point.Y, width, height)).WorkingArea;
            int x = Math.Max(area.Left, Math.Min(point.X, area.Right - width));
            int y = Math.Max(area.Top, Math.Min(point.Y, area.Bottom - height));
            if (x != bounds.Left || y != bounds.Top) SetWindowPos(hwnd, IntPtr.Zero, x, y, 0, 0, 0x0015);
        }

        private void RestorePreferences()
        {
            if (!File.Exists(Preferences)) return;
            try
            {
                string[] prefs = File.ReadAllLines(Preferences);
                _schedule.Restore(prefs,_salary.Working,AwakeNow());
                _bondIdle.Restore(prefs);
                if (prefs.Contains("outfit=JK")) _outfit = CampusAct.Outfit;
                else if (prefs.Contains("outfit=White")) _outfit = "White";
                _patEnabled = !prefs.Contains("headPat=0");
                _cheekEnabled = !prefs.Contains("cheek=0");
                _nearEnabled = !prefs.Contains("near=0");
                _holdEnabled = !prefs.Contains("hold=0");
                _typingEnabled = !prefs.Contains("typingCompanion=0");
                _awayEnabled = !prefs.Contains("awayRest=0");
                _backEnabled = !prefs.Contains("welcomeBack=0");
                _chargeEnabled = !prefs.Contains("patCharge=0");
                foreach (int minutes in AwayIntervals)
                    if (prefs.Contains("awayMinutes="+minutes)) _awayMinutes=minutes;
                PinMenu.IsChecked = Topmost = !prefs.Contains("topmost=0");
                int left, top;
                string pos = prefs.FirstOrDefault(s => s.StartsWith("position="));
                if (pos != null)
                {
                    var coords = pos.Substring(9).Split(',');
                    if (coords.Length == 2 && int.TryParse(coords[0], out left) && int.TryParse(coords[1], out top))
                        KeepOnScreen(new Drawing.Point(left, top));
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        private void SavePreferences()
        {
            NativeRect rect;
            if (!GetWindowRect(new WindowInteropHelper(this).Handle, out rect)) return;
            rect.Top += _headroomPixels;
            try
            {
                File.WriteAllLines(Preferences, new[] { "outfit=" + _outfit, "topmost=" + (Topmost ? "1" : "0"),
                    "headPat=" + (_patEnabled ? "1" : "0"), "typingCompanion=" + (_typingEnabled ? "1" : "0"),
                    "cheek=" + (_cheekEnabled ? "1" : "0"), "near=" + (_nearEnabled ? "1" : "0"),
                    "hold=" + (_holdEnabled ? "1" : "0"),
                    "awayRest=" + (_awayEnabled ? "1" : "0"), "welcomeBack=" + (_backEnabled ? "1" : "0"),
                    "awayMinutes=" + _awayMinutes,
                    "patCharge=" + (_chargeEnabled ? "1" : "0"),
                    _bondIdle.Preference(),
                    "position=" + rect.Left + "," + rect.Top }.Concat(_schedule.Preferences(AwakeNow())));
            }
            catch (IOException error) { ShowWarning(error.Message); }
            catch (UnauthorizedAccessException error) { ShowWarning(error.Message); }
        }

        private void ShowWarning(string message, string title = "本地存档读写失败")
        {
            if (_tray != null && !_closing) _tray.ShowBalloonTip(3000, title, message, Forms.ToolTipIcon.Warning);
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            base.OnClosing(e);
            if (e.Cancel || _closing) return;
            _closing = true;
            UpdateInteractionInput();
            PetLayer.ContextMenu.IsOpen = false;
            StopReplay();
            _clock.Stop(); StopAmbient(); _reaction.Stop(); _leave.Stop();
            _motion.Run(false);
            _salary.Earned -= OnEarned;
            _salary.Close();
            SaveBond();
            SavePreferences();
        }

        protected override void OnClosed(EventArgs e)
        {
            if (_tray != null)
            {
                _tray.Visible = false;
                _tray.MouseUp -= Tray_MouseUp;
                if (_tray.Icon != null) _tray.Icon.Dispose();
                _tray.Dispose();
            }
            _patCursorTimer.Stop();
            if (_petCursors != null) _petCursors.Dispose();
            base.OnClosed(e);
        }
    }
}
