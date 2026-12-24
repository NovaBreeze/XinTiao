using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using Drawing = System.Drawing;
using Forms = System.Windows.Forms;

namespace XinTiao
{
    public partial class MainWindow
    {
        private readonly DispatcherTimer _peekTimer = new DispatcherTimer { Interval=TimeSpan.FromMilliseconds(250) };
        private MenuItem _hoverItem, _ownerItem;
        private FrameworkElement _sidePage;
        private bool _leftSide, _peek, _draft, _dirty, _resetTotal;
        private List<AlbumCard> _owned;
        private AlbumCard _stamp;
        private int _ownedPage, _journalSize;
        private ContextMenu Pocket { get { return PetLayer.ContextMenu; } }

        private void InitializePocket()
        {
            foreach (var row in Pocket.Items.OfType<MenuItem>().Where(i=>(string)i.Tag=="Side"))
            {
                row.MouseEnter += delegate(object sender,MouseEventArgs args) {
                    CancelPeek();
                    _hoverItem=(MenuItem)sender;
                    _peekTimer.Start();
                };
                row.MouseLeave += delegate { CancelPeek(); };
            }
            _peekTimer.Tick += delegate {
                var item=_hoverItem;
                CancelPeek();
                if (item!=null && item.IsMouseOver && Pocket.IsOpen) OpenSection(item,true,false);
            };
            Pocket.AddHandler(ScrollViewer.ScrollChangedEvent,new ScrollChangedEventHandler(Pocket_Scrolled));
            PocketSide.SizeChanged += delegate { AlignSide(); };
        }

        private void CancelPeek()
        {
            _peekTimer.Stop();
            _hoverItem=null;
        }

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr handle);

        // All rows, forms and pages share the same popup, capture and focus scope.
        // Reserve space once, so opening a long page cannot move the parent row.
        private void PrepareMenu(bool tray)
        {
            ClearPocket();
            DirectInput();
            if (_bondAct!=null || GardenBusy || (_interaction!=null && _interaction.Collecting)) Resume();
            ClearCharge();
            ResetPointer();
            _rhythm.Reset();
            _menuFromTray=tray;
            RefreshStartup();
            RevealMenu.Visibility=tray ? Visibility.Visible : Visibility.Collapsed;
            WaveMenu.Visibility=OutfitAction.Visibility=PinMenu.Visibility=HideMenu.Visibility=
                tray ? Visibility.Collapsed : Visibility.Visible;
            var cursor=Forms.Cursor.Position;
            Pocket.Placement=PlacementMode.Absolute;
            Pocket.ApplyTemplate();
            PlacePocket(cursor,Forms.Screen.FromPoint(cursor).WorkingArea,PresentationSource.FromVisual(this));
        }

        private void PlacePocket(Drawing.Point cursor, Drawing.Rectangle area, PresentationSource source)
        {
            var dpi=source==null ? Matrix.Identity : source.CompositionTarget.TransformToDevice;
            double width=area.Width/dpi.M11, height=area.Height/dpi.M22;
            double x=(cursor.X-area.Left)/dpi.M11, y=(cursor.Y-area.Top)/dpi.M22;
            const double sheets=551;
            // On exceptionally narrow displays scale both sheets together. On
            // short displays the two lists have independent scroll viewers.
            double scale=Math.Min(1,(width-4)/sheets);
            double w=sheets*scale, h=Math.Min(524*scale,height-4);
            Pocket.LayoutTransform=new ScaleTransform(scale,scale);
            Pocket.Width=sheets;
            Pocket.Height=Math.Floor(h/scale);
            _leftSide=x+w>width && (x>=w || x>width/2);
            double gap=0;
            if (!_menuFromTray && IsVisible)
            {
                // Leave the live character visible when there is room to preview.
                var center=Character.PointToScreen(new Point(Character.ActualWidth/2,0));
                double distance=(center.X-cursor.X)/dpi.M11;
                if (Math.Abs(distance)<125) gap=Math.Max(0,92+(_leftSide?-distance:distance));
            }
            double start=_leftSide?x-gap-w:x+gap;
            double top=_menuFromTray ? y-h+8 : y-36;
            Pocket.HorizontalOffset=area.Left/dpi.M11+Math.Max(2,Math.Min(width-w-2,start));
            Pocket.VerticalOffset=area.Top/dpi.M22+Math.Max(2,Math.Min(height-h-2,top));
            PocketSide.HorizontalAlignment=_leftSide ? HorizontalAlignment.Left : HorizontalAlignment.Right;
            Pivot.HorizontalAlignment=_leftSide ? HorizontalAlignment.Right : HorizontalAlignment.Left;
            Pivot.Data=Geometry.Parse(_leftSide?"M1 0L12 10 1 20":"M12 0L1 10 12 20");
            RefreshPocketHeader();
        }

