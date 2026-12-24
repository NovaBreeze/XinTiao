using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace XinTiao
{
    internal sealed class PetAnimator
    {
        private readonly MainWindow _view;
        private readonly Dictionary<string, LayeredPose> _poses = new Dictionary<string, LayeredPose>();
        private BitmapSource _blinkSheet;
        private AnimationClock _breath;
        private double _lastLeft;
        private readonly DispatcherTimer _blink = new DispatcherTimer();
        private readonly DispatcherTimer _clear = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(1200) };
        private readonly Random _random = new Random();
        private bool _running;
        private string _spriteKey;
        internal RewardAct CurrentReward { get; private set; }

        internal PetAnimator(MainWindow view)
        {
            _view = view;
            _blink.Tick += OnBlink;
            _clear.Tick += delegate { ClearParticles(); };
        }

        private LayeredPose GetPose(string key, TapAct tap = null)
        {
            LayeredPose cel;
            if (!_poses.TryGetValue(key, out cel))
            {
                if (key.StartsWith(CampusAct.Outfit+"-",StringComparison.Ordinal))
                    cel = CampusAct.Register(key, tap==null ? new Rect(-330,0,660,840) : tap.Frame,
                        key=="JK-Rest" ? Pose.Rest : Pose.Stand);
                else cel = PoseArt.Create(key, tap);
                _poses.Add(key, cel);
            }
            return cel;
        }

        private BitmapSource ClosedEyes(string outfit)
        {
            if (_blinkSheet == null) _blinkSheet = PoseArt.Load("Blink");
            var closed = new CroppedBitmap(_blinkSheet, new Int32Rect(outfit == "Red" ? 66 : 710, 80, 625, 918));
            closed.Freeze();
            return closed;
        }

        internal LayeredPose IllustratedPose(string outfit, Pose pose)
        {
            var clip = outfit == CampusAct.Outfit ? CampusAct.For(pose) : null;
            return clip != null ? clip.Figure : GetPose(outfit + "-" + pose, TapAct.For(pose));
        }

        internal void Receive(string outfit, string name, double seconds, bool special)
        {
            BeginIllustration();
            CurrentReward = new RewardAct(name,seconds,special);
            if (outfit == CampusAct.Outfit) StopBreath();
            ShowReward(_view.Sprite, outfit, CurrentReward);
        }

        // Both journal players use this route too. Only Receive owns the
        // active desktop reward. An album replay must not replace that state.
        internal void ShowReward(PetFigure sprite, string outfit, RewardAct reward)
        {
            var scene = outfit == CampusAct.Outfit ? CampusAct.Harvest.For(reward) : null;
            if (scene != null)
                sprite.Show(scene.Figure, true, scene, immediate:true);
            else
                sprite.Show(IllustratedPose(outfit, reward.Stance), true, reward);
        }

        private void BeginIllustration()
        {
            CurrentReward = null;
            ClearParticles();
            _blink.Stop();
            _spriteKey = null;
            _view.BlinkOverlay.Visibility = Visibility.Collapsed;
            ClearBounce();
        }

        internal void PlayCampusIdle(ICampusClip clip)
        {
            BeginIllustration();
            StopBreath();
            _view.Sprite.Show(clip.Figure, true, clip, immediate:true);
        }

        internal void Accompany(string outfit, DailyAction action)
        {
            BeginIllustration();
            var act = CompanionAct.For(outfit, action);
            bool campus = outfit == CampusAct.Outfit;
            if (campus) StopBreath();
            _view.Sprite.Show(act.Figure, true, act, immediate:campus);
        }

        private void StopBreath()
        {
            // Pausing a newly attached clock can freeze its first non-unit
            // value when a panel closes. JK has its own motion, so detach it.
            if (_breath == null) return;
            _view.Breath.ApplyAnimationClock(ScaleTransform.ScaleYProperty, null);
            _breath = null;
        }

        private void StartBreath()
        {
            if (!_running) return;
            if (_breath != null) { _breath.Controller.Resume(); return; }
            var breath = new DoubleAnimation(1, 1.014, TimeSpan.FromMilliseconds(1850))
            {
                AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever,
                EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
            };
            Timeline.SetDesiredFrameRate(breath, 24);
            _breath = breath.CreateClock();
            _view.Breath.ApplyAnimationClock(ScaleTransform.ScaleYProperty, _breath);
        }

        internal void PlayIllustration(LayeredPose figure, IPoseEffect act)
        {
            BeginIllustration();
            // Hold the current scale through the whole illustration. A second
            // vertical animation here would stretch the face and the props.
            if (_breath != null) _breath.Controller.Pause();
            _view.Sprite.Show(figure, true, act);
        }

        internal void EndIllustration()
        {
            if (_breath != null) _breath.Controller.Resume();
        }

        internal void Show(string outfit, Pose pose, bool replay = false, bool immediate = false)
        {
            string key = outfit + "-" + pose;
            CurrentReward = null;
            bool campus = outfit == CampusAct.Outfit;
            var clip = campus ? CampusAct.For(pose) : null;
            if (campus) StopBreath();
            else StartBreath();
            if (clip != null)
            {
                // The approved cuts begin on frame zero. Do not stack the
                // generic transition or spring over the prop's own timing.
                if (replay || immediate) ClearBounce();
                _view.Sprite.Show(clip.Figure, replay, clip, immediate || replay || _spriteKey!=key);
            }
            else
            {
                var tap = TapAct.For(pose);
                _view.Sprite.Show(GetPose(key,tap),replay,campus ? null : tap,immediate);
            }
            if (_spriteKey == key) return;
            ClearParticles();
            _blink.Stop();
            _view.BlinkOverlay.Visibility = Visibility.Collapsed;
            _spriteKey = key;
            if (!campus && pose == Pose.Idle)
            {
                // Use only the eye region of the closed-eye frame. The body stays pixel-aligned.
                _view.Eyelids.Source = ClosedEyes(outfit);
                if (_running) ScheduleBlink();
            }
        }

        private void ScheduleBlink()
        {
            _blink.Interval = TimeSpan.FromMilliseconds(_random.Next(2800, 5900));
            _blink.Start();
        }

        private void OnBlink(object sender, EventArgs args)
        {
            if (_view.BlinkOverlay.Visibility == Visibility.Visible)
            {
                _view.BlinkOverlay.Visibility = Visibility.Collapsed;
                ScheduleBlink();
            }
            else
            {
                _view.BlinkOverlay.Visibility = Visibility.Visible;
                _blink.Interval = TimeSpan.FromMilliseconds(145);
            }
        }

        internal void Run(bool enabled)
        {
            if (_running == enabled) return;
            _running = enabled;
            _view.Sprite.Run(enabled);
            if (enabled)
            {
                StartBreath();
                if (_spriteKey == "Red-Idle" || _spriteKey == "White-Idle") ScheduleBlink();
            }
            else
            {
                _view.LocationChanged -= DragLocationChanged;
                CurrentReward = null;
                StopBreath();
                _blink.Stop();
                _view.BlinkOverlay.Visibility = Visibility.Collapsed;
                ClearParticles();
            }
        }

        // Each key is a time in milliseconds followed by its value. Transient
        // animations replace one another and always return to the foot anchor.
        private static void Play(Animatable target, DependencyProperty property, params double[] keys)
        {
            keys[1] = (double)target.GetValue(property);
            var animation = new DoubleAnimationUsingKeyFrames { FillBehavior = FillBehavior.Stop };
            for (int i = 0; i < keys.Length; i += 2)
                animation.KeyFrames.Add(new EasingDoubleKeyFrame(keys[i + 1], KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(keys[i])),
                    new SineEase { EasingMode = EasingMode.EaseInOut }));
            target.BeginAnimation(property, animation);
        }

        internal void PickUp()
        {
            ClearParticles();
            _lastLeft = _view.Left;
            _view.LocationChanged += DragLocationChanged;
            _view.Sprite.Impulse(18);
            var rocking = new DoubleAnimationUsingKeyFrames { RepeatBehavior = RepeatBehavior.Forever };
            foreach (var frame in new[] { new double[] {0,0}, new double[] {205,-3.2}, new double[] {615,3.2}, new double[] {820,0} })
            {
                rocking.KeyFrames.Add(new SplineDoubleKeyFrame(frame[1], TimeSpan.FromMilliseconds(frame[0]),
                    new KeySpline(.4, 0, .6, 1)));
            }
            _view.Tilt.BeginAnimation(RotateTransform.AngleProperty, rocking);
            _view.Lift.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(-9, TimeSpan.FromMilliseconds(120)));
        }

        private void DragLocationChanged(object sender, EventArgs e)
        {
            _view.Sprite.Impulse((_view.Left - _lastLeft) * .52);
            _lastLeft = _view.Left;
        }

        internal void Land()
        {
            _view.LocationChanged -= DragLocationChanged;
            _view.Sprite.Impulse(-28);
            Play(_view.Tilt, RotateTransform.AngleProperty, 0, _view.Tilt.Angle, 180, 0);
            Play(_view.Lift, TranslateTransform.YProperty, 0, _view.Lift.Y, 130, 0, 235, -4, 365, 0);
            Play(_view.Spring, ScaleTransform.ScaleYProperty, 0, 1, 130, .961, 235, 1.013, 365, 1);
        }

        private void ClearBounce()
        {
            _view.Spring.BeginAnimation(ScaleTransform.ScaleYProperty, null);
            _view.Lift.BeginAnimation(TranslateTransform.YProperty, null);
            _view.Tilt.BeginAnimation(RotateTransform.AngleProperty, null);
        }

        internal void React(Pose pose)
        {
            if (!_running) return;
            if (_spriteKey == CampusAct.Outfit+"-"+pose && pose != Pose.Idle && CampusAct.For(pose) != null) return;
            if (TapAct.For(pose) != null)
            {
                // The tap's own clock moves the whole figure and all its props.
                // End a preceding Heart bounce rather than stacking two jumps.
                ClearBounce();
                return;
            }
            if (pose == Pose.Rest)
            {
                Play(_view.Tilt, RotateTransform.AngleProperty, 0, 0, 510, -3, 1350, 0);
                return;
            }
            if (pose == Pose.Work) return;
            double energy = pose == Pose.Heart ? 1 : pose == Pose.Idle ? .32 : .63;
            _view.Sprite.Impulse(28 * energy);
            Play(_view.Spring, ScaleTransform.ScaleYProperty, 0, 1, 80, 1 - .021 * energy, 210, 1 + .012 * energy, 385, 1);
            Play(_view.Lift, TranslateTransform.YProperty, 0, 0, 80, 0, 230, -12 * energy, 390, 0, 475, -2 * energy, 570, 0);
            Play(_view.Tilt, RotateTransform.AngleProperty, 0, 0, 190, -2.6 * energy, 350, 1.4 * energy, 540, 0);
            if (pose == Pose.Heart || pose == Pose.Reward || pose == Pose.Idle) Burst(pose == Pose.Heart);
        }

        private static readonly Geometry Heart = Geometry.Parse("M 10,19 C 9,17 0,11 0,6 C 0,0 7,-1 10,4 C 14,-1 20,0 20,6 C 20,11 13,17 10,19 Z");
        private static readonly Geometry Star = Geometry.Parse("M10,0 Q11,9 20,10 Q11,11 10,20 Q9,11 0,10 Q9,9 10,0 Z");
        private void Burst(bool hearts)
        {
            ClearParticles();
            bool fitting = _view.Closet.IsVisible;
            for (int i = 0; i < 8; i++)
            {
                int side = i % 2 == 0 ? 1 : -1;
                bool heart = hearts && i % 3 != 0;
                double size = fitting ? _random.Next(8, 14) : _random.Next(10, 22);
                var offset = new TranslateTransform();
                var glyph = new Path
                {
                    Data = heart ? Heart : Star, Stretch = Stretch.Uniform,
                    Fill = heart ? Brushes.LightCoral : Brushes.Goldenrod, Stroke = Brushes.White, StrokeThickness = 1.35,
                    Width = size, Height = size, RenderTransform = offset
                };
                double start = fitting ? _random.Next(39, 47) : _random.Next(51, 76);
                Canvas.SetLeft(glyph, _view.Width / 2 + side * start - size / 2);
                Canvas.SetTop(glyph, _random.Next(151, 251));
                _view.Sparkles.Children.Add(glyph);
                int end = _random.Next(730, 1100);
                Play(offset, TranslateTransform.XProperty, 0, 0, end, side * (fitting ? _random.Next(10, 16) : _random.Next(32, 72)));
                Play(offset, TranslateTransform.YProperty, 0, 0, end, -(fitting ? _random.Next(29, 47) : _random.Next(63, 98)));
                var opacity = new DoubleAnimationUsingKeyFrames();
                opacity.KeyFrames.Add(new LinearDoubleKeyFrame(0, TimeSpan.Zero));
                opacity.KeyFrames.Add(new LinearDoubleKeyFrame(1, TimeSpan.FromMilliseconds(110 + i * 24)));
                opacity.KeyFrames.Add(new LinearDoubleKeyFrame(.94, TimeSpan.FromMilliseconds(end * .6)));
                opacity.KeyFrames.Add(new LinearDoubleKeyFrame(0, TimeSpan.FromMilliseconds(end)));
                glyph.BeginAnimation(UIElement.OpacityProperty, opacity);
            }
            _clear.Start();
        }

        private void ClearParticles()
        {
            _clear.Stop();
            _view.Sparkles.Children.Clear();
        }
    }
}
