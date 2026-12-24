using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using Forms = System.Windows.Forms;
using Entry = XinTiao.SalarySession.JournalEntry;

namespace XinTiao
{
    public partial class MainWindow
    {
        private const int CardsPerPage = 6;
        private readonly DispatcherTimer _albumClock = new DispatcherTimer();
        private Window _albumWindow;
        private bool _legacy;
        private string _filter;
        private int _sheet;
        private List<Entry> _oldEntries;
        private List<AlbumCard> _collection, _cards;
        private AlbumCard _selected;

        // A catalogue entry is not a receipt. Only the log can set Count above zero.
        private sealed class AlbumCard
        {
            internal readonly Entry Record;
            internal readonly GiftBook Gift;
            internal readonly int Count;
            private ImageSource _picture;

            internal AlbumCard(Entry record, int count, GiftBook gift = null)
            {
                Record = record;
                Gift = gift;
                Count = count;
            }

            public bool Owned { get { return Count > 0; } }
            public string Title { get { return Owned ? Record.Item.Name : "未获得"; } }
            public ImageSource Picture
            {
                get
                {
                    // Decode the full-size sticker once when its page first becomes visible.
                    return _picture ?? (_picture = Gift == null ? RewardIcon.Get(Title) : PoseArt.Load(Gift.Art, "Gifts"));
                }
            }

            internal int Seconds { get { return Record.Cumulative ? 6 : 4; } }

            internal RewardAct Reaction()
            {
                return new RewardAct(Record.Item.Name, Seconds, Record.Line[0] != 'd');
            }
        }

        // Moving a visible layered HWND can present its old bitmap at the new origin.
        // Keep the pet in place and position a separate owned surface while it is hidden.
        private Window CreateAlbumWindow()
        {
            if (Journal.Parent == Content) ((Grid)Content).Children.Remove(Journal);
            var book = new Window
            {
                Owner = this, Title = "收获手帐", ShowInTaskbar = false, ShowActivated = ShowActivated,
                WindowStyle = WindowStyle.None, ResizeMode = ResizeMode.NoResize,
                AllowsTransparency = true, Background = Brushes.Transparent,
                WindowStartupLocation = WindowStartupLocation.Manual,
                Left = Left, Top = Top, Width = AlbumBook.Width, Height = AlbumBook.Height,
                Resources = Resources, FontFamily = FontFamily, Foreground = Foreground,
                Opacity = Opacity, Content = Journal
            };
            TextOptions.SetTextFormattingMode(book, TextOptions.GetTextFormattingMode(this));
            RenderOptions.SetBitmapScalingMode(book, BitmapScalingMode.HighQuality);
            book.SourceInitialized += ExcludeFromAltTab;
            book.PreviewKeyDown += Window_KeyDown;
            book.Closed += delegate
            {
                _albumWindow = null;
                if (_closing) return;
                book.Content = null;
                if (_page == Page.Journal) ShowPage(Page.Pet);
            };
            return book;
        }

        private void ShowAlbumWindow()
        {
            if (_albumWindow == null) _albumWindow = CreateAlbumWindow();
            if (_albumWindow.IsVisible) return;
            var hwnd = new WindowInteropHelper(this).Handle;
            NativeRect rect;
            if (!GetWindowRect(hwnd, out rect))
            {
                ShowPage(Page.Pet);
                return;
            }
            // Center on the 388-unit stage, excluding the JK bun.
            rect.Top += _headroomPixels;
            var area = Forms.Screen.FromHandle(hwnd).WorkingArea;
            Matrix dpi = PresentationSource.FromVisual(this).CompositionTarget.TransformToDevice;
            double width = AlbumBook.Width * dpi.M11, height = AlbumBook.Height * dpi.M22;
            double scale = Math.Min(1, Math.Min(area.Width / width, area.Height / height));
            int w = (int)Math.Round(width * scale), h = (int)Math.Round(height * scale);
            int x = (int)Math.Round((rect.Left + rect.Right - w) / 2.0);
            int y = (int)Math.Round((rect.Top + rect.Bottom - h) / 2.0);
            var book = new WindowInteropHelper(_albumWindow).EnsureHandle();
            SetPageBounds(book, area, x, y, w, h);
            Journal.Visibility = Visibility.Visible;
            _albumWindow.Show();
        }

        private void CloseAlbum()
        {
            // A hidden layered window can still present the previous replay on its next Show.
            // Release its surface but keep the XAML controls and cached artwork.
            if (_albumWindow != null) _albumWindow.Close();
            Journal.Visibility = Visibility.Collapsed;
            StopReplay();
            Stamps.Children.Clear();
            LargeArt.Content = null;
            _selected = null;
            _cards = _collection = null;
            _oldEntries = null;
        }

        private void OpenAlbum()
        {
            _oldEntries = _salary.Journal.Where(e => !GiftBook.IsCurrent(e.Line)).Reverse().ToList();
            _collection = ReadCollection();
            LegacyToggle.Visibility = _oldEntries.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
            _legacy = false;
            ResetAlbumFilter();
            ShowAlbumWindow();
        }