        private void RefreshPocketHeader()
        {
            RefreshPocketPortrait();
            Pocket.DataContext=new {
                Left=_leftSide, Campus=_outfit==CampusAct.Outfit,
                Portrait=_outfit==CampusAct.Outfit ? CampusAct.Portraits.Menu : _motion.IllustratedPose(_outfit,Pose.Shy).Art,
                Status=Status.Text, Dot=StatusDot.Fill
            };
        }

        private void RefreshPocketPortrait()
        {
            bool purse = _sidePage==SidePay && _outfit==CampusAct.Outfit && !_salary.Working;
            SidePayPortrait.Visibility = purse ? Visibility.Visible : Visibility.Collapsed;
            SidePayPortrait.Source = purse ? CampusAct.Portraits.Purse : null;
        }

        private void PetMenu_Opening(object sender,ContextMenuEventArgs e)
        {
            PrepareMenu(false);
            if (e==null) return;
            e.Handled=true;
            Pocket.IsOpen=true;
        }

        private void Tray_MouseUp(object sender,Forms.MouseEventArgs e)
        {
            if (_closing || e.Button!=Forms.MouseButtons.Right || Pocket.IsOpen) return;
            PrepareMenu(true);
            Pocket.IsOpen=true;
        }

        private void Pocket_Opened(object sender,RoutedEventArgs e)
        {
            var scroll=(ScrollViewer)Pocket.Template.FindName("MenuScroll",Pocket);
            scroll.ScrollToTop();
            var popup=PresentationSource.FromVisual(Pocket) as HwndSource;
            if (popup==null) return;
            // A tray icon and the pet may be on monitors with different scaling.
            var cursor=Forms.Cursor.Position;
            PlacePocket(cursor,Forms.Screen.FromPoint(cursor).WorkingArea,popup);
            if (_menuFromTray) SetForegroundWindow(popup.Handle);
        }

        private void Pocket_Closed(object sender,RoutedEventArgs e)
        {
            // The close animation may finish after a rapid second right click.
            if (!Pocket.IsOpen) ClearPocket();
        }

        private void ClearPocket()
        {
            CollapseSide(false);
            _draft=_dirty=false;
            SideSalary.Clear();
            SideDays.Clear();
            SideHours.Clear();
            _owned=null;
            SideStamps.ItemsSource=null;
            _stamp=null;
            StampArt.Source=null;
            _rhythm.Reset();
        }

        private void Pocket_Down(object sender,MouseButtonEventArgs e)
        {
            CancelPeek();
            var frame=(FrameworkElement)Pocket.Template.FindName("MenuFrame",Pocket);
            if (new Rect(frame.RenderSize).Contains(e.GetPosition(frame)) ||
                (PocketSide.IsVisible && new Rect(PocketSide.RenderSize).Contains(e.GetPosition(PocketSide)))) return;
            e.Handled=true;
            Pocket.IsOpen=false;
        }

        private void Pocket_KeyDown(object sender,KeyEventArgs e)
        {
            bool back=e.Key==(_leftSide?Key.Right:Key.Left);
            bool enter=e.Key==(_leftSide?Key.Left:Key.Right);
            var row=Keyboard.FocusedElement as MenuItem;
            if (e.Key==Key.Escape || (back && !(Keyboard.FocusedElement is TextBox)))
            {
                if (_sidePage!=null) SideBack_Click(null,null);
                else if (e.Key==Key.Escape) Pocket.IsOpen=false;
                else return;
            }
            else if (enter && row!=null && (string)row.Tag=="Side") OpenSection(row,false,true);
            else if (e.Key==Key.Enter && _sidePage==SideSettings && Keyboard.FocusedElement is TextBox)
                SideSave_Click(null,null);
            else return;
            e.Handled=true;
        }

        private void Pocket_Scrolled(object sender,ScrollChangedEventArgs e)
        {
            if (_sidePage!=null && e.VerticalChange!=0 && e.OriginalSource==Pocket.Template.FindName("MenuScroll",Pocket))
                AlignSide();
        }

