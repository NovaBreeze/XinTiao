using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Threading;

namespace XinTiao
{
    public partial class MainWindow
    {
        private static readonly int[] AwayIntervals = { 1, 3, 5, 10, 15 };
        private int _awayMinutes = 5;
        private bool _awayEnabled = true, _backEnabled = true;
        private bool _away, _unattended, _restShown, _welcomePending;
        private readonly Func<uint?> _readInput;
        private uint? _lastInput;
        private TimeSpan _stillSince;
        private readonly DispatcherTimer _wake = new DispatcherTimer { Interval=TimeSpan.FromMilliseconds(200) };

        [StructLayout(LayoutKind.Sequential)]
        private struct LastInputInfo { public uint Size, Time; }

        [DllImport("user32.dll")]
        private static extern bool GetLastInputInfo(ref LastInputInfo info);

        private static uint? LastInputStamp()
        {
            var info=new LastInputInfo { Size=(uint)Marshal.SizeOf(typeof(LastInputInfo)) };
            return GetLastInputInfo(ref info) ? (uint?)info.Time : null;
        }

        private bool Resting
        {
            get { return _away && _interaction!=null && _interaction.Kind==InteractionKind.Away && !_interaction.Preview; }
        }

        private void ResetAbsence()
        {
            _wake.Stop();
            _lastInput=null;
            _away=_unattended=_welcomePending=false;
        }

        private void CheckActivity(DateTime local,TimeSpan now)
        {
            if (_readInput==null || (!_awayEnabled && !_backEnabled) || _closing || !IsVisible || _page!=Page.Pet) return;
            var stamp=_readInput();
            if (stamp.HasValue) ObserveActivity(local,now,stamp.Value);
            else if (!_away)
            {
                // A failed sample is neither evidence of inactivity nor a return.
                _lastInput=null;
                _unattended=false;
            }
        }

        // The session stamp can wrap or run backwards. Only compare successive
        // values for equality. Measure quiet time on the PC's awake clock, from
        // when the pet became visible, never from a previous login or panel.
        private void ObserveActivity(DateTime local,TimeSpan now,uint stamp)
        {
            if (_closing || !IsVisible || _page!=Page.Pet || (!_awayEnabled && !_backEnabled)) return;
            if (_lastInput!=stamp || _pressed || _dragging || PetLayer.ContextMenu.IsOpen)
            {
                _lastInput=stamp;
                _stillSince=now;
                _unattended=false;
                if (_away) ReturnFromAbsence(local,now,!_pressed && !_dragging && !PetLayer.ContextMenu.IsOpen);
                return;
            }
            if (_away) return;
            var quiet=now-_stillSince;
            // The shorter, independent daily nap is for an active PC. Give a
            // sustained absence precedence before the three-minute nap is due.
            _unattended=quiet>=TimeSpan.FromSeconds(30);
            if (quiet<TimeSpan.FromMinutes(_awayMinutes)) return;
            if (_reaction.IsEnabled && _motion.CurrentReward==null) return;
            StopHover();
            _rhythm.Reset();
            _restShown=_welcomePending=false;
            _away=true;
            _bondSample=null;
            SaveBond();
            if (_readInput!=null) _wake.Start();
            // The reward queue owns the display until Resume drains it.
            if (_motion.CurrentReward==null) Resume();
        }

        private void ReturnFromAbsence(DateTime local,TimeSpan now,bool welcome)
        {
            _bondSample=null;
            MeetToday(local);
            _wake.Stop();
            _away=_unattended=false;
            _lastInput=null;
            _welcomePending=welcome && _backEnabled;
            if (_welcomePending)
            {
                if (_schedule.Welcome(local,now)) SavePreferences();
            }
            else _schedule.Contact(now);
            if (_motion.CurrentReward==null) Resume();
        }

        // A direct click, hold or menu request wins even if it arrives before
        // the next input sample. Never replay an automatic welcome over it.
        private void DirectInput()
        {
            if (_away) ReturnFromAbsence(DateTime.Now,AwakeNow(),false);
            _welcomePending=false;
        }
    }
}
