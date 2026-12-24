using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace XinTiao
{
    public partial class MainWindow
    {
        private BondProgress _bond=new BondProgress();
        private readonly BondIdleSchedule _bondIdle=new BondIdleSchedule();
        private readonly Random _bondRandom=new Random();
        private BondAct _bondAct;
        private bool PlayingIdleBond { get { return _playingIdle && _bondAct!=null; } }
        private TimeSpan? _bondSample;
        private string _savedBond;
        private bool _bondReadFailed, _bondWriteWarning;
        private int _bondRank, _noticeSeconds;
        private bool _noticePending;
        private string BondPath { get { return Path.Combine(_salary.StorageDir,"XinTiao.Bond.ini"); } }

        private void LoadBond(DateTime local)
        {
            try
            {
                if (File.Exists(BondPath))
                {
                    _savedBond=File.ReadAllText(BondPath).Trim();
                    _bond=BondProgress.Parse(_savedBond);
                }
            }
            catch (InvalidDataException e) { BondReadError(e); }
            catch (IOException e) { BondReadError(e); }
            catch (UnauthorizedAccessException e) { BondReadError(e); }
            _bondRank=_bond.Rank;
            MeetToday(local);
        }

        private void BondReadError(Exception error)
        {
            _bondReadFailed=true;
            ShowWarning(error.Message,"心意手帐读取失败，本次只在内存中记录");
        }

        private void SaveBond()
        {
            if (_bond.Rank>_bondRank)
            {
                _bondRank=_bond.Rank;
                _noticePending=true;
            }
            if (_bondReadFailed || _bond.Day==DateTime.MinValue) return;
            string data=_bond.Record();
            if (_savedBond==data) return;
            try
            {
                string path=BondPath, temp=path+".tmp";
                File.WriteAllText(temp,data);
                if (File.Exists(path)) File.Replace(temp,path,null);
                else File.Move(temp,path);
                _savedBond=data;
                _bondWriteWarning=false;
            }
            catch (IOException e) { BondWriteError(e); }
            catch (UnauthorizedAccessException e) { BondWriteError(e); }
        }

        private void BondWriteError(Exception error)
        {
            if (!_bondWriteWarning) ShowWarning(error.Message,"心意手帐保存失败");
            _bondWriteWarning=true;
        }

        private void MeetToday(DateTime local)
        {
            if (_bond.Day>=local.Date) return;
            _bondSample=null;
            _bond.Meet(local);
            SaveBond();
        }

        // Sample only an uninterrupted, visible desktop interval. AwakeNow
        // excludes sleep. Panel time and offline gaps must never be backfilled.
        private void TickBond(DateTime local,TimeSpan now)
        {
            if (_closing || !IsVisible || _page!=Page.Pet || _away)
            {
                _bondSample=null;
                return;
            }
            if (local.Date>_bond.Day)
            {
                // After midnight wait for activity rather than crediting an empty desk.
                if (_stillSince!=now && (_awayEnabled || _backEnabled)) { _bondSample=null; return; }
                MeetToday(local);
            }
            TimeSpan elapsed=_bondSample.HasValue ? now-_bondSample.Value : TimeSpan.Zero;
            bool due=_bondIdle.Advance(elapsed);
            if (_bond.Total<BondProgress.Limit && _bond.Minutes<80)
            {
                int minute=_bond.Minutes;
                _bond.Accompany(elapsed);
                if (_bond.Minutes!=minute) SaveBond();
            }
            _bondSample=now;

            if (_noticeSeconds>0 && --_noticeSeconds==0) UpdateChrome();
            if (_noticePending && !_reaction.IsEnabled && !_playingIdle && !_pressed && !_dragging &&
                _pending.Count==0 && !_hover && !PetLayer.ContextMenu.IsOpen)
            {
                _noticePending=false;
                _noticeSeconds=4;
                BondNotice.Content="♥  解锁「"+BondProgress.Names[_bond.Rank]+"」 · 心意手帐";
                UpdateChrome();
            }
            if (due) TryIdleBond(local);
        }

        private void TryIdleBond(DateTime local)
        {
            // The opportunity has already elapsed. Never interrupt an existing
            // clip, the approach to a gesture, a level notice or a welcome.
            if (!_idle.IsEnabled || _playingIdle || _reaction.IsEnabled || _daily!=DailyAction.None ||
                _interaction!=null || _bondAct!=null || !InteractionAvailable || _unattended || _welcomePending ||
                _noticePending || _noticeSeconds>0 || _hover || _gesture.IsEnabled || Sprite.Transitioning) return;
            int level=_bondIdle.Draw(_bond.Rank,_outfit=="White",local.Hour,_bondRandom,_outfit==CampusAct.Outfit);
            if (level>=0) PlayBond(level,false,true);
        }

        private void CreditGesture()
        {
            _bond.Gesture(DateTime.Now);
            SaveBond();
        }

        private void CreditGame(BondGame game)
        {
            _bond.Complete(DateTime.Now,game);
            SaveBond();
        }

        private void CheckLanding(InteractionAct act,double age)
        {
            if (!act.TryLanding(age)) return;
            CreditGame(BondGame.Chase);
        }

        private void FinishReaction()
        {
            var act=_interaction;
            if (AdvanceCharge(act)) return;
            if (act!=null && !act.Preview)
            {
                if (act.Kind==InteractionKind.Pat) CreditGesture();
                if (act.Kind==InteractionKind.Bloom) CreditGame(BondGame.Bloom);
                CheckLanding(act,Sprite.PoseAge);
            }
            Resume();
        }

        private sealed class BondRow
        {
            public int Index { get; set; }
            public string Name { get; set; }
            public string Level { get; set; }
            public string Need { get; set; }
            public string Hint { get; set; }
            public ImageSource Portrait { get; set; }
            public Visibility Available { get; set; }
            public Visibility Locked { get; set; }
        }

        private void BondLink_Click(object sender,RoutedEventArgs e)
        {
            if (_closing || _dragging || _pressed || _pending.Count!=0 || _motion.CurrentReward!=null) return;
            if (_page!=Page.Pet || _reaction.IsEnabled || _away) return;
            MeetToday(DateTime.Now);
            _noticePending=false;
            _noticeSeconds=0;
            _bond.MarkSeen();
            SaveBond();
            ShowPage(Page.Bond);
        }

        private void BondDetails_Click(object sender,RoutedEventArgs e)
        {
            bool show=BondRules.Visibility!=Visibility.Visible;
            BondRules.Visibility=show?Visibility.Visible:Visibility.Collapsed;
            BondRows.Visibility=show?Visibility.Collapsed:Visibility.Visible;
            BondDetails.Content=show?"专属互动":"如何提升";
        }

        private void OpenBond()
        {
            SetHeading("心意手帐","Book");
            int rank=_bond.Rank,total=_bond.Total;
            int next=BondProgress.Levels[Math.Min(rank+1,BondProgress.Levels.Length-1)];
            BondLevel.Text=BondProgress.Names[rank]+"  ·  "+total+" / "+next;
            BondNext.Text=total==BondProgress.Limit?"全部解锁啦！":"距"+BondProgress.Names[rank+1]+"还差 "+(next-total)+" 点";
            BondMeter.Maximum=next;
            BondMeter.Value=total;
            BondToday.Text=(_outfit==CampusAct.Outfit?"JK校园装":_outfit=="White"?"白蕾丝裙":"红格裙")+"  ·  今日 +"+_bond.Today+" / 20";
            string games=(_bond.Has(BondGame.Chase)?"  追蝶":"")+(_bond.Has(BondGame.Bloom)?"  撒花":"")+
                (_bond.Has(BondGame.Charge)?"  充能":"");
            BondCounts.Text="首次见面       +2    每天一次"+
                "\n有效陪伴       +2    "+_bond.Minutes+" / 80 分钟"+
                "\n日常互动       +1    "+_bond.Gestures+" / 6 次"+
                "\n特别互动       +2    "+_bond.Games+" / 2 种"+games;
            BondRules.Visibility=Visibility.Collapsed;
            BondRows.Visibility=Visibility.Visible;
            BondDetails.Content="如何提升";
            BondRows.ItemsSource=BondOptions();
        }

        private BondRow[] BondOptions()
        {
            int total=_bond.Total;
            var rows=new BondRow[BondProgress.Levels.Length];
            for (int i=0;i<rows.Length;i++)
            {
                var scene=BondAct.For(_outfit,i);
                int need=BondProgress.Levels[i];
                rows[i]=new BondRow {
                    Index=i, Level=BondProgress.Names[i], Need=need+" 点", Name=scene.Name,
                    Portrait=scene.Portrait, Hint=total>=need?"":"差 "+(need-total)+" 点",
                    Available=total>=need?Visibility.Visible:Visibility.Collapsed,
                    Locked=total<need?Visibility.Visible:Visibility.Collapsed
                };
            }
            return rows;
        }

        private void BondPlay_Click(object sender,RoutedEventArgs e)
        {
            if (_page!=Page.Bond || !BondRows.IsVisible || _closing || _pressed || _dragging || _away ||
                _pending.Count!=0 || _motion.CurrentReward!=null || _reaction.IsEnabled) return;
            var row=((Button)sender).DataContext as BondRow;
            if (row==null || row.Index<0 || row.Index>_bond.Rank) return;
            ShowPage(Page.Pet);
            PlayBond(row.Index,false);
        }

        private void BondReply_Click(object sender,RoutedEventArgs e)
        {
            if (_bondAct==null || PlayingIdleBond || _bondAct.Replied || _pressed || _dragging || _closing || _away ||
                _pending.Count!=0 || _motion.CurrentReward!=null || _page!=Page.Pet || !IsVisible) return;
            PlayBond(_bondAct.Level,true);
        }

        private void PlayBond(int level,bool reply,bool passive=false)
        {
            _reaction.Stop();
            StopAmbient();
            if (!passive)
            {
                StopHover();
                _schedule.Contact(AwakeNow());
            }
            _playingIdle=passive;
            _bondAct=new BondAct(_outfit,level,reply);
            Words.Text=passive?_bondAct.IdleLine:reply?_bondAct.Scene.Reply:_bondAct.Scene.Line;
            Words.FontSize=14;
            Chat.ToolTip=_bondAct.Scene.Name;
            Gift.Content=null;
            Gift.Visibility=RewardName.Visibility=Visibility.Collapsed;
            _motion.PlayIllustration(_bondAct.Scene.Figure,_bondAct);
            var timer=passive?_idle:_reaction;
            timer.Interval=TimeSpan.FromMilliseconds(BondAct.Duration);
            timer.Start();
            UpdateChrome();
        }
    }
}