        private void AlignSide()
        {
            if (_ownerItem==null || !Pocket.IsOpen) return;
            double y=_ownerItem.TranslatePoint(new Point(0,_ownerItem.ActualHeight/2),Pocket).Y;
            // Position only after layout. A previous short page must never
            // reduce the next page's measuring space near the bottom edge.
            double height=PocketSide.ActualHeight;
            var frame=(FrameworkElement)Pocket.Template.FindName("MenuFrame",Pocket);
            double top=Math.Max(15,Math.Min(15+frame.ActualHeight-height,y-height/2));
            SideShift.Y=top-15;
            Pivot.RenderTransform=new TranslateTransform(0,Math.Max(16,Math.Min(height-38,y-top-10)));
        }

        private void PanelMenu_Click(object sender,RoutedEventArgs e)
        {
            OpenSection((MenuItem)sender,false,false);
        }

        private void OpenSection(MenuItem item,bool hover,bool focus)
        {
            CancelPeek();
            if (hover && (_ownerItem==item || (_sidePage==SideSettings && _dirty))) return;
            if (_ownerItem==item && !IsNested())
            {
                if (!hover && !focus && !_peek) { CollapseSide(true); return; }
                _peek=false;
                if (focus) FocusPage();
                return;
            }
            if (_ownerItem!=null) Selector.SetIsSelected(_ownerItem,false);
            _ownerItem=item;
            Selector.SetIsSelected(item,true);
            _peek=hover;
            if (item==PayMenu) { RefreshPocketAmounts(); ShowRoot(SidePay); }
            else if (item==ClosetMenu) { SelectPocketDress(); ShowRoot(SideCloset); }
            else if (item==JournalMenu) { ReadBooks(); ShowRoot(SideBooks); }
            else if (item==ResetMenu) ShowRoot(SideReset);
            else
            {
                if (item==InteractionMenu) FillInteractionRows(); else FillPocketDaily();
                ShowRoot(InteractionRows);
            }
            if (focus) FocusPage();
        }

        private bool IsNested()
        {
            return _sidePage==SideSettings || _sidePage==SideHarvest || _sidePage==SideGift ||
                   _sidePage==SideHeart || _sidePage==SideRules || _sidePage==SideConfirm;
        }

        private void ShowRoot(FrameworkElement page)
        {
            ShowSide(page,(string)_ownerItem.Header,(ControlTemplate)_ownerItem.Icon);
        }

        private void ShowSide(FrameworkElement page,string title,ControlTemplate icon=null)
        {
            if (_sidePage!=null) _sidePage.Visibility=Visibility.Collapsed;
            _sidePage=page;
            RefreshPocketPortrait();
            page.Visibility=PocketSide.Visibility=Visibility.Visible;
            SideTitle.Text=title;
            SideBack.Visibility=IsNested()?Visibility.Visible:Visibility.Collapsed;
            SideIcon.Visibility=icon==null?Visibility.Collapsed:Visibility.Visible;
            SideIcon.Template=icon;
            SideScroll.ScrollToTop();
            AlignSide();
            if (!SystemParameters.ClientAreaAnimation) return;
            var duration=TimeSpan.FromMilliseconds(175);
            SideShift.BeginAnimation(TranslateTransform.XProperty,new DoubleAnimation(_leftSide?5:-5,0,duration) {
                EasingFunction=new CubicEase { EasingMode=EasingMode.EaseOut } });
            PocketSide.BeginAnimation(OpacityProperty,new DoubleAnimation(.35,1,duration));
        }

        private void FocusPage()
        {
            _sidePage.UpdateLayout();
            _sidePage.MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
        }

        private void CollapseSide(bool focus)
        {
            CancelPeek();
            if (_ownerItem==null) return;
            if (focus) _ownerItem.Focus();
            Selector.SetIsSelected(_ownerItem,false);
            PocketSide.Visibility=_sidePage.Visibility=Visibility.Collapsed;
            _ownerItem=null;
            _sidePage=null;
            _peek=false;
        }

        private void SideClose_Click(object sender,RoutedEventArgs e) { CollapseSide(true); }

        private void SideBack_Click(object sender,RoutedEventArgs e)
        {
            _peek=false;
            if (_sidePage==SideGift) { ShowHarvest(); FocusPage(); }
            else if (_sidePage==SideRules) { ShowHeart(); HeartRules.Focus(); }
            else if (IsNested())
            {
                Button previous=_sidePage==SideHeart?HeartLink:_sidePage==SideHarvest?HarvestLink:
                    _sidePage==SideSettings?PocketSettings:_resetTotal?ResetTotal:ResetToday;
                OpenSection(_ownerItem,false,false);
                previous.Focus();
            }
            else CollapseSide(true);
        }

