using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace XinTiao
{
    public partial class MainWindow
    {
        // A single pending gesture for this figure. No polling or desktop-wide
        // mouse hook. Capture and the system drag threshold still belong to Pet_Down.
        private readonly DispatcherTimer _gesture = new DispatcherTimer(DispatcherPriority.Input);
        private InteractionKind _waiting;
        private Point _cheekOrigin;
        private int _cheekSide;
        private bool _nearSeen, _held;
        private TimeSpan _nextNear, _pressStart;

        private PetCursors _petCursors;
        private readonly DispatcherTimer _patCursorTimer = new DispatcherTimer(DispatcherPriority.Render)
            { Interval = TimeSpan.FromMilliseconds(40) };
        private int _patFrame;

        private int CursorFrame(Point point)
        {
            if (!_patEnabled || !InteractionAvailable || !Sprite.OnCrown(point)) return PetCursors.Pointing;
            // The stroke which completes a charge still gets its final pat.
            if (_patCursorTimer.IsEnabled) return 2 + _patFrame;
            return GardenBusy ? PetCursors.Pointing : PetCursors.Palm;
        }

        private void InitializePageCursors()
        {
            // The menu and the detached journal have separate WPF event routes.
            // Buttons can already have handled the query with their stock hand.
            var handler = new QueryCursorEventHandler(Page_QueryCursor);
            AddHandler(Mouse.QueryCursorEvent, handler, true);
            Pocket.AddHandler(Mouse.QueryCursorEvent, handler, true);
            Journal.AddHandler(Mouse.QueryCursorEvent, handler, true);
        }

        private void Page_QueryCursor(object sender, QueryCursorEventArgs e)
        {
            // Keep the figure's palm and specialized cursors such as the text caret.
            if (e.Cursor != null && e.Cursor != Cursors.Hand && e.Cursor != Cursors.Arrow) return;
            e.Cursor = GetPetCursor((UIElement)sender, PetCursors.Pointing);
            e.Handled = true;
        }

        private Cursor GetPetCursor(UIElement surface, int frame)
        {
            if (_closing) return Cursors.Hand;
            var source = PresentationSource.FromVisual(surface);
            double scale = source == null || source.CompositionTarget == null
                ? 1 : source.CompositionTarget.TransformToDevice.M11;
            int size = Math.Max(32, Math.Min(192, (int)Math.Round(40 * scale)));
            if (_petCursors == null || _petCursors.Size != size)
            {
                if (_petCursors != null) _petCursors.Dispose();
                _petCursors = new PetCursors(size);
            }
            return _petCursors.Get(frame);
        }

        private Cursor FigureCursor(Point point)
        {
            return GetPetCursor(Character, _page == Page.Pet ? CursorFrame(point) : PetCursors.Pointing);
        }

        private void Character_QueryCursor(object sender, QueryCursorEventArgs e)
        {
            e.Cursor = FigureCursor(e.GetPosition(Sprite));
            e.Handled = true;
        }

        // Only animate after HeadStroke accepts a gesture, never on a preview or a dwell.
        private void StartPatCursor()
        {
            _patCursorTimer.Stop();
            _patFrame = 0;
            _patCursorTimer.Start();
            if (Character.IsMouseOver) Mouse.UpdateCursor();
        }

        private void PatCursor_Tick(object sender, EventArgs e)
        {
            if (++_patFrame >= PetCursors.Beats) StopPatCursor();
            else if (Character.IsMouseOver) Mouse.UpdateCursor();
        }

        private void StopPatCursor()
        {
            if (!_patCursorTimer.IsEnabled) return;
            _patCursorTimer.Stop();
            if (Character.IsMouseOver) Mouse.UpdateCursor();
        }

        private bool WaitingForHold
        {
            get { return _gesture.IsEnabled && _waiting==InteractionKind.Hold; }
        }

        private bool Holding
        {
            get { return _held && _pressed && _interaction!=null && _interaction.Kind==InteractionKind.Hold; }
        }

        private void WaitFor(InteractionKind kind,int milliseconds)
        {
            _gesture.Stop();
            _waiting=kind;
            _gesture.Interval=TimeSpan.FromMilliseconds(milliseconds);
            _gesture.Start();
        }

        private void CancelDwell()
        {
            if (!WaitingForHold) _gesture.Stop();
            _cheekSide=0;
        }

        private void StopHover()
        {
            _stroke.Reset();
            CancelDwell();
            _nearSeen=true;
        }

        private void LeaveFigure()
        {
            StopPatCursor();
            StopHover();
            _nearSeen=false;
        }

        private void ResetPointer()
        {
            if (_pressed) EndPress();
            if (Character.IsMouseCaptured) Character.ReleaseMouseCapture();
            LeaveFigure();
        }

        private bool CanHover(InteractionKind kind)
        {
            if (!InteractionAvailable || GardenBusy) return false;
            // Incidental approaches never displace a deliberate gesture.
            if (_interaction==null) return true;
            return kind==InteractionKind.Cheek && (_interaction.Kind==InteractionKind.Near ||
                _interaction.Kind==InteractionKind.Cheek || LiveTyping);
        }

        private void ObservePointer(Point point,TimeSpan now)
        {
            if (_patCursorTimer.IsEnabled && !Sprite.OnCrown(point)) StopPatCursor();
            if (!InteractionAvailable || GardenBusy) { StopHover(); return; }
            if (Sprite.OnCrown(point))
            {
                CancelDwell();
                _nearSeen=true;
                CheckPat(point,now);
                return;
            }
            _stroke.Reset();
            int side=Sprite.CheekSide(point);
            if (side!=0)
            {
                _nearSeen=true;
                if (!_cheekEnabled || !CanHover(InteractionKind.Cheek)) { CancelDwell(); return; }
                // Leave this cheek before it can fire again, even if an animated
                // change to the hit area generates a synthetic MouseMove.
                if (_cheekSide!=side || (_gesture.IsEnabled && (point-_cheekOrigin).Length>6))
                {
                    _cheekSide=side;
                    _cheekOrigin=point;
                    WaitFor(InteractionKind.Cheek,450);
                }
                return;
            }
            if (_cheekSide!=0) CancelDwell();
            if (_nearSeen) return;
            _nearSeen=true;
            if (_nearEnabled && now>=_nextNear && CanHover(InteractionKind.Near))
                WaitFor(InteractionKind.Near,290);
        }

        private void Gesture_Tick(object sender,EventArgs e)
        {
            if (!_gesture.IsEnabled) return;
            if (WaitingForHold)
            {
                if (Character.IsMouseCaptured && Mouse.LeftButton==MouseButtonState.Pressed &&
                    !IsDrag(Mouse.GetPosition(this)-_down)) StartHold();
                else _gesture.Stop();
                return;
            }
            if (!Character.IsMouseOver || Mouse.Captured!=null || Mouse.LeftButton!=MouseButtonState.Released ||
                Mouse.RightButton!=MouseButtonState.Released || Mouse.MiddleButton!=MouseButtonState.Released ||
                Mouse.XButton1!=MouseButtonState.Released || Mouse.XButton2!=MouseButtonState.Released)
            {
                StopHover();
                return;
            }
            CompleteDwell(Mouse.GetPosition(Sprite),AwakeNow());
        }

        private void CompleteDwell(Point point,TimeSpan now)
        {
            if (!_gesture.IsEnabled || WaitingForHold) return;
            _gesture.Stop();
            if (!CanHover(_waiting) || Sprite.OnCrown(point)) return;
            int side=Sprite.CheekSide(point);
            if (_waiting==InteractionKind.Cheek)
            {
                if (!_cheekEnabled || side!=_cheekSide || (point-_cheekOrigin).Length>6)
                {
                    CancelDwell();
                    return;
                }
            }
            else
            {
                if (!_nearEnabled || side!=0 || now<_nextNear) return;
                _nextNear=now+TimeSpan.FromSeconds(6);
            }
            _schedule.Contact(now);
            if (_waiting==InteractionKind.Cheek) CreditGesture();
            PlayInteraction(_waiting,false,side);
        }

        private void BeginPress(TimeSpan now)
        {
            StopPatCursor();
            _held=false;
            _pressStart=now;
            if (_holdEnabled && CanPlayInteraction) WaitFor(InteractionKind.Hold,550);
        }

        private void StartHold()
        {
            if (!WaitingForHold) return;
            _gesture.Stop();
            if (!_pressed || !_holdEnabled || !CanPlayInteraction) return;
            _held=true;
            PlayInteraction(InteractionKind.Hold,false);
        }

        // Consume a completed hold even if an earned gift has superseded it.
        // Keep the pose through release without replaying the entry effects.
        private bool EndPress()
        {
            _gesture.Stop();
            if (Holding)
            {
                _reaction.Stop();
                _reaction.Interval=TimeSpan.FromSeconds(Math.Max(.84,_interaction.Duration*.001-Sprite.PoseAge));
                _reaction.Start();
            }
            bool consumed=_held;
            _pressed=_held=false;
            return consumed;
        }
    }
}