        private List<AlbumCard> ReadCollection()
        {
            var counts = _salary.Journal.Where(e => GiftBook.IsCurrent(e.Line))
                .GroupBy(e => e.Line).ToDictionary(g => g.Key, g => g.Count());
            return GiftBook.Catalog.Select(gift =>
            {
                Entry record = gift.Entry();
                int count;
                counts.TryGetValue(record.Line, out count);
                return new AlbumCard(record, count, gift);
            }).ToList();
        }

        private void Legacy_Click(object sender, RoutedEventArgs e)
        {
            _legacy = !_legacy;
            ResetAlbumFilter();
        }

        private void ResetAlbumFilter()
        {
            AlbumHeading.Text = _legacy ? "旧藏手帐" : "收藏图鉴";
            LegacyToggle.Content = _legacy ? "回图鉴" : "旧藏 · " + _oldEntries.Count;
            LegacyToggle.ToolTip = _legacy ? "查看新版收藏图鉴" : "查看旧版手帐中的全部收获";
            if (AllItems.IsChecked == true) Filter_Checked(AllItems, null);
            else AllItems.IsChecked = true;
        }

        private bool MatchesFilter(Entry record)
        {
            return _filter.Length == 0 || record.Line[0] == _filter[0];
        }

        private void Filter_Checked(object sender, RoutedEventArgs e)
        {
            _filter = (string)((RadioButton)sender).Tag;
            // Legacy milk tea, for instance, can come from two tracks. Group
            // after filtering, and replay the most recent matching receipt.
            _cards = _legacy
                ? _oldEntries.Where(MatchesFilter).GroupBy(r => r.Item.Name)
                    .Select(g => new AlbumCard(g.First(), g.Count())).ToList()
                : _collection.Where(c => MatchesFilter(c.Record)).ToList();
            UpdateCollectionSize();
            int first = Math.Max(0, _cards.FindIndex(c => c.Owned));
            ShowSheet(first / CardsPerPage, first % CardsPerPage);
        }

        private void UpdateCollectionSize()
        {
            int receipts = _cards.Sum(c => c.Count), unlocked = _cards.Count(c => c.Owned);
            string totals = receipts + " 件 · " + unlocked + " 种";
            CollectionSize.Text = _legacy ? totals : "已收集 " + unlocked + " / " + _cards.Count;
            CollectionSize.ToolTip = totals;
        }

        private void AlbumEarned(Entry receipt)
        {
            // Update only the affected entry. An unrelated award must not turn
            // the page, steal the selection or interrupt a replay.
            int index = _collection.FindIndex(c => c.Record.Line == receipt.Line);
            if (index < 0) return;
            var before = _collection[index];
            var after = new AlbumCard(receipt, before.Count + 1, before.Gift);
            _collection[index] = after;
            int filtered = _cards.IndexOf(before);
            if (filtered < 0) return;
            _cards[filtered] = after;
            UpdateCollectionSize();
            int tile = filtered - _sheet * CardsPerPage;
            if (tile < 0 || tile >= Stamps.Children.Count) return;
            BindTile((Button)Stamps.Children[tile], after);
            if (_selected == before) ShowDetails(after);
        }

        private void ShowSheet(int page, int selection)
        {
            StopReplay();
            _sheet = page;
            int pages = (_cards.Count + CardsPerPage - 1) / CardsPerPage;
            PageNumber.Text = pages == 0 ? "暂无旧藏" : "第 " + (page + 1) + " 页  /  共 " + pages + " 页";
            PreviousPage.IsEnabled = page > 0;
            NextPage.IsEnabled = page + 1 < pages;
            Stamps.Children.Clear();
            foreach (var card in _cards.Skip(page * CardsPerPage).Take(CardsPerPage))
            {
                var tile = new Button { Style = (Style)FindResource("AlbumTile") };
                BindTile(tile, card);
                tile.Click += Tile_Click;
                Stamps.Children.Add(tile);
            }
            EmptyJournal.Visibility = pages == 0 ? Visibility.Visible : Visibility.Collapsed;
            AlbumDetails.Visibility = pages == 0 ? Visibility.Collapsed : Visibility.Visible;
            if (pages > 0) ShowDetails(_cards[page * CardsPerPage + selection]);
            else { _selected = null; LargeArt.Content = null; }
        }

        private static void BindTile(Button tile, AlbumCard card)
        {
            tile.Content = card;
            string label = card.Owned ? card.Title + " × " + card.Count : "未获得 · 查看获取提示";
            tile.ToolTip = label;
            System.Windows.Automation.AutomationProperties.SetName(tile, label);
        }

        private void TurnPage(int delta)
        {
            int next = _sheet + delta;
            if (next >= 0 && next * CardsPerPage < _cards.Count) ShowSheet(next, 0);
        }