        private bool BeginPocketPreview()
        {
            if (_closing || _dragging || _pressed || _pending.Count!=0 || _motion.CurrentReward!=null) return false;
            if (!IsVisible)
            {
                // Only an explicit preview needs the live character. Leave the
                // tray menu in control so more options can be tried immediately.
                bool activate=ShowActivated;
                ShowActivated=false;
                try { Show(); }
                finally { ShowActivated=activate; }
                WindowState=WindowState.Normal;
                ShowPage(Page.Pet);
                KeepOnScreen(null);
            }
            else if (_page!=Page.Pet) ShowPage(Page.Pet);
            DirectInput();
            _daily=DailyAction.None;
            return true;
        }

        private void SelectPocketDress()
        {
            PocketJK.Tag=CampusAct.Wardrobe.Value;
            Selector.SetIsSelected(PocketRed,_outfit=="Red");
            Selector.SetIsSelected(PocketWhite,_outfit=="White");
            Selector.SetIsSelected(PocketJK,_outfit==CampusAct.Outfit);
        }

        private void PocketDress_Click(object sender,RoutedEventArgs e)
        {
            if (!BeginPocketPreview()) return;
            _outfit=(string)((Button)sender).CommandParameter;
            UpdateOutfit();
            SelectPocketDress();
            RefreshPocketHeader();
            _motion.Show(_outfit,Pose.Idle,immediate:true);
            Resume();
            _motion.React(Pose.Idle);
            SavePreferences();
        }

        private void RefreshPocketAmounts()
        {
            SideToday.Text=Amount.Text;
            SideTotal.Text="¥"+_salary.Total.ToString("N2");
            SideRate.Text=_salary.Salary>0 ? "¥"+(_salary.Rate*3600).ToString("N2") : "未设置";
            if (!Equals(SideWork.Content,WorkLabel.Text)) RefreshPocketHeader();
            SideWork.Content=WorkLabel.Text;
            if (_ownerItem==JournalMenu && _journalSize!=_salary.Journal.Count())
            {
                ReadBooks();
                if (_sidePage==SideHarvest) RefreshShelf();
                else if (_sidePage==SideGift)
                {
                    _stamp=_owned.First(c=>c.Record.Line==_stamp.Record.Line);
                    StampCount.Text=_stamp.Count+" 次";
                }
            }
        }

        private void SideWork_Click(object sender,RoutedEventArgs e)
        {
            if (_salary.Salary<=0) { SideSettings_Click(sender,e); return; }
            Work_Click(sender,e);
        }

        private void SideSettings_Click(object sender,RoutedEventArgs e)
        {
            if (!_draft)
            {
                SideSalary.Text=_salary.Salary>0 ? _salary.Salary.ToString("0.##") : "";
                SideDays.Text=_salary.Workdays.ToString("0.##");
                SideHours.Text=_salary.Hours.ToString("0.##");
                _draft=true;
                _dirty=false;
            }
            SideEstimate_Changed(null,null);
            SideSave.Content=_salary.Working ? "保存设置" : "保存并上班";
            ShowSide(SideSettings,"计薪设置");
            SideSalary.Focus();
            SideSalary.SelectAll();
        }

        private void SideEstimate_Changed(object sender,TextChangedEventArgs e)
        {
            if (SideError==null) return;
            if (_draft && sender!=null) _dirty=true;
            double salary,days,hours;
            SideError.Text="";
            SideEstimate.Text=ReadSettings(SideSalary,SideDays,SideHours,out salary,out days,out hours)==null
                ? "¥"+(salary/days/hours).ToString("N2")+" / 小时" : "待填写";
        }

        private void SideCancel_Click(object sender,RoutedEventArgs e)
        {
            _draft=_dirty=false;
            SideBack_Click(sender,e);
        }

        private void SideSave_Click(object sender,RoutedEventArgs e)
        {
            string error=ConfigureSalary(SideSalary,SideDays,SideHours);
            if (error!=null) { SideError.Text=error; AlignSide(); return; }
            UpdateAmounts();
            SideCancel_Click(sender,e);
            if (_motion.CurrentReward==null) React(Pose.Greet,"开工啦，我陪你。",2100);
        }

        private void ResetChoice_Click(object sender,RoutedEventArgs e)
        {
            if (_sidePage!=SideReset || !Pocket.IsOpen) return;
            _resetTotal=sender==ResetTotal;
            ResetDetail.Text=_resetTotal?"今日和累计收入都会清零。":"今日收入会清零，累计收入会保留。";
            ShowSide(SideConfirm,_resetTotal?"清零全部收入？":"清零今日收入？");
            ResetCancel.Focus();
        }

