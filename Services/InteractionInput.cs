using System;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using System.Windows.Threading;

namespace XinTiao
{
    // Recognise a stroke and a return, not a single pass over the pet.
    internal sealed class HeadStroke
    {
        private double _origin, _extreme;
        private int _direction;
        private TimeSpan? _last;
        private TimeSpan _next;

        internal void Reset() { _last=null; _next=TimeSpan.Zero; }

        internal bool Move(double x,TimeSpan now,bool charging)
        {
            if (!_last.HasValue || (now-_last.Value).TotalMilliseconds>(charging?480:400))
            {
                _origin=x;
                _direction=0;
            }
            _last=now;
            if (_direction==0)
            {
                if (Math.Abs(x-_origin)>=14)
                {
                    _direction=Math.Sign(x-_origin);
                    _extreme=x;
                }
                return false;
            }
            double delta=(x-_extreme)*_direction;
            if (delta>0) _extreme=x;
            if (delta>-10) return false;
            _direction=-_direction;
            _extreme=x;
            if (now<_next) return false;
            _next=now+TimeSpan.FromMilliseconds(charging?325:320);
            return true;
        }
    }

    // This value outlives the short pat pose, but is never persisted with the bond.
    internal sealed class PatCharge
    {
        internal const int PerStroke = 10;
        internal const double GraceSeconds = 2, DrainPerSecond = 5;
        internal const int PopMilliseconds = 400, FadeMilliseconds = 200, DemoMilliseconds = 560, RestMilliseconds = 1380;
        private TimeSpan _last;
        private double _level, _from;

        internal bool Full { get { return _level >= 100; } }
        internal double Age(TimeSpan now) { return Math.Max(0,(now-_last).TotalSeconds); }

        internal double ValueAt(TimeSpan now)
        {
            // Evaluate against the last real stroke. A busy dispatcher cannot slow down decay.
            return Full ? 100 : Math.Max(0,_level - DrainPerSecond*Math.Max(0,Age(now)-GraceSeconds));
        }

        internal double DisplayAt(TimeSpan now)
        {
            double age=Age(now);
            if (age>=.4) return ValueAt(now);
            return _level-(_level-_from)*Math.Exp(-age/.07);
        }

        internal void Add(TimeSpan now)
        {
            _from=DisplayAt(now);
            _level=Math.Min(100,ValueAt(now)+PerStroke);
            _last=now;
        }

        internal void Reset() { _level=_from=0; }
    }

    internal sealed class TypingRhythm
    {
        private int _pulses;
        private TimeSpan _last;
        internal void Reset() { _pulses=0; }

        internal bool Pulse(TimeSpan now,bool continuing)
        {
            // Coalesce nearby keyboard notifications without inspecting keys
            // or press/release flags. A lone key cannot start an animation.
            double gap=(now-_last).TotalMilliseconds;
            if (_pulses>0 && gap<95) return false;
            if (gap>630) _pulses=0;
            _last=now;
            _pulses=Math.Min(3,_pulses+1);
            return continuing || _pulses>=3;
        }
    }

    // Only the keyboard device class is registered. Treat WM_INPUT as an
    // anonymous pulse. Never open its payload or suppress normal delivery.
    internal sealed class KeyboardActivity
    {
        private const int InputMessage=0x00ff;
        private const uint InputSink=0x100, Remove=1;
        private readonly Action _pulse;
        private HwndSource _source;
        private DispatcherOperation _pending;

        internal KeyboardActivity(Action pulse) { _pulse=pulse; }
        internal bool Active { get { return _source!=null; } }

        [StructLayout(LayoutKind.Sequential)]
        private struct Device
        {
            public ushort Page, Usage;
            public uint Flags;
            public IntPtr Target;
        }

        [DllImport("user32.dll",SetLastError=true)]
        private static extern bool RegisterRawInputDevices(ref Device device,uint count,uint size);

        private static bool Register(IntPtr target,uint flags)
        {
            var keyboard=new Device { Page=1,Usage=6,Flags=flags,Target=target };
            return RegisterRawInputDevices(ref keyboard,1,(uint)Marshal.SizeOf(typeof(Device)));
        }

        internal bool Start(HwndSource source)
        {
            if (Active) return true;
            if (source==null || !Register(source.Handle,InputSink)) return false;
            _source=source;
            source.AddHook(OnMessage);
            return true;
        }

        internal void Stop()
        {
            if (!Active) return;
            _source.RemoveHook(OnMessage);
            _source=null;
            Register(IntPtr.Zero,Remove);
            if (_pending!=null) { _pending.Abort(); _pending=null; }
        }

        private IntPtr OnMessage(IntPtr hwnd,int message,IntPtr wParam,IntPtr lParam,ref bool handled)
        {
            if (message==InputMessage && _pending==null && Active)
            {
                _pending=_source.Dispatcher.BeginInvoke(DispatcherPriority.Input,new Action(delegate
                {
                    _pending=null;
                    if (Active) _pulse();
                }));
            }
            return IntPtr.Zero;
        }
    }
}
