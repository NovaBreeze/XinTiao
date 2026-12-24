using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace XinTiao
{
    public partial class MainWindow
    {
        private readonly DispatcherTimer _gardenClock = new DispatcherTimer { Interval=TimeSpan.FromMilliseconds(32) };
        private readonly Func<Point> _gardenPosition;
        private Point _gardenPoint;

        private readonly PatCharge _charge = new PatCharge();
        private readonly DispatcherTimer _chargeClock = new DispatcherTimer(DispatcherPriority.Render)
            { Interval=TimeSpan.FromMilliseconds(25) };

        private void ClearCharge()
        {
            _chargeClock.Stop();
            _charge.Reset();
            ChargeArc.Visibility=Visibility.Collapsed;
        }

        private void RefreshCharge()
        {
            var now=AwakeNow();
            double age=_charge.Age(now);
            if (_charge.ValueAt(now)<=0 || (_charge.Full && _interaction!=null &&
                _interaction.Kind==InteractionKind.Charge && age*1000>=PatCharge.PopMilliseconds+PatCharge.FadeMilliseconds))
            {
                ClearCharge();
                return;
            }
            ChargeArc.Show(_charge.DisplayAt(now),age,_charge.Full,_outfit==CampusAct.Outfit);
        }

        private void ChargeStroke(bool preview,double offset)
        {
            // Use the same clock for painting and accumulating, independent of sprite age.
            _charge.Add(AwakeNow());
            if (_charge.Full && !preview) CreditGame(BondGame.Charge);
            PlayInteraction(InteractionKind.Pat,preview,offset,true);
            RefreshCharge();
            _chargeClock.Start();
        }

        private bool AdvanceCharge(InteractionAct act)
        {
            if (act==null || !act.Collecting) return false;
            // An interrupted pop must not become a second, ordinary gesture.
            if (!_chargeClock.IsEnabled) { Resume(); return true; }
            if (_charge.Full)
            {
                PlayInteraction(InteractionKind.Charge,act.Preview);
                return true;
            }
            if (!act.Preview) return false;
            ChargeStroke(true,0);
            return true;
        }

        private bool GardenBusy
        {
            get { return _charge.Full || (_interaction!=null && (_interaction.GardenPointer || _interaction.Kind==InteractionKind.Charge)); }
        }

        private void StartGarden(InteractionKind kind)
        {
            // Start after the tap has released mouse capture. A still cursor
            // leaves the illustrated path running until the animation ends.
            _gardenPoint=_gardenPosition==null?new Point():_gardenPosition();
            PlayInteraction(kind,false);
        }

        private void Garden_Tick(object sender,EventArgs e)
        {
            var act=_interaction;
            if (act==null || !_gardenClock.IsEnabled) return;
            double age=Sprite.PoseAge;
            // The transparent gaps around the pet stay click-through.
            if (!act.Preview && act.GardenPointer && _gardenPosition!=null && Mouse.Captured==null &&
                Mouse.LeftButton==MouseButtonState.Released && Mouse.RightButton==MouseButtonState.Released &&
                Mouse.MiddleButton==MouseButtonState.Released && Mouse.XButton1==MouseButtonState.Released &&
                Mouse.XButton2==MouseButtonState.Released)
                FollowGarden(_gardenPosition(),age);
            string line=act.GardenLine(age);
            CheckLanding(act,age);
            if (Words.Text!=line) Words.Text=line;
        }

        private void FollowGarden(Point local,double age)
        {
            if (!InteractionAvailable || _interaction==null || !_interaction.GardenPointer || _interaction.Preview) return;
            if ((local-_gardenPoint).Length<3) return;
            double k=305/Sprite.ActualHeight;
            var stage=new Point(216+(local.X-PetLayer.ActualWidth/2)*k,358+(local.Y-(PetLayer.ActualHeight+Sprite.ActualHeight)/2)*k);
            if (stage.X<0 || stage.X>432 || stage.Y<0 || stage.Y>388) return;
            if (!_interaction.Follow(stage,age)) return;
            _gardenPoint=local;
            _reaction.Stop();
            _reaction.Interval=TimeSpan.FromMilliseconds(_interaction.TailMilliseconds);
            _reaction.Start();
        }

    }
}