        private void ResetConfirm_Click(object sender,RoutedEventArgs e)
        {
            if (_sidePage!=SideConfirm || !Pocket.IsOpen) return;
            CollapseSide(false);
            Pocket.IsOpen=false;
            ApplyReset(_resetTotal);
        }

        private void ReadBooks()
        {
            _journalSize=_salary.Journal.Count();
            var collection=ReadCollection();
            _owned=collection.Where(c=>c.Owned).ToList();
            SideCount.Text="已点亮 "+_owned.Count+" / "+collection.Count;
            HarvestLinkSummary.Text=SideCount.Text+" 件";
            HeartLinkSummary.Text=BondProgress.Names[_bond.Rank]+" · "+_bond.Total+" 点"+(_bond.Unread?"  ♥":"");
        }

        private void BookChoice_Click(object sender,RoutedEventArgs e)
        {
            if (sender==HarvestLink) { _ownedPage=0; ShowHarvest(); }
            else
            {
                MeetToday(DateTime.Now);
                _noticePending=false;
                _noticeSeconds=0;
                _bond.MarkSeen();
                SaveBond();
                UpdateChrome();
                ShowHeart();
            }
        }

        private void ShowHarvest()
        {
            RefreshShelf();
            ShowSide(SideHarvest,"收获手帐");
        }

        private void RefreshShelf()
        {
            int pages=Math.Max(1,(_owned.Count+CardsPerPage-1)/CardsPerPage);
            _ownedPage=Math.Max(0,Math.Min(_ownedPage,pages-1));
            NoGifts.Visibility=_owned.Count==0?Visibility.Visible:Visibility.Collapsed;
            SideStamps.ItemsSource=_owned.Skip(_ownedPage*CardsPerPage).Take(CardsPerPage);
            SheetControls.Visibility=pages>1?Visibility.Visible:Visibility.Collapsed;
            SheetIndex.Text=(_ownedPage+1)+" / "+pages;
            PrevSheet.IsEnabled=_ownedPage>0;
            NextSheet.IsEnabled=_ownedPage+1<pages;
            if (_sidePage==SideHarvest) AlignSide();
        }

        private void SideTurn_Click(object sender,RoutedEventArgs e)
        {
            _ownedPage+=sender==NextSheet?1:-1;
            RefreshShelf();
        }

        private void SideStamp_Click(object sender,RoutedEventArgs e)
        {
            _stamp=(AlbumCard)((Button)sender).DataContext;
            StampArt.Source=_stamp.Picture;
            StampCount.Text=_stamp.Count+" 次";
            StampLine.Text=AlbumDialogue(_stamp.Gift.Dialogue);
            ShowSide(SideGift,_stamp.Title);
        }

        private void StampPlay_Click(object sender,RoutedEventArgs e)
        {
            var stamp=_stamp;
            if (stamp==null || !stamp.Owned || !BeginPocketPreview()) return;
            React(Pose.Reward,stamp.Title,stamp.Seconds*1000,stamp.Record);
        }

        private void FullBook_Click(object sender,RoutedEventArgs e)
        {
            if (_menuFromTray) ShowFromTray(); else Pocket.IsOpen=false;
            ShowPage(Page.Journal);
        }

        private void ShowHeart()
        {
            int rank=_bond.Rank, next=BondProgress.Levels[Math.Min(rank+1,BondProgress.Levels.Length-1)];
            HeartProgress.Text=BondProgress.Names[rank]+" · "+_bond.Total+" / "+next;
            HeartMeter.Maximum=next;
            HeartMeter.Value=_bond.Total;
            HeartScenes.ItemsSource=BondOptions();
            ShowSide(SideHeart,"心意手帐");
        }

        private void HeartPlay_Click(object sender,RoutedEventArgs e)
        {
            var row=(BondRow)((Button)sender).DataContext;
            if (row.Index<=_bond.Rank && BeginPocketPreview()) PlayBond(row.Index,false);
        }

        private void HeartRules_Click(object sender,RoutedEventArgs e)
        {
            HeartToday.Text="+ "+_bond.Today+" / 20";
            HeartStats.Text="每天初次见面 +2。三套装扮共享亲密度。\n\n"+
                "每陪伴 20 分钟 +2，每天最多 4 次。\n今天已陪伴 "+_bond.Minutes+" / 80 分钟。\n\n"+
                "单击、摸头、戳脸和长按每次 +1，每分钟计一次。今天已计 "+_bond.Gestures+" / 6 次。\n\n"+
                "追蝶、撒花和摸头充能每天首次完成各 +2。今天已计 "+_bond.Games+" / 2 种。";
            ShowSide(SideRules,"如何提升");
        }
    }
}