        private void Page_Click(object sender, RoutedEventArgs e)
        {
            TurnPage(sender == NextPage ? 1 : -1);
        }

        private void Album_Wheel(object sender, MouseWheelEventArgs e)
        {
            if (e.Delta != 0) TurnPage(e.Delta > 0 ? -1 : 1);
            e.Handled = true;
        }

        private void Tile_Click(object sender, RoutedEventArgs e)
        {
            StopReplay();
            ShowDetails((AlbumCard)((Button)sender).Content);
        }

        private string AcquisitionHint(Entry record)
        {
            if (record.Line[0] == 's') return "上班时每隔 40～90 分钟，\n随机送出一份小惊喜。";
            if (!record.Cumulative)
                return "开工 3～5 分钟送出第一份，\n之后约每 35 分钟送一份。";
            int index = int.Parse(record.Line.Split('@')[0].Substring(1));
            double amount = SalarySession.MilestoneAmount(index);
            string target = "¥" + amount.ToString("N0");
            if (_salary.Claimed(index)) return "这一档的纪念品已领取，\n不会重复发放。";
            if (_salary.Total >= amount) return "累计收入已达到 " + target + "，\n上班时会为你错开送到。";
            return "累计收入达到 " + target + " 后，\n就能收到这份纪念品啦。";
        }

        private static string AlbumDialogue(string words)
        {
            // Break at a pause instead of leaving a single character on line two.
            if (words.Length < 14) return words;
            int pause = words.IndexOfAny(new[] { '，', '。', '！', '？' }, 4);
            return pause >= 0 && pause < words.Length - 2 ? words.Insert(pause + 1, "\n") : words;
        }

        private void ShowDetails(AlbumCard card)
        {
            _selected = card;
            foreach (Button tile in Stamps.Children) Selector.SetIsSelected(tile, tile.Content == card);
            CardNumber.Text = _legacy ? "旧藏" : "No. " + card.Gift.Art.PadLeft(3, '0');
            LargeArt.Content = card;
            CountHeart.Visibility = card.Owned ? Visibility.Visible : Visibility.Collapsed;
            CollectedCount.Text = card.Owned ? "已收获 × " + card.Count : "未获得";
            CardTitle.Text = card.Owned ? card.Title : "神秘藏品";
            char source = card.Record.Line[0];
            CardSeries.Text = source == 'd' ? "给你留了一份" : source == 's' ? "口袋里的小奇迹" : "和你一起的四季";
            CardWords.Text = !card.Owned ? AcquisitionHint(card.Record)
                : AlbumDialogue(_legacy ? card.Reaction().Line : card.Gift.Dialogue);
            bool campus = !_legacy && _outfit == CampusAct.Outfit;
            BookPortrait.Tag = campus ? CampusAct.Outfit : null;
            BookPortrait.Source = campus
                ? (card.Owned ? CampusAct.Portraits.Found : CampusAct.Portraits.Searching)
                : _motion.IllustratedPose(_outfit, card.Owned ? Pose.Shy : Pose.Butterfly).Art;
            if (!_albumClock.IsEnabled) SetReplayButton(false);
        }

        private void SetReplayButton(bool playing)
        {
            bool owned = _selected != null && _selected.Owned;
            AlbumReplay.IsEnabled = owned;
            ReplayLabel.Text = playing ? "返回大图" : owned ? "回放动画" : "获得后可回放";
            PlayMark.Visibility = owned && !playing ? Visibility.Visible : Visibility.Collapsed;
            System.Windows.Automation.AutomationProperties.SetName(AlbumReplay, ReplayLabel.Text);
        }

        private void Replay_Click(object sender, RoutedEventArgs e)
        {
            if (_albumClock.IsEnabled) { StopReplay(); return; }
            if (_page != Page.Journal || _selected == null || !_selected.Owned) return;
            var act = _selected.Reaction();
            LargeArt.Visibility = Visibility.Collapsed;
            // Keep all three figures at 226. The bun fits between the number
            // and count when the latter uses a compact badge during JK replay.
            if (_outfit == CampusAct.Outfit)
            {
                AlbumCount.MaxWidth = 70;
                AlbumCount.Padding = new Thickness(5,0,5,0);
            }
            AlbumSprite.Visibility = Visibility.Visible;
            AlbumSprite.Run(true);
            _motion.ShowReward(AlbumSprite, _outfit, act);
            SetReplayButton(true);
            _albumClock.Interval = TimeSpan.FromSeconds(_selected.Seconds);
            _albumClock.Start();
        }

        private void StopReplay()
        {
            if (!_albumClock.IsEnabled) return;
            _albumClock.Stop();
            AlbumSprite.Run(false);
            AlbumSprite.Visibility = Visibility.Collapsed;
            AlbumCount.ClearValue(MaxWidthProperty);
            AlbumCount.Padding = new Thickness(12,0,12,0);
            LargeArt.Visibility = Visibility.Visible;
            SetReplayButton(false);
        }
    }
}
