using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace XinTiao
{
    internal interface IPoseEffect
    {
        Matrix Motion(double age);
        void Paint(DrawingContext dc, double age);
    }

    // Ground effects stay below the cel and do not inherit its jump.
    internal interface IGroundEffect
    {
        void Ground(DrawingContext dc, Matrix motion, Size size);
    }

    // A timed cut shares one vertical motion across the two complete cels.
    // Only use it to enter or return from a resting pose, never on interruption.
    internal interface ITimedCut : IPoseEffect
    {
        bool VisibleAt(double age);
    }

    // Timings are in seconds. A single render clock drives the cel layers and
    // transitions; it is stopped while the pet is hidden or a panel is open.
    internal sealed class PetFigure : FrameworkElement
    {
        private readonly Stopwatch _clock = new Stopwatch();
        private readonly DispatcherTimer _frames = new DispatcherTimer(DispatcherPriority.Render);
        private readonly Pendulum _hair = new Pendulum(10.5, .49, 2.45);
        private readonly Pendulum _skirt = new Pendulum(14.5, .56, 1.15);
        private LayeredPose _current, _previous;
        private IPoseEffect _action, _previousAction;
        private double _began, _previousBegan, _lastTick;
        private bool _fresh = true;

        public PetFigure()
        {
            _frames.Tick += Tick;
            _frames.Interval = TimeSpan.FromMilliseconds(40);
        }

        internal string PoseKey { get { return _current == null ? null : _current.Key; } }
        internal bool Transitioning { get { return _previous != null; } }
        internal bool Running { get { return _frames.IsEnabled; } }
        internal double PoseAge { get { return _clock.Elapsed.TotalSeconds - _began; } }

        // Project the current drawing's eyes into character-local coordinates.
        // The reader, standing figure and seated typer have different hairlines.
        internal bool OnCrown(Point point)
        {
            if (_current == null || RenderSize.IsEmpty || ActualHeight <= 0) return false;
            var eyes = Eyes(_current, RenderSize);
            double dx = (point.X - ActualWidth / 2 - eyes.X) / ActualHeight;
            double dy = (ActualHeight + eyes.Y - point.Y) / ActualHeight;
            if (_current.Key.StartsWith("JK-",StringComparison.Ordinal) && dy>.32)
                return Math.Abs(dx)<=.15 && dy<=.53-2*dx*dx;
            return Math.Abs(dx) <= .285 && dy >= .085 && dy <= .36 - 1.15*dx*dx;
        }

        // The preview's blush spots are 29 units to either side of the eyes
        // and 18 below, in a 305-unit frame. Follow the reading pose's tilt.
        internal int CheekSide(Point point)
        {
            if (_current==null || ActualHeight<=0 || ActualWidth<=0) return 0;
            var eyes=Eyes(_current,RenderSize);
            double angle=_current.HeadAngle*Math.PI/180;
            double dx=(point.X-ActualWidth/2-eyes.X)*305/ActualHeight;
            double dy=(point.Y-ActualHeight-eyes.Y)*305/ActualHeight;
            double x=dx*Math.Cos(angle)+dy*Math.Sin(angle);
            double y=dy*Math.Cos(angle)-dx*Math.Sin(angle);
            return Math.Abs(Math.Abs(x)-29)<22 && Math.Abs(y-18)<17 ? Math.Sign(x) : 0;
        }

        internal void Run(bool enabled)
        {
            if (enabled == Running) return;
            if (enabled)
            {
                _clock.Start();
                _lastTick = _clock.Elapsed.TotalSeconds;
                _frames.Start();
            }
            else
            {
                _frames.Stop();
                _clock.Stop();
                _previous = null;
                _action = _previousAction = null;
                _fresh = true;
                _hair.Reset();
                _skirt.Reset();
            }
        }

        internal void Show(LayeredPose target, bool replay, IPoseEffect action = null, bool immediate = false)
        {
            if (immediate) _fresh = true;
            double now = _clock.Elapsed.TotalSeconds;
            if (!_fresh && _current == target && _action == action)
            {
                // Repeating a command while the hand or sheet is aloft should not
                // snap it back to its starting point.
                double age = now - _began;
                bool turning = target.Reading && age % PageTurn.Period < PageTurn.End;
                if (replay && age >= 2 && !turning) _began = now;
                return;
            }
            // A second input during anticipation should not flash the first target.
            if (_fresh || now - _began >= (_current.WholeDrawing ? .118 : .13) || _previous == null)
            {
                _previous = _fresh ? null : _current;
                _previousAction = _fresh ? null : _action;
                _previousBegan = _began;
            }
            if (target == _previous && action == _previousAction) _previous = null;
            _action = action;
            _fresh = false;
            _current = target;
            _began = now;
            _frames.Interval = TimeSpan.FromMilliseconds(30);
            InvalidateVisual();
        }

        internal void Impulse(double speed)
        {
            _hair.Kick(speed);
            _skirt.Kick(speed * .75);
        }

        private void Tick(object sender, EventArgs e)
        {
            if (_current == null) return;
            double now = _clock.Elapsed.TotalSeconds;
            double elapsed = Math.Min(.15, now - _lastTick);
            _lastTick = now;
            _hair.Advance(elapsed);
            _skirt.Advance(elapsed);
            double age = now - _began;
            if (age >= .32) { _previous = null; _previousAction = null; }
            bool active = _action != null || age < 2.1 || _hair.Moving || (_current.Reading && age % PageTurn.Period < PageTurn.End);
            int interval = active ? 30 : 51;
            if (_frames.Interval.TotalMilliseconds != interval) _frames.Interval = TimeSpan.FromMilliseconds(interval);
            InvalidateVisual();
        }

        protected override void OnRender(DrawingContext dc)
        {
            if (_current == null) return;
            double now = _clock.Elapsed.TotalSeconds;
            Draw(dc, RenderSize, _current, _previous, now, now - _began, now - _previousBegan, _hair.Angle, _skirt.Angle, _action, _previousAction);
        }

        internal static void Draw(DrawingContext dc, Size size, LayeredPose current, LayeredPose previous,
                                  double time, double age, double previousAge, double hair, double skirt,
                                  IPoseEffect action = null, IPoseEffect previousAction = null)
        {
            if (previous != null)
            {
                bool entering = action is ITimedCut;
                var clip = (entering ? action : previousAction) as ITimedCut;
                var rest = entering ? previous : current;
                if (clip != null && (rest.Key.EndsWith("-Idle") || rest.Key.EndsWith("-Work")))
                {
                    var pose = entering ? current : previous;
                    double t = entering ? age : previousAge;
                    // A drag or a wardrobe request can end the clip early.
                    // Don't keep the prop around for the full transition.
                    bool visible = clip.VisibleAt(t) && (entering || age < .13);
                    double scale = Math.Min(size.Height / pose.Bounds.Height, size.Width / pose.Bounds.Width);
                    double offset = visible ? 0 : clip.Motion(t).OffsetY * scale;
                    dc.PushTransform(new TranslateTransform(size.Width/2, size.Height + offset));
                    DrawCel(dc, visible ? pose : rest, size, time, visible ? t : entering ? previousAge : age,
                        hair, skirt, 1, new Vector(), 0, visible ? clip : null);
                    dc.Pop();
                    return;
                }
            }
            bool clothes = previous != null && previous.Key.EndsWith("-Idle") && current.Key.EndsWith("-Idle");
            bool cut = previous != null && (current.WholeDrawing || previous.WholeDrawing);
            // Move down slightly, switch at the release, then settle. Only use a
            // longer dissolve on the two matching dress poses, which share a face.
            double mix = previous == null ? 1 : cut ? (age < .118 ? 0 : 1)
                : LayeredPose.Ease(clothes ? age / .23 : (age - .100) / .057);
            double travel = previous == null ? 1 : LayeredPose.Ease(age / (cut ? .248 : .268));
            double dip = previous == null || clothes ? 0 : (cut ? 1.4 : 2.9) * Math.Sin(Math.PI * travel);
            // The drawings have different head positions, even at identical heights.
            // Share the eye line during the handoff instead of superimposing two faces.
            Vector shift = new Vector();
            double angle = 0;
            if (previous != null && !clothes)
            {
                shift = Eyes(current, size) - Eyes(previous, size);
                if (cut)
                {
                    // Keep the original faces intact, including during rapid taps.
                    shift.X = Math.Max(-6, Math.Min(6, shift.X));
                    shift.Y = Math.Max(-10, Math.Min(10, shift.Y));
                }
                else angle = current.HeadAngle - previous.HeadAngle;
            }
            dc.PushTransform(new TranslateTransform(size.Width / 2, size.Height + dip));
            if (mix < 1) DrawCel(dc, previous, size, time, previousAge, hair, skirt, 1 - mix * mix, shift * travel, angle * travel, previousAction);
            if (mix > 0) DrawCel(dc, current, size, time, age, hair, skirt, 1 - (1 - mix) * (1 - mix), shift * (travel - 1), angle * (travel - 1), action);
            dc.Pop();
        }

        private static Point Eyes(LayeredPose cel, Size size)
        {
            double scale = Math.Min(size.Height / cel.Bounds.Height, size.Width / cel.Bounds.Width);
            return new Point((cel.EyeLine.X - cel.Bounds.X - cel.Bounds.Width / 2) * scale, (cel.EyeLine.Y - cel.Bounds.Bottom) * scale);
        }

        private static void DrawCel(DrawingContext dc, LayeredPose cel, Size size, double time,
                                    double age, double hair, double skirt, double opacity, Vector shift, double angle, IPoseEffect action)
        {
            double scale = Math.Min(size.Height / cel.Bounds.Height, size.Width / cel.Bounds.Width);
            dc.PushTransform(new TranslateTransform(shift.X, shift.Y));
            dc.PushTransform(new ScaleTransform(scale, scale));
            dc.PushTransform(new TranslateTransform(-cel.Bounds.X - cel.Bounds.Width / 2, -cel.Bounds.Bottom));
            if (angle != 0) dc.PushTransform(new RotateTransform(angle, cel.EyeLine.X, cel.EyeLine.Y));
            if (opacity < 1) dc.PushOpacity(opacity);
            if (action != null)
            {
                Matrix motion = action.Motion(age);
                var ground = action as IGroundEffect;
                if (ground != null) ground.Ground(dc, motion, size);
                dc.PushTransform(new MatrixTransform(motion));
            }
            cel.Paint(dc, time, age, hair, skirt);
            if (action != null) { action.Paint(dc,age); dc.Pop(); }
            if (opacity < 1) dc.Pop();
            if (angle != 0) dc.Pop();
            dc.Pop();
            dc.Pop();
            dc.Pop();
        }

        // Damped rotations respond to actual drag displacement and landing. Small
        // integration steps keep the response bounded even after a delayed tick.
        private sealed class Pendulum
        {
            private readonly double _frequency, _damping, _limit;
            private double _velocity;
            internal double Angle { get; private set; }
            internal bool Moving { get { return Math.Abs(Angle) + Math.Abs(_velocity) > .2; } }
            internal Pendulum(double frequency, double damping, double limit)
            {
                _frequency = frequency; _damping = damping; _limit = limit;
            }
            internal void Reset() { Angle = _velocity = 0; }
            internal void Kick(double value) { _velocity = Math.Max(-50, Math.Min(50, _velocity + value)); }
            internal void Advance(double elapsed)
            {
                while (elapsed > 0)
                {
                    double dt = Math.Min(elapsed, 1.0 / 120);
                    _velocity -= (_frequency * _frequency * Angle + 2 * _damping * _frequency * _velocity) * dt;
                    Angle = Math.Max(-_limit, Math.Min(_limit, Angle + _velocity * dt));
                    elapsed -= dt;
                }
            }
        }
    }
}
