using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace XinTiao
{
    public partial class MainWindow
    {
        private static readonly Geometry StartGlyph = Geometry.Parse("M1,0L11,6L1,12Z");
        private static readonly Geometry StopGlyph = Geometry.Parse("M0,0H10V10H0Z");
        private static readonly Brush WorkingBrush = new SolidColorBrush(Color.FromRgb(100, 144, 82));
        private static readonly Brush RestBrush = new SolidColorBrush(Color.FromRgb(212, 135, 71));

        private void OpenPanel(Page page)
        {
            switch (page)
            {
                case Page.Pay:
                    SetHeading("计薪面板", "Coin");
                    Portrait(PayPortrait, _salary.Working ? "Work" : "Heart");
                    RefreshPay();
                    break;
                case Page.Closet:
                    SetHeading("我的衣橱", "Hanger");
                    PreviewDress();
                    break;
                case Page.Journal:
                    OpenAlbum();
                    break;
                case Page.Settings:
                    SetHeading("计薪设置", "Cog");
                    Portrait(SettingsPortrait, _outfit == "White" ? "Greet" : "Work");
                    SaveSettings.Content = _salary.Working ? "保存并继续上班" : "保存并开始上班";
                    break;
                case Page.Companion:
                    SetHeading("日常陪伴", "Daisy");
                    FillDailyRows();
                    break;
                case Page.Bond:
                    OpenBond();
                    break;
            }
        }

        private void SetHeading(string title, string icon)
        {
            Heading.Text = title;
            HeadingIcon.Template = (ControlTemplate)FindResource(icon);
        }

        private void Portrait(Image image, string pose)
        {
            string key = _outfit + "-" + pose;
            if ((string)image.Tag == key) return;
            if (_outfit == CampusAct.Outfit)
            {
                image.Source = pose=="Heart" ? CampusAct.Portraits.Purse : _motion.IllustratedPose(_outfit,Pose.Work).Art;
                image.Tag = key;
                return;
            }
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri("pack://application:,,,/XinTiao;component/Assets/Characters/" + key + ".png");
            bitmap.DecodePixelHeight = 260;
            bitmap.EndInit();
            bitmap.Freeze();
            image.Source = bitmap;
            image.Tag = key;
        }

        private void RefreshPay()
        {
            PayToday.Text = Amount.Text;
            PayTotal.Text = "¥" + _salary.Total.ToString("N2");
            PayRate.Text = "¥" + _salary.Rate.ToString("N4");
            WorkTitle.Text = _salary.WorkTitle();
            if (_salary.NewWorkday)
            {
                Milestone.Value = 0;
                MilestoneText.Text = "开工后 3～5 分钟";
                return;
            }
            Milestone.Value = _salary.DailyProgress;
            int seconds = (int)Math.Ceiling(_salary.DailyRemaining);
            MilestoneText.Text = (_salary.Working ? "还需 " : "上班后还需 ") +
                (seconds >= 60 ? (seconds / 60) + " 分 " : "") + (seconds % 60) + " 秒";
        }

        // Both wardrobe templates scale the full drawing about the shoe line.
        public static Transform CampusScale
        {
            get
            {
                double k=CampusArt.FullHeight/CampusArt.Height;
                var scale=new ScaleTransform(k,k);
                scale.Freeze();
                return scale;
            }
        }

        private void PlaceInCloset()
        {
            JKDress.CommandParameter=CampusAct.Wardrobe.Value;
            bool red = _outfit == "Red";
            Selector.SetIsSelected(RedDress, red);
            Selector.SetIsSelected(WhiteDress, _outfit == "White");
            Selector.SetIsSelected(JKDress, _outfit == CampusAct.Outfit);
            Board.UpdateLayout();
            var card = red ? RedDress : _outfit == "White" ? WhiteDress : JKDress;
            var slot = (FrameworkElement)card.Template.FindName("Still", card);
            Point center = slot.TranslatePoint(new Point(slot.ActualWidth / 2, slot.ActualHeight / 2), PetLayer);
            double dx = center.X - PetLayer.ActualWidth / 2, dy = center.Y - PetLayer.ActualHeight / 2;
            Character.Width = card.ActualWidth - 10;
            Character.Height = slot.ActualHeight;
            Character.Margin = Sparkles.Margin = new Thickness(dx, dy, -dx, -dy);
        }

        private string ConfigureSalary(TextBox amount, TextBox workdays, TextBox dailyHours)
        {
            double salary, days, hours;
            string error = ReadSettings(amount,workdays,dailyHours,out salary,out days,out hours);
            if (error != null) return error;
            try { _salary.Configure(salary,days,hours); }
            catch (ArgumentOutOfRangeException) { return "请检查工资和工时的数值范围"; }
            return null;
        }

        private static string ReadSettings(TextBox amount, TextBox workdays, TextBox dailyHours,
                                           out double salary, out double days, out double hours)
        {
            days = hours = 0;
            if (!Number(amount.Text, 1e12, out salary)) return "月薪需大于 0，且不超过 1 万亿元";
            if (!Number(workdays.Text, 366, out days)) return "月工作日需大于 0，且不超过 366 天";
            if (!Number(dailyHours.Text, 168, out hours)) return "每日工时需大于 0，且不超过 168 小时";
            double rate = salary / (days * hours * 3600);
            return rate > 0 && !double.IsInfinity(rate) ? null : "请检查工资和工时的数值范围";
        }

        private void Estimate_Changed(object sender, TextChangedEventArgs e)
        {
            InputError.Text = "";
            UpdateEstimate();
        }

        private void UpdateEstimate()
        {
            double salary, days, hours;
            if (ReadSettings(SalaryBox,WorkdaysBox,HoursBox,out salary, out days, out hours) != null)
            {
                EstimateTitle.Text = "月薪与工时";
                Estimate.Text = "填好后就能预览每秒收入";
                return;
            }
            double rate = salary / (days * hours * 3600);
            EstimateTitle.Text = "预计时薪  ¥" + (rate * 3600).ToString("N2");
            Estimate.Text = "每秒  ¥" + rate.ToString("N4");
        }
    }
}
