using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using XinTiao;

internal static class WindowChecks
{
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private static readonly string StartupFolder = Path.GetFullPath("模拟 启动");
    private static MainWindow window;
    private static T Part<T>(string name) { return (T)window.FindName(name); }
    private static object Field(string name) { return typeof(MainWindow).GetField(name, Private).GetValue(window); }
    private static T Motion<T>(string name)
    {
        var figure = Part<FrameworkElement>("Sprite");
        return (T)figure.GetType().GetProperty(name, Private).GetValue(figure, null);
    }
    private static void Invoke(string name, params object[] args) { typeof(MainWindow).GetMethod(name, Private).Invoke(window, args); }
    private static ContextMenu Menu { get { return Part<Grid>("PetLayer").ContextMenu; } }
    private static void CloseMenu() { if (Menu.IsOpen) { Menu.IsOpen=false; Pump(80); } }
    private static void Click(string name)
    {
        CloseMenu();
        Invoke(name + "_Click", null, new RoutedEventArgs());
    }
    private static void Press(string name) { Part<Button>(name).RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); }
    // Move just the isolated session's previous settlement back by five paid
    // minutes. The next real UI tick still handles scheduling, logging and playback.
    private static void ReachFirstGift()
    {
        var salary = Field("_salary");
        var stamp = salary.GetType().GetField("_lastClock", Private);
        stamp.SetValue(salary, (long)stamp.GetValue(salary) - TimeSpan.FromMinutes(5).Ticks);
    }
    private static string Label(string name) { return Part<TextBlock>(name).Text; }
    private static string CurrentItem()
    {
        object animation = Field("_motion");
        object reward = animation.GetType().GetProperty("CurrentReward", Private).GetValue(animation,null);
        return reward == null ? null : (string)reward.GetType().GetField("Name", Private).GetValue(reward);
    }
    private static bool CanClick(string name)
    {
        var element = Part<FrameworkElement>(name);
        var host = Window.GetWindow(element);
        host.UpdateLayout();
        var center = new Point(element.ActualWidth / 2, element.ActualHeight / 2);
        var hit = host.InputHitTest(element.TranslatePoint(center, host)) as DependencyObject;
        return hit != null && (hit == element || element.IsAncestorOf(hit));
    }
    private static void Check(bool ok, string text)
    {
        if (!ok) throw new Exception(text);
        Console.WriteLine("PASS " + text);
    }

    private static void Pump(int ms)
    {
        var frame = new DispatcherFrame();
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(ms) };
        timer.Tick += delegate { timer.Stop(); frame.Continue = false; };
        timer.Start();
        Dispatcher.PushFrame(frame);
    }

    private static readonly DrawingVisual preview = new DrawingVisual();

    private static void Capture(string name, DrawingContext sheet = null, int column = 0, int row = 0)
    {
        var book = Part<Viewbox>("Journal");
        var root = book.IsVisible ? book : (FrameworkElement)window.Content;
        root.UpdateLayout();
        var bmp = new RenderTargetBitmap((int)Math.Ceiling(root.ActualWidth*2), (int)Math.Ceiling(root.ActualHeight*2), 192, 192, PixelFormats.Pbgra32);
        bmp.Render(root);
        double height = 344 * root.ActualHeight / root.ActualWidth;
        if (sheet != null) sheet.DrawImage(bmp, new Rect(column * 344, row * 388 + (388-height)/2, 344, height));
        SaveImage(name, bmp);
    }

    private static void SaveImage(string name, BitmapSource bmp)
    {
        var enc = new PngBitmapEncoder();
        enc.Frames.Add(BitmapFrame.Create(bmp));
        using (var file = File.Create(name + ".png")) enc.Save(file);
    }

    [System.Runtime.InteropServices.DllImport("user32.dll", EntryPoint="GetWindowLongW")]
    private static extern int GetWindowLong(IntPtr hwnd, int index);

    private static void CheckAltTab(Window host, string state)
    {
        var hwnd = new System.Windows.Interop.WindowInteropHelper(host).Handle;
        int style = GetWindowLong(hwnd, -20);
        const int toolWindow = 0x80, appWindow = 0x40000;
        Check(host.IsVisible && !host.ShowInTaskbar && (style & (toolWindow | appWindow)) == toolWindow,
            state + " excludes Alt+Tab (exStyle 0x" + style.ToString("X") + ")");
    }

    private static void Open()
    {
        // Supply an isolated folder before the window or any menu can read the startup setting.
        window = (MainWindow)Activator.CreateInstance(typeof(MainWindow),Private,null,
            new object[]{StartupFolder, AppDomain.CurrentDomain.BaseDirectory},null);
        window.WindowStartupLocation = WindowStartupLocation.Manual;
        window.Left = window.Top = -8000;
        window.ShowActivated = false;
        window.Opacity = 0;
        window.Show();
        Pump(250);
    }

    private static void Tap()
    {
        var mouse = new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left);
        mouse.RoutedEvent = UIElement.MouseLeftButtonDownEvent;
        Invoke("Pet_Down", null, mouse);
        if (!(bool)Field("_pressed")) throw new Exception("Mouse down did not arm the tap");
        mouse.RoutedEvent = UIElement.MouseLeftButtonUpEvent;
        Invoke("Pet_Up", null, mouse);
    }

    private static int[] TapFrame()
    {
        // Sample the figure below the outer breathing transform and above the
        // desktop. A progress change here has to come from the tap itself.
        var image = new RenderTargetBitmap(384,456,192,192,PixelFormats.Pbgra32);
        image.Render(Part<FrameworkElement>("Sprite"));
        var pixels = new int[384 * 456];
        image.CopyPixels(pixels,384*4,0);
        return pixels;
    }

    private static int[] ReadPixels(BitmapSource image)
    {
        if (image.Format != PixelFormats.Bgra32)
            image = new FormatConvertedBitmap(image, PixelFormats.Bgra32, null, 0);
        var data = new int[image.PixelWidth * image.PixelHeight];
        image.CopyPixels(data, image.PixelWidth * 4, 0);
        return data;
    }

    private static void CheckTapHair(string key)
    {
        var figure = Part<FrameworkElement>("Sprite");
        var pose = figure.GetType().GetField("_current", Private).GetValue(figure);
        var art = (BitmapSource)pose.GetType().GetField("Art", Private).GetValue(pose);
        var eyes = (Point)pose.GetType().GetField("EyeLine", Private).GetValue(pose);
        var original = new BitmapImage(new Uri("pack://application:,,,/XinTiao;component/Assets/Taps/" + key + ".png"));
        int[] before = ReadPixels(original), after = ReadPixels(art);
        int w = art.PixelWidth, h = art.PixelHeight;
        var crown = new System.Collections.Generic.List<int>();
        for (int i = 0; i < before.Length; i++)
        {
            int x = i%w, y = i/w;
            if ((before[i] >> 24) != (after[i] >> 24)) throw new Exception(key + " altered transparency");
            if (before[i] != after[i] && (y >= h*.71 || (Math.Abs(x-eyes.X) < 38 && Math.Abs(y-eyes.Y) < 24)))
                throw new Exception(key + " changed eye or skirt pixels");
            int c = before[i];
            if (y < h*.14 && (c >> 24) == -1 && ((c >> 16)&255) - (c&255) >= 20) crown.Add(after[i]);
        }
        // Match the main brown in Red-Idle and White-Idle. Median sampling is
        // insensitive to different widths of the painted highlight and outline.
        crown.Sort((a,b) => ((a >> 16)&255).CompareTo((b >> 16)&255));
        var middle = crown.Skip(crown.Count*45/100).Take(crown.Count/10).ToArray();
        double r = middle.Average(c => (c >> 16)&255);
        double g = middle.Average(c => (c >> 8)&255);
        double bChannel = middle.Average(c => c&255);
        Check(art.IsFrozen && Math.Abs(r-98) < 7 && Math.Abs(g-65) < 7 && Math.Abs(bChannel-54) < 7,
            key + " idle hair palette and protected features " + Math.Round(r) + "/" + Math.Round(g) + "/" + Math.Round(bChannel));
    }

    private static void CheckTapMovement(string key)
    {
        var first = TapFrame();
        Pump(650);
        var second = TapFrame();
        int changed = 0, face = 0, solid = 0;
        for (int i = 0; i < first.Length; i++)
        {
            int x = i % 384, y = i / 384;
            bool eyes = x >= 146 && x < 234 && y >= 130 && y < 175;
            if (eyes && (first[i] >> 24) != 0) solid++;
            if (first[i] == second[i]) continue;
            changed++;
            if (eyes) face++;
        }
        Check(solid > 3500 && face == 0 && changed > 50, key + " stable face and moving decorations (" + face + "/" + changed + ")");
    }

    private static string[] TapNames(string outfit)
    {
        if (outfit=="JK") return new[]{"Grade","Soda","Badminton","Taiyaki","PaperPlane","BubbleGum","ChalkCat","Heart","Chase","Bloom"};
        bool white = outfit == "White";
        return new[] { "Heart", "Shy", "Peace", "Butterfly", "Blossom", white ? "Dandelion" : "Strawberry",
            white ? "Bunny" : "Paw", white ? "Wish" : "Cheer", "Chase", "Bloom" };
    }

    private static bool PlayingTap()
    {
        string outfit=(string)Field("_outfit");
        string key=Motion<string>("PoseKey");
        bool garden=key==outfit+"-Chase" || key==outfit+"-Bloom";
        return TapNames(outfit).Any(name=>key==outfit+"-"+name) &&
            ((DispatcherTimer)Field("_reaction")).IsEnabled &&
            ((DispatcherTimer)Field("_gardenClock")).IsEnabled==garden &&
            (Field("_interaction")!=null)==garden;
    }

    private static void TapUntil(string name)
    {
        // The desired card may already have been drawn this round.
        string outfit=(string)Field("_outfit");
        for (int i=0;i<2*TapNames(outfit).Length-1;i++)
        {
            Tap();
            if (!PlayingTap()) throw new Exception("Invalid tap playback: "+Motion<string>("PoseKey"));
            if (Motion<string>("PoseKey")==outfit+"-"+name) return;
        }
        throw new Exception("Missing tap: "+name);
    }

    private static void WaitForTapEnd()
    {
        Pump((int)((DispatcherTimer)Field("_reaction")).Interval.TotalMilliseconds+390);
    }

    private static void CheckTaps(string outfit)
    {
        bool white = outfit == "White";
        string[] expected = TapNames(outfit);
        string previous = null, log = File.ReadAllText("XinTiao.Journal.log"), balance = Label("Amount");
        var gallery = new DrawingVisual();
        using (var dc = gallery.RenderOpen())
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(255,239,223)), null, new Rect(0,0,1250,640));
            for (int round = 0; round < 3; round++)
            {
                var seen = new bool[expected.Length];
                for (int i = 0; i < expected.Length; i++)
                {
                    Tap();
                    string key = Motion<string>("PoseKey");
                    int slot = Array.FindIndex(expected, name => key == outfit + "-" + name);
                    if (slot < 0 || seen[slot] || key == previous || !PlayingTap()) throw new Exception("Invalid tap draw: " + key);
                    previous = key;
                    seen[slot] = true;
                    if (round != 0) continue; // subsequent rounds exercise back-to-back clicks
                    Pump(slot == 0 ? 300 : slot == 3 || white && slot > 4 ? 840 : 650);
                    Check(Label("Words").Length > 0 && Part<Viewbox>("BlinkOverlay").Visibility != Visibility.Visible &&
                        (Part<Canvas>("Sparkles").Children.Count > 0) == (slot == 0) && CanClick("Character"), key + " tap and effects");
                    var image = new RenderTargetBitmap(688,776,192,192,PixelFormats.Pbgra32);
                    image.Render((Grid)window.Content);
                    dc.DrawImage(new CroppedBitmap(image, new Int32Rect(94,0,500,618)),
                        new Rect(slot%5*250,slot/5*320,250,309));
                    if (slot == 0) SaveImage(white ? "heart" : "heart-red", image);
                    else if (slot >= 8)
                    {
                        var frame=TapFrame();
                        Pump(220);
                        Check(!frame.SequenceEqual(TapFrame()),key+" animates with a stationary pointer");
                    }
                    else
                    {
                        CheckTapHair(key);
                        CheckTapMovement(key);
                    }
                }
            }
        }
        var board = new RenderTargetBitmap(1875,960,144,144,PixelFormats.Pbgra32);
        board.Render(gallery);
        SaveImage("taps-" + outfit, board);
        Console.WriteLine("PASS " + outfit + " three rounds of ten distinct poses with no boundary repeats");
        WaitForTapEnd();
        Check(Motion<string>("PoseKey") == outfit + "-Idle" && !Motion<bool>("Transitioning") &&
            Part<Canvas>("Sparkles").Children.Count == 0 && Label("Words") == "", outfit + " automatic recovery");
        Check(Label("Amount") == balance && File.ReadAllText("XinTiao.Journal.log") == log, "taps leave salary and journal untouched");
    }

    private static BitmapSource MenuSnapshot(string name, FrameworkElement root)
    {
        root.UpdateLayout();
        var parent=(FrameworkElement)VisualTreeHelper.GetParent(root);
        var image = new RenderTargetBitmap((int)Math.Ceiling(parent.ActualWidth*2),
            (int)Math.Ceiling(parent.ActualHeight*2),192,192,PixelFormats.Pbgra32);
        // Keep the host invisible while rendering the unattenuated menu face.
        parent.Opacity=0;
        root.Opacity=1;
        image.Render(root);
        root.Opacity=0;
        var pixels=ReadPixels(image);
        Check(pixels.Count(pixel=>(uint)pixel>>24==255)>pixels.Length/5,name+" rendered on paper");
        SaveImage(name,image);
        return image;
    }

    private static void MenuOverview(params BitmapSource[] menus)
    {
        var board = new DrawingVisual();
        var w = menus.Sum(item=>item.Width)+20;
        var h = menus.Max(item=>item.Height)+20;
        using (var dc=board.RenderOpen())
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(255,237,219)),null,new Rect(0,0,w,h));
            double x=10;
            foreach (var item in menus)
            {
                dc.DrawImage(item,new Rect(x,(h-item.Height)/2,item.Width,item.Height));
                x+=item.Width;
            }
        }
        var image=new RenderTargetBitmap((int)(2*w),(int)(2*h),192,192,PixelFormats.Pbgra32);
        image.Render(board);
        SaveImage("menus",image);
    }

    private static BitmapSource Portrait(System.Drawing.Icon icon)
    {
        return System.Windows.Interop.Imaging.CreateBitmapSourceFromHIcon(
            icon.Handle,Int32Rect.Empty,BitmapSizeOptions.FromEmptyOptions());
    }

    private static bool HasHairSilhouette(int[] pixels, int size)
    {
        // The two locks are separate below the chin, with no circular fill or frame.
        int row=(size*27/32)*size;
        return (uint)pixels[0]>>24==0 && (uint)pixels[row+size/2]>>24==0 &&
            (uint)pixels[row+size/5]>>24==255 && (uint)pixels[row+size*4/5]>>24==255 &&
            pixels.Count(p=>(uint)p>>24>=128)>pixels.Length/2;
    }

    private static int[] TrayPixels(string outfit)
    {
        var tray = (System.Windows.Forms.NotifyIcon)Field("_tray");
        var icon = tray.Icon;
        var image = Portrait(icon);
        var pixels = ReadPixels(image);
        Check(tray.Visible && icon.Size == System.Windows.Forms.SystemInformation.SmallIconSize &&
            HasHairSilhouette(pixels,image.PixelWidth),
            outfit + " native tray icon follows the hair silhouette");
        SaveImage("tray-"+outfit,image);
        return pixels;
    }

    private static void TrayOverview()
    {
        var board = new DrawingVisual();
        using (var dc = board.RenderOpen())
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(251,246,241)),null,new Rect(0,0,1272,128));
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(38,39,45)),null,new Rect(0,128,1272,128));
            int column = 0;
            foreach (string outfit in new[]{"Red","White","JK"})
            {
                int x=column++ * 424+22;
                var uri = new Uri("/XinTiao;component/Assets/Tray/"+outfit+".ico",UriKind.Relative);
                foreach (int size in new[]{96,48,36,32,28,24,20,16})
                using (var stream=Application.GetResourceStream(uri).Stream)
                using (var icon=new System.Drawing.Icon(stream,size,size))
                {
                    var frame=Portrait(icon);
                    var pixels=ReadPixels(frame);
                    // On the JK portrait, the bun is centered over a wider face.
                    int row=(size/6)*size;
                    bool hair=outfit=="JK" ? (uint)pixels[row+size/2]>>24>200 &&
                        (uint)pixels[row+size/6]>>24<50 && (uint)pixels[size*2/3*size+size/5]>>24>170
                        : HasHairSilhouette(pixels,size);
                    Check(frame.PixelWidth==size && frame.PixelHeight==size && hair,outfit+" hair silhouette at "+size+" px");
                    dc.DrawImage(frame,new Rect(x,64-size/2,size,size));
                    dc.DrawImage(frame,new Rect(x,192-size/2,size,size));
                    x+=size+12;
                }
            }
        }
        var image=new RenderTargetBitmap(1272,256,96,96,PixelFormats.Pbgra32);
        image.Render(board);
        SaveImage("tray-portraits",image);
    }

    private static void CheckTrayOutfit(string outfit)
    {
        var tray=(System.Windows.Forms.NotifyIcon)Field("_tray");
        var uri=new Uri("/XinTiao;component/Assets/Tray/"+outfit+".ico",UriKind.Relative);
        var size=System.Windows.Forms.SystemInformation.SmallIconSize;
        using(var stream=Application.GetResourceStream(uri).Stream)
        using(var icon=new System.Drawing.Icon(stream,size))
            Check(tray.Visible && tray.Icon.Size==size &&
                ReadPixels(Portrait(tray.Icon)).SequenceEqual(ReadPixels(Portrait(icon))),
                "native tray follows "+outfit);
    }

    private static void CheckDressSwitches()
    {
        Click("Closet");
        foreach (var outfit in new[] { "White", "JK", "Red", "JK", "White" })
        {
            Press(outfit + "Dress");
            CheckTrayOutfit(outfit);
            // Inspect the first frame before a timer can finish a stale dissolve.
            Check(Motion<string>("PoseKey") == outfit + "-Idle" && !Motion<bool>("Transitioning") &&
                  Math.Abs(Part<Grid>("Character").Margin.Left-(outfit=="White"?0:outfit=="Red"?-96:96)) < 5,
                  outfit + " appears immediately in its own closet slot");
        }
        Pump(220);
        Check(Part<TranslateTransform>("Lift").Y < 0 &&
              Part<Canvas>("Sparkles").Children.Cast<UIElement>().Any(star => star.Opacity > 0),
              "outfit change keeps bounce and visible stars");
    }

    // Explicit --menu run only. Use native menu popups with transparent test
    // roots so the window, popup focus and nested placement still participate.
    private static readonly string[] MenuRecords={"d0:0@2","d0:1@2","d0:2@2","d1:0@2","d1:1@2","d1:2@2","d2:0@2","d0:0@2","s1"};

    private static void CheckMenus()
    {
        File.WriteAllLines("XinTiao.Salary.ini",new[]{"salary=100","workdays=21.75","hours=8","working=0"});
        File.WriteAllLines("XinTiao.Journal.log",MenuRecords);
        Open();
        Invoke("Resume");
        var menu=Part<Grid>("PetLayer").ContextMenu;
        var pin=Part<MenuItem>("PinMenu");
        var startup=Part<MenuItem>("StartupMenu");
        var shortcut=Path.Combine(StartupFolder,"XinTiao.lnk");
        var redIcon=TrayPixels("Red");
        TrayOverview();
        var reset=Part<MenuItem>("ResetMenu");
        var outfit=Part<MenuItem>("OutfitAction");
        var journal=Part<MenuItem>("JournalMenu");
        menu.Opacity=0;
        menu.Placement=PlacementMode.AbsolutePoint;
        menu.HorizontalOffset=20;
        menu.VerticalOffset=20;
        Invoke("PetMenu_Opening",null,null);
        menu.IsOpen=true;
        Pump(160);
        Check(menu.IsOpen && outfit.IsVisible && pin.IsChecked && !Part<MenuItem>("RevealMenu").IsVisible &&
            (string)outfit.Header=="送一束花" && window.FindName("WorkMenu")==null && !menu.Items.OfType<MenuItem>().Any(i=>Equals(i.Header,"计薪设置")) && Label("WorkLabel")=="开始上班","red desktop actions and pinned status");
        var scroll=(ScrollViewer)menu.Template.FindName("MenuScroll",menu);
        Check(scroll.ScrollableHeight<1 && menu.ActualWidth<560 && journal.ActualWidth>150,"desktop menu fits at full height");
        CheckPageHands("PayMenu","InteractionMenu");
        var red=MenuSnapshot("menu-red",menu);
        Check(startup.IsVisible && startup.IsEnabled && startup.IsCheckable && !startup.IsChecked &&
            !Directory.Exists(StartupFolder),"startup defaults off, opening the menu does not create a shortcut");
        CheckSidePages(menu);
        ActivateItem(reset);
        Check(menu.IsOpen && Part<Button>("ResetToday").IsVisible && Part<Button>("ResetTotal").IsVisible,"both reset scopes visible");
        MenuSnapshot("menu-reset",menu);
        menu.IsOpen=false;
        Pump(100);
        typeof(MenuItem).GetMethod("OnClick",Private).Invoke(pin,null);
        Pump(100);
        Check(!window.Topmost && File.ReadAllLines("XinTiao.ini").Contains("topmost=0"),"pin persists");
        CheckAltTab(window,"unpinned pet");
        ActivateItem(startup);
        Check(startup.IsChecked && File.Exists(shortcut),"desktop switch creates a shortcut in the isolated folder");
        dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
        dynamic link = shell.CreateShortcut(shortcut);
        Check((string)link.TargetPath == typeof(MainWindow).Assembly.Location &&
            (string)link.WorkingDirectory == Environment.CurrentDirectory && string.IsNullOrEmpty((string)link.Arguments),
            "shortcut uses the actual executable, correct working directory and no arguments");
        CheckDressSwitches(); Click("Back");
        var whiteIcon=TrayPixels("White");
        Check(!redIcon.SequenceEqual(whiteIcon),"changing outfit updates the tray portrait");
        window.Close();
        Open();
        Check(whiteIcon.SequenceEqual(TrayPixels("White")),"saved outfit restores the tray portrait");
        menu=Part<Grid>("PetLayer").ContextMenu;
        menu.Opacity=0;
        menu.Placement=PlacementMode.AbsolutePoint;
        menu.HorizontalOffset=20;
        menu.VerticalOffset=20;
        pin=Part<MenuItem>("PinMenu");
        outfit=Part<MenuItem>("OutfitAction");
        journal=Part<MenuItem>("JournalMenu");
        startup=Part<MenuItem>("StartupMenu");
        Click("Work");
        Invoke("PetMenu_Opening",null,null);
        menu.IsOpen=true;
        Pump(150);
        Check(pin.IsVisible && !pin.IsChecked && (string)outfit.Header=="翻一页书" &&
            outfit.Icon==window.FindResource("PocketPages") && Label("WorkLabel")=="下班","white dress, book and working state");
        var white=MenuSnapshot("menu-white",menu);
        Check(startup.IsChecked && startup.IsEnabled,"startup shortcut is detected after relaunch");
        scroll=(ScrollViewer)menu.Template.FindName("MenuScroll",menu);
        menu.MaxHeight=338;
        Pump(60);
        var last=(MenuItem)menu.Items[menu.Items.Count-1];
        last.Focus(); last.BringIntoView();
        Pump(60);
        Check(scroll.ScrollableHeight>0 && scroll.VerticalOffset>0,"short screens can reach exit");
        MenuSnapshot("menu-short",menu);
        menu.IsOpen=false;
        Pump(100);
        menu.ClearValue(FrameworkElement.MaxHeightProperty);
        Click("Hide");
        Invoke("Tray_MouseUp",null,new System.Windows.Forms.MouseEventArgs(System.Windows.Forms.MouseButtons.Right,1,0,0,0));
        Pump(160);
        Check(menu.IsOpen && !window.IsVisible && Part<MenuItem>("RevealMenu").IsVisible &&
            !pin.IsVisible && !outfit.IsVisible && !Part<MenuItem>("HideMenu").IsVisible,"tray menu while hidden");
        var tray=MenuSnapshot("menu-tray",menu);
        MenuOverview(red,white,tray);
        Check(startup.IsVisible && startup.IsChecked,"startup switch is available from tray");
        ActivateItem(startup);
        Check(!File.Exists(shortcut) && !window.IsVisible && !startup.IsChecked,"tray switch removes the shortcut without revealing the pet");
        Invoke("Tray_MouseUp",null,new System.Windows.Forms.MouseEventArgs(System.Windows.Forms.MouseButtons.Right,1,0,0,0));
        Pump(160);
        typeof(MenuItem).GetMethod("OnClick",Private).Invoke(journal,null);
        Pump(180);
        Check(menu.IsOpen && !window.IsVisible && Part<Button>("HarvestLink").IsVisible,"tray can browse both books while hidden");
        Press("HarvestLink");Pump(100);
        Press("FullBook");Pump(150);
        Check(!menu.IsOpen,"full collection dismisses the tray menu");
        Check(window.IsVisible,"tray journal restores the window");
        Check(Part<Viewbox>("Journal").IsVisible,"tray journal displays the collection on the restored window");
        CheckAltTab(window,"pet restored from tray");
        CheckAltTab(Window.GetWindow(Part<Viewbox>("Journal")),"journal opened from tray");
        Check(File.ReadAllLines("XinTiao.Journal.log").SequenceEqual(MenuRecords),"tray journal preserves the original record");
        Click("Back");
        Click("Hide");
        Invoke("Tray_MouseUp",null,new System.Windows.Forms.MouseEventArgs(System.Windows.Forms.MouseButtons.Right,1,0,0,0));
        Pump(160);
        ActivateItem(Part<MenuItem>("InteractionMenu"));
        Check(menu.IsOpen && !window.IsVisible && Part<ItemsControl>("InteractionRows").Items.Count==8,"hidden tray browses all eight options");
        DailyPart<Button>(0,"Play","InteractionRows").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Pump(85);
        Check(menu.IsOpen && window.IsVisible && Motion<string>("PoseKey")=="White-Pat","tray preview restores the pet and keeps options");
        ActivateItem(Part<MenuItem>("RevealMenu"));
        Check(!menu.IsOpen && window.IsVisible,"tray reveal restores pet");
        Invoke("PetMenu_Opening",null,null);
        Check(pin.Visibility==Visibility.Visible && outfit.Visibility==Visibility.Visible &&
            Part<MenuItem>("RevealMenu").Visibility==Visibility.Collapsed,"desktop options return after tray");
        link.TargetPath=typeof(WindowChecks).Assembly.Location;
        link.Save();
        byte[] other=File.ReadAllBytes(shortcut);
        Invoke("PrepareMenu",false);
        Check(!startup.IsEnabled && !startup.IsChecked && other.SequenceEqual(File.ReadAllBytes(shortcut)),
            "an unrelated shortcut with the same name is protected");
        File.Delete(shortcut);
        Invoke("PrepareMenu",true);
        Check(startup.IsEnabled && !startup.IsChecked && !File.Exists(shortcut),"menu rechecks the folder without rewriting external changes");
        window.Close();
    }

    private static void ActivateItem(MenuItem item)
    {
        typeof(MenuItem).GetMethod("OnClick",Private).Invoke(item,null);
        Pump(180);
    }

    private static void CheckSidePages(ContextMenu menu)
    {
        var frame=(Grid)menu.Template.FindName("MenuFrame",menu);
        var anchor=frame.PointToScreen(new Point());
        var pay=Part<MenuItem>("PayMenu");
        var pocket=Part<Grid>("PocketSide");
        ActivateItem(pay);
        Check(menu.IsOpen && pocket.IsVisible && Part<Button>("SideWork").IsVisible && Label("SideToday")==Label("Amount"),"salary appears beside parent");
        MenuSnapshot("menu-pay",menu);
        Press("PocketSettings");Pump(220);
        Check(menu.IsOpen && Part<TextBox>("SideSalary").IsVisible,"nested salary settings");
        CheckPageHands("PocketSide","SideSave");
        Check(QueryCursorOn("SideSalary")==Cursors.IBeam,"popup keeps text cursor on salary input");
        var input=Part<TextBox>("SideSalary");
        // In an invisible test window no OS foreground keyboard is available.
        // Exercise the popup focus scope and WPF's own text input route.
        FocusManager.SetFocusedElement(menu,input);
        input.SelectAll();
        input.RaiseEvent(new TextCompositionEventArgs(Keyboard.PrimaryDevice,
            new TextComposition(InputManager.Current,input,"0")) { RoutedEvent=TextCompositionManager.TextInputEvent });
        Pump(60);
        Check(menu.IsOpen && FocusManager.GetFocusedElement(menu)==input && input.Text=="0",
            "salary box receives routed text input without closing the menu");
        Press("SideSave");
        Check(Label("SideError").Length>0 && Label("Status")=="休息中","invalid edits are rejected without working");
        Part<TextBox>("SideSalary").Text="12345";
        Invoke("OpenSection",Part<MenuItem>("DailyMenu"),true,false);
        Check(Part<TextBox>("SideSalary").IsVisible,"hover preserves a salary draft");
        MenuSnapshot("menu-settings",menu);
        Press("SideBack");Pump(60);
        Check(menu.IsOpen && Part<Button>("PocketSettings").IsVisible,"settings return one level");
        Press("SideClose");Pump(70);
        Check(menu.IsOpen && !pocket.IsVisible,"close only dismisses the side");
        var interaction=Part<MenuItem>("InteractionMenu");
        Invoke("OpenSection",interaction,true,false);
        Pump(240);
        Check(Part<ItemsControl>("InteractionRows").Items.Count==8 && DailyPart<ToggleButton>(5,"Switch","InteractionRows").IsChecked==true,
            "all eight options together and typing defaults on");
        ActivateItem(interaction);
        Check(pocket.IsVisible && menu.IsOpen,"first click pins hover");
        MenuSnapshot("menu-interactions",menu);
        var toggle=DailyPart<ToggleButton>(5,"Switch","InteractionRows");
        // A background popup cannot always acquire keyboard focus. Forcing and
        // dropping native capture there dismisses the popup before the click.
        if (toggle.Focus())
        {
            Check(toggle.CaptureMouse(),"focused switch captures the pointer");
            toggle.ReleaseMouseCapture();
            Pump(65);
        }
        else FocusManager.SetFocusedElement(menu,toggle);
        var activate=typeof(ToggleButton).GetMethod("OnClick",Private);
        activate.Invoke(toggle,null);
        Pump(65);
        Check(menu.IsOpen && toggle.IsChecked==false && !(bool)Field("_typingEnabled"),"toggle stays in the menu");
        activate.Invoke(toggle,null);
        Pump(65);
        Check(menu.IsOpen && toggle.IsChecked==true && (bool)Field("_typingEnabled"),"typing turns back on in place");
        DailyPart<Button>(0,"Play","InteractionRows").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Check(menu.IsOpen && Motion<string>("PoseKey")=="Red-Pat","preview on live figure keeps options open");
        Invoke("Resume");
        ActivateItem(Part<MenuItem>("DailyMenu"));
        Check(Part<ItemsControl>("InteractionRows").Items.Count==6 && DailyPart<Button>(2,"Interval","InteractionRows").IsVisible,
            "daily options with interval picker");
        MenuSnapshot("menu-daily",menu);
        ActivateItem(Part<MenuItem>("ClosetMenu"));
        Press("PocketWhite");Pump(90);
        Check((string)Part<MenuItem>("OutfitAction").Header=="翻一页书" && menu.IsOpen,"outfit changes in place");
        CheckPageHands("PocketWhite","PocketRed");
        MenuSnapshot("menu-closet",menu);
        Press("PocketRed");
        ActivateItem(Part<MenuItem>("JournalMenu"));
        Check(Part<Button>("HeartLink").IsVisible && Part<Button>("HarvestLink").IsVisible && Label("SideTitle")=="手帐","two notebooks together");
        MenuSnapshot("menu-books",menu);
        Press("HarvestLink");Pump(220);
        MenuSnapshot("menu-harvest",menu);
        Check(Part<ItemsControl>("SideStamps").Items.Count==6 && Label("SideCount")=="已点亮 7 / 79","collected gifts exclude legacy and duplicates");
        Press("NextSheet");Pump(90);
        Check(Part<ItemsControl>("SideStamps").Items.Count==1 && !Part<Button>("NextSheet").IsEnabled,"last page shows the remaining gift");
        Press("PrevSheet");Pump(90);
        var presenter=(ContentPresenter)Part<ItemsControl>("SideStamps").ItemContainerGenerator.ContainerFromIndex(0);
        var stamp=(Button)VisualTreeHelper.GetChild(presenter,0);
        stamp.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));Pump(215);
        Check(Label("StampLine").Length>0 && Label("StampCount")=="2 次","gift dialogue and count");
        MenuSnapshot("menu-gift",menu);
        Press("StampPlay");Pump(75);
        Check(CurrentItem()!=null && File.ReadAllLines("XinTiao.Journal.log").SequenceEqual(MenuRecords) && menu.IsOpen,"replay cannot award a second gift");
        Invoke("Resume");Press("SideBack");Press("SideBack");Pump(80);
        Press("HeartLink");Pump(255);
        Check(Part<ItemsControl>("HeartScenes").Items.Count==5,"five bond interactions");
        MenuSnapshot("menu-heart",menu);
        Press("HeartRules");Pump(75);
        Check(Label("SideTitle")=="如何提升","bond details");
        var escape=new KeyEventArgs(Keyboard.PrimaryDevice,PresentationSource.FromVisual(menu),Environment.TickCount,Key.Escape);
        escape.RoutedEvent=Keyboard.PreviewKeyDownEvent;
        Part<StackPanel>("SideRules").RaiseEvent(escape);Pump(55);
        Check(escape.Handled && menu.IsOpen && pocket.IsVisible,"Esc from rules returns to heartbook");
        Check(Label("SideTitle")=="心意手帐" && frame.PointToScreen(new Point())==anchor,"parent stays fixed across navigation");
        Press("SideClose");Pump(60);
        ActivateItem(pay);
        Press("PocketSettings");Pump(70);
        Check(Part<TextBox>("SideSalary").Text=="12345","salary draft survives switching sections");
        Press("SideSave");Pump(85);
        Check(menu.IsOpen && Part<Button>("SideWork").IsVisible && Equals(Part<Button>("SideWork").Content,"下班") &&
            Label("WorkLabel")=="下班","saved salary starts work and updates desktop and menu");
        Press("SideWork");Pump(80);
        Check(menu.IsOpen && Label("WorkLabel")=="开始上班","stop work via salary panel keeps menu");
        CheckPocketBounds(menu,frame,pocket);
    }

    private static void CheckPocketBounds(ContextMenu menu,Grid frame,Grid pocket)
    {
        var area=System.Windows.Forms.Screen.FromPoint(System.Windows.Forms.Cursor.Position).WorkingArea;
        var src=PresentationSource.FromVisual(menu);
        foreach (bool left in new[]{false,true})
        foreach (bool top in new[]{false,true})
        {
            var pt=new System.Drawing.Point(left?area.Right-1:area.Left,top?area.Top:area.Bottom-1);
            Invoke("PlacePocket",pt,area,src);
            Pump(70);
            Invoke("OpenSection",Part<MenuItem>("InteractionMenu"),false,true);
            Pump(215);
            var a=frame.PointToScreen(new Point());
            var b=frame.PointToScreen(new Point(frame.ActualWidth,frame.ActualHeight));
            var c=pocket.PointToScreen(new Point());
            var d=pocket.PointToScreen(new Point(pocket.ActualWidth,pocket.ActualHeight));
            Check(menu.IsOpen && (left?d.X<=a.X:c.X>=b.X) && Math.Min(a.X,c.X)>=area.Left &&
                Math.Max(b.X,d.X)<=area.Right && Math.Min(a.Y,c.Y)>=area.Top && Math.Max(b.Y,d.Y)<=area.Bottom,
                "work area and opening direction at "+pt+" main "+a+".."+b+" side "+c+".."+d);
            if(menu.ActualHeight>=520) Check(Part<ScrollViewer>("SideScroll").ScrollableHeight==0,"eight actions fit after a short page");
            if(left && !top) MenuSnapshot("menu-left",menu);
            var key=new KeyEventArgs(Keyboard.PrimaryDevice,src,Environment.TickCount,Key.Escape);
            key.RoutedEvent=Keyboard.PreviewKeyDownEvent;
            pocket.RaiseEvent(key); Pump(65);
            Check(key.Handled && menu.IsOpen && !pocket.IsVisible,"Esc keeps main menu");
        }
        var small=new System.Drawing.Rectangle(area.Left,area.Top,455,310);
        Invoke("PlacePocket",small.Location,small,src);
        Pump(80);
        Invoke("OpenSection",Part<MenuItem>("InteractionMenu"),false,true);
        Pump(215);
        var sideScroll=Part<ScrollViewer>("SideScroll");
        sideScroll.ScrollToEnd();Pump(75);
        Check(sideScroll.ScrollableHeight>0 && sideScroll.VerticalOffset>0 && pocket.ActualHeight+28<=menu.ActualHeight+1,
            "short cramped work area offers independent side scrolling");
        MenuSnapshot("menu-compact",menu);
        Press("SideClose");Pump(55);
        Invoke("PlacePocket",area.Location,area,src);
        ((ScrollViewer)menu.Template.FindName("MenuScroll",menu)).ScrollToTop();
        Pump(85);
    }

    private static void CheckResetCard(bool total)
    {
        // Synthetic records in the isolated run directory only.
        File.WriteAllLines("XinTiao.Salary.ini",new[]{"salary=3500","today=37.25","total=512.75","working=0","surprise_target=100"});
        File.WriteAllLines("XinTiao.Journal.log",new[]{"d0:0@2","s1","c0@2"});
        Open();
        Invoke("Resume");
        if(total) Click("Hide");
        var menu=Part<Grid>("PetLayer").ContextMenu;
        var reset=Part<MenuItem>("ResetMenu");
        var state=File.ReadAllText("XinTiao.Salary.ini");
        var log=File.ReadAllText("XinTiao.Journal.log");
        menu.Opacity=0;
        for(int step=0;step<4;step++)
        {
            Invoke("PrepareMenu",total);
            menu.IsOpen=true;
            Pump(110);
            ActivateItem(reset);
            Check(!Part<Button>("ResetConfirm").IsVisible,"reset requires an explicit choice");
            Press(total?"ResetTotal":"ResetToday");Pump(220);
            Check(menu.IsOpen && Part<Button>("ResetConfirm").IsVisible && !Part<Button>("ResetConfirm").IsKeyboardFocused && window.IsVisible!=total,
                "clear confirmation stays by the main menu with safe focus");
            if(step==0)
            {
                MenuSnapshot(total?"reset-all":"reset-today",menu);
                Press("ResetCancel");
                Check(menu.IsOpen && Part<Button>("ResetToday").IsVisible,"cancel returns to choices");
            }
            else if(step==1) Press("SideClose");
            else if(step==2) ActivateItem(Part<MenuItem>("DailyMenu"));
            else
            {
                Press("ResetConfirm");
                Pump(210);
                Check(!menu.IsOpen,"confirmation dismisses the menu");
            }
            CloseMenu();
            Check(!Part<Button>("ResetConfirm").IsVisible,"dismissed card releases choices");
            if(step!=3) Check(state==File.ReadAllText("XinTiao.Salary.ini") && log==File.ReadAllText("XinTiao.Journal.log") && window.IsVisible!=total,
                "cancel and dismissal preserve salary, journal and visibility");
        }
        var saved=File.ReadAllLines("XinTiao.Salary.ini");
        Check(saved.Contains("today=0") && saved.Contains(total?"total=0":"total=512.75") &&
            File.ReadAllText("XinTiao.Journal.log")=="" && window.IsVisible!=total,
            total?"tray confirmation clears both balances and journal":"today confirmation keeps total and clears journal");
        window.Close();
    }

    private static void DrawIdle()
    {
        typeof(MainWindow).GetField("_hover", Private).SetValue(window,false);
        Invoke("Idle_Tick",null,EventArgs.Empty);
    }

    private static void CheckIdle()
    {
        File.WriteAllLines("XinTiao.Salary.ini",new[] { "salary=626400","workdays=21.75","hours=8","working=0","today=0","total=0" });
        File.WriteAllText("XinTiao.Journal.log","d2:0"+Environment.NewLine);
        Open();
        var clock = (DispatcherTimer)Field("_clock");
        clock.Stop();
        var idle = (DispatcherTimer)Field("_idle");
        var reaction = (DispatcherTimer)Field("_reaction");
        var log = File.ReadAllText("XinTiao.Journal.log");
        foreach (string outfit in new[]{"Red","White"})
        {
            Click("Closet");
            Press(outfit+"Dress");
            Click("Back");
            Invoke("Pet_Enter",null,null);
            Invoke("Idle_Tick",null,EventArgs.Empty);
            Check(Motion<string>("PoseKey")==outfit+"-Idle" && !(bool)Field("_playingIdle"),"hover postpones idle selection");
            string[] cards = outfit=="Red"
                ? new[]{"Work","Idle-Hair","Idle-Peek","Idle-Hum","Idle-Bubbles","Idle-Puff","Idle-Pinwheel"}
                : new[]{"Work","Idle-Hem","Idle-Shell","Idle-Chick","Idle-Crane","Idle-Daydream","Idle-Fireflies"};
            var previous="";
            for (int round=0;round<3;round++)
            {
                var seen=new bool[7];
                for (int i=0;i<7;i++)
                {
                    if (!idle.IsEnabled || idle.Interval.TotalSeconds<15 || idle.Interval.TotalSeconds>28)
                        throw new Exception("Incorrect idle interval");
                    DrawIdle();
                    string key=Motion<string>("PoseKey");
                    int slot=Array.FindIndex(cards,name=>key==outfit+"-"+name);
                    if(slot<0 || seen[slot] || key==previous || reaction.IsEnabled || !(bool)Field("_playingIdle") ||
                        Label("Words")!="" || Part<Viewbox>("BlinkOverlay").IsVisible)
                        throw new Exception("Invalid idle clip "+key);
                    seen[slot]=true;
                    previous=key;
                    if (round==0)
                    {
                        Pump(710);
                        Capture(key);
                        if (slot!=0)
                        {
                            var breath=Part<ScaleTransform>("Breath");
                            double scale=breath.ScaleY;
                            CheckTapMovement(key);
                            if(scale!=breath.ScaleY) throw new Exception(key+" distorted by breathing");
                        }
                        if (i==2)
                        {
                            // Change out and back mid-round without consuming cards.
                            Click("Closet");
                            Press(outfit=="Red"?"WhiteDress":"RedDress");
                            Press(outfit+"Dress");
                            Click("Back");
                            if((bool)Field("_playingIdle")) throw new Exception("Idle resumed in wardrobe");
                            continue;
                        }
                    }
                    Invoke("Idle_Tick",null,EventArgs.Empty);
                    if ((bool)Field("_playingIdle") || Motion<string>("PoseKey")!=outfit+"-Idle")
                        throw new Exception(key+" did not return to rest");
                }
            }
            Check(File.ReadAllText("XinTiao.Journal.log")==log && Label("Status")=="休息中",
                outfit+" three silent rounds of seven including classic, no repeat or accounting change");
        }
        typeof(MainWindow).GetField("_hover", Private).SetValue(window,false);
        idle.Interval=TimeSpan.FromMilliseconds(50);
        Pump(360);
        Check((bool)Field("_playingIdle") && !reaction.IsEnabled,"timer starts a quiet action");
        Invoke("Pet_Enter",null,null);
        Pump((int)idle.Interval.TotalMilliseconds+120);
        Check(!(bool)Field("_playingIdle") && Motion<string>("PoseKey")=="White-Idle" && idle.IsEnabled,
            "real timer returns to idle even on hover");
        double resting=Part<ScaleTransform>("Breath").ScaleY;
        Pump(320);
        Check(Part<ScaleTransform>("Breath").ScaleY!=resting,"breathing resumes after a quiet clip");
        DrawIdle();
        Tap();
        Check(reaction.IsEnabled && !idle.IsEnabled && !(bool)Field("_playingIdle") && Label("Words").Length>0,
            "direct tap replaces an idle action");
        Invoke("Resume");
        DrawIdle();
        Invoke("TryDaily",DateTime.Today.AddDays(1).AddHours(8),TimeSpan.FromDays(500));
        Check(Field("_daily").ToString()=="Morning" && !idle.IsEnabled,"scheduled greeting takes priority over idle");
        Click("Work");
        Invoke("Resume");
        // The timer, tap and greeting checks used the first three cards.
        // Finish that round before checking the next seven as a single deck.
        for(int i=0;i<4;i++) { DrawIdle(); DrawIdle(); }
        var workingRound=new System.Collections.Generic.HashSet<string>();
        for(int i=0;i<7;i++)
        {
            DrawIdle();
            string key=Motion<string>("PoseKey");
            if(!workingRound.Add(key)) throw new Exception("Repeated working break "+key);
            if(key=="White-Idle" && idle.Interval.TotalMilliseconds!=6500) throw new Exception("Wrong standing break duration");
            DrawIdle();
            if(Motion<string>("PoseKey")!="White-Work") throw new Exception("Lost working pose");
        }
        Check(workingRound.Contains("White-Idle") && Label("Status")=="上班中","working breaks include the original pause and return to reading");
        DrawIdle();
        if (Motion<string>("PoseKey")=="White-Idle") { DrawIdle(); DrawIdle(); }
        ReachFirstGift();
        clock.Start();
        for (int i=0;i<24 && CurrentItem()==null;i++) Pump(100);
        Check(CurrentItem()!=null && !idle.IsEnabled && !(bool)Field("_playingIdle") &&
              File.ReadAllText("XinTiao.Journal.log")!=log,"reward interrupts idle immediately and is recorded");
        window.Close();
    }

    private static void CheckPanels(DrawingContext sheet)
    {
        // A stable, synthetic workday for the screenshots. The process runs in
        // its own new test directory, never next to the user's account.
        File.WriteAllLines("XinTiao.Salary.ini", new[] { "salary=12800", "workdays=21.75", "hours=8", "today=37.25",
            "total=1258.16", "last_start_date=" + DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
            "working=0", "surprise_target=100" });
        File.WriteAllLines("XinTiao.Journal.log", new[] { "c0", "d7:0", "s4", "d3:2", "d1:1", "s0", "d4:0", "d0:0", "d5:0", "s3" });
        Open();
        Invoke("Resume");
        Pump(400);
        Invoke("Pet_Enter", null, null);
        Capture("desktop");
        Check(CanClick("Balance") && CanClick("WorkButton"), "desktop income and work buttons receive pointer events");
        Press("Balance");
        Pump(80);
        Check(Part<Grid>("PayPanel").IsVisible && !Motion<bool>("Running") && Label("PayToday") == Label("Amount"),
            "balance opens the pay panel");
        Check(Part<ProgressBar>("Milestone").Value == 0 && Label("MilestoneText").Contains("35 分"),
            "a migrated workday starts a fresh timed interval independent of earnings");
        Capture("pay-off");
        Press("PayWork");
        Click("Pay");
        Pump(90);
        Check(Label("Status") == "上班中" && (string)Part<Button>("PayWork").Content == "下班", "pay panel starts work");
        Capture("pay", sheet, 0, 0);
        Check(CanClick("PayWork"), "work button on ticket receives pointer events");
        string before = Label("PayToday");
        // The first tick can fall just after starting work, before a whole
        // cent is visible. Allow a full second tick on a busy dispatcher.
        for (int i=0;i<25 && Label("PayToday")==before;i++) Pump(100);
        Check(Label("PayToday") != before, "earnings refresh with panel open");
        Press("PayWork");
        Check(Label("Status") == "休息中", "pay panel stops work");
        Click("Closet");
        Pump(1300);
        Capture("outfits", sheet, 1, 0);
        Check(CanClick("RedDress") && CanClick("Character"), "live preview does not block the other outfit");
        Check(Part<Grid>("Character").ActualHeight == 114 && Math.Abs(Part<Grid>("Character").Margin.Left)<1, "live fitting over selected outfit");
        Click("Back");
        Pump(80);
        Check(Part<Grid>("Character").ActualHeight == 228 && Part<Grid>("Character").Margin.Left == 0, "restore normal desktop scale");
        Click("Journal");
        Pump(80);
        Capture("collection", sheet, 0, 1);
        var tiles = Part<UniformGrid>("Stamps");
        Check(tiles.Children.Count == 6 && tiles.Children[2].TranslatePoint(new Point(), tiles).Y <
            tiles.Children[3].TranslatePoint(new Point(), tiles).Y, "three columns, two rows");
        Check(Label("CollectionSize").Contains("0 / 79") && Label("CardTitle") == "神秘藏品", "legacy records cannot light new slots");
        Part<RadioButton>("CareerItems").IsChecked = true;
        Check(Label("CardWords").Contains(4000.ToString("N0")) && !Part<Button>("AlbumReplay").IsEnabled,
            "legacy records remain separate from the new first threshold");
        Press("LegacyToggle");
        Pump(90);
        Press("NextPage");
        Check(tiles.Children.Count == 3 && !Part<Button>("NextPage").IsEnabled, "last partial legacy page");
        Part<RadioButton>("SurpriseItems").IsChecked = true;
        Check(tiles.Children.Count == 3 && !Part<Button>("PreviousPage").IsEnabled, "surprise filter resets page");
        Part<RadioButton>("CareerItems").IsChecked = true;
        Check(tiles.Children.Count == 1, "cumulative filter");
        Part<RadioButton>("DailyItems").IsChecked = true;
        Check(tiles.Children.Count == 6 && Label("CollectionSize")=="6 件 · 6 种", "legacy daily filter");
        Part<RadioButton>("AllItems").IsChecked = true;
        Check(Label("CollectionSize")=="10 件 · 9 种", "merge duplicate stickers across sources");
        var log = File.ReadAllText("XinTiao.Journal.log");
        string balance = Label("Amount");
        SelectCard(1);
        Check(Label("CollectedCount").Contains("× 2") && Label("CardTitle")=="奶茶", "legacy milk tea merges both tracks");
        Press("AlbumReplay");
        Pump(1730);
        Check(AlbumPose()=="White-Butterfly" && Label("CardWords").Contains("珍珠") && !Motion<bool>("Running"),
            "milk tea replay with fingertip pose and dialogue on the page");
        Capture("milk-tea");
        Pump(2700);
        Check(AlbumPose()==null && Part<FrameworkElement>("LargeArt").IsVisible && Label("CardTitle")=="奶茶", "natural return to large art");
        Part<RadioButton>("CareerItems").IsChecked = true;
        Press("AlbumReplay");
        Pump(1800);
        Capture("headphones");
        Check(Label("CardTitle")=="耳机" && AlbumPose()=="White-Shy" &&
            ((DispatcherTimer)Field("_albumClock")).Interval.TotalSeconds==6, "cumulative headphones on intact shy pose");
        Click("Closet");
        Check(AlbumPose()==null && Part<Grid>("Closet").IsVisible && window.Width==344 && window.Height==388, "closet cancels replay and restores pet size");
        Check(Label("Amount")==balance && Label("Status")=="休息中" && File.ReadAllText("XinTiao.Journal.log")==log, "replay never awards or starts salary");
        Click("Journal");
        Press("JournalSettings");
        Pump(70);
        Check(Part<Border>("Settings").IsVisible && Label("Estimate").Contains((12800.0 / 626400).ToString("N4")), "journal links to live rate estimate");
        Capture("preferences", sheet, 1, 1);
        Check(CanClick("SalaryBox") && CanClick("SaveSettings"), "settings controls receive pointer events");
        foreach (string name in new[] { "SalaryBox", "WorkdaysBox", "HoursBox" })
        {
            var field = Part<TextBox>(name);
            string prior = field.Text;
            field.Text = "0";
            Press("SaveSettings");
            Check(Label("InputError").Length > 0 && Label("Status") == "休息中", "invalid setting " + name);
            field.Text = prior;
        }
        Part<TextBox>("SalaryBox").Text = "626400";
        Check(Label("Estimate").Contains(1.0.ToString("N4")) && Label("InputError").Length == 0, "editing updates estimate and clears error");
        Click("Back");
        Click("Settings");
        Check(Part<TextBox>("SalaryBox").Text == "12800" && Label("Status") == "休息中", "cancel preserves salary and work state");
        window.Close();

        File.WriteAllText("XinTiao.Journal.log", "");
        Open();
        Click("Journal");
        Capture("empty");
        Check(Label("CollectionSize").Contains("0 / 79") && !Part<Button>("LegacyToggle").IsVisible &&
            !Part<Button>("AlbumReplay").IsEnabled && Label("CardWords").Contains("35 分钟"), "empty journal shows a full catalogue and time hint");
        window.Close();
    }

    private static T DailyPart<T>(int row,string name,string list="DailyRows")
    {
        window.UpdateLayout();
        var items=Part<ItemsControl>(list);
        var presenter=(ContentPresenter)items.ItemContainerGenerator.ContainerFromIndex(row);
        return (T)items.ItemTemplate.FindName(name,presenter);
    }

    private static void OpenInteractions()
    {
        CloseMenu();
        Menu.Opacity=0;
        Invoke("PrepareMenu",false);
        Menu.IsOpen=true;
        Pump(70);
        ActivateItem(Part<MenuItem>("InteractionMenu"));
    }

    private static void ToggleInteraction(int row,bool value)
    {
        var button=DailyPart<ToggleButton>(row,"Switch","InteractionRows");
        button.IsChecked=value;
        button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
    }

    private static void Strokes(int time,double y,params double[] xs)
    {
        foreach (double x in xs)
        {
            Invoke("CheckPat",new Point(x,y),TimeSpan.FromMilliseconds(time));
            time+=70;
        }
    }

    private static double ChargeAt(double seconds)
    {
        var charge=Field("_charge");
        var last=(TimeSpan)charge.GetType().GetField("_last",Private).GetValue(charge);
        return (double)charge.GetType().GetMethod("ValueAt",Private).Invoke(charge,
            new object[]{last+TimeSpan.FromSeconds(seconds)});
    }

    private static void FillCharge(string look)
    {
        var arc=Part<FrameworkElement>("ChargeArc");
        var reaction=(DispatcherTimer)Field("_reaction");
        Check(arc.IsVisible && !arc.IsHitTestVisible && ChargeAt(0)==30 && Motion<string>("PoseKey")==look+"-Pat",
            look+" three strokes give only 30% on a click-through arc");
        Check(ChargeAt(2)==30 && ChargeAt(3)==25 && ChargeAt(8)==0,"2 s grace, then 5% per second to zero");
        for(int n=4;n<=9;n++) Strokes(1860+(n-3)*360,40,n%2==0?115:76);
        Check(ChargeAt(0)==90 && Motion<string>("PoseKey")==look+"-Pat","nine pats still charging "+look);
        Pump(285);
        var bitmap=new RenderTargetBitmap(280,312,96,96,PixelFormats.Pbgra32);
        bitmap.Render(arc);
        var px=ReadPixels(bitmap);
        Check(px.Where((p,i)=>i%280<105 && (p>>24)!=0).Count()>500 &&
              !px.Where((p,i)=>i%280>=140 && (p>>24)!=0).Any(),look+" curved meter paints only on the left");
        Capture("arc-"+look);
        Strokes(4380,40,115);
        Check(ChargeAt(0)==100 && arc.IsVisible && reaction.Interval.TotalMilliseconds==400,
            "full heart pops before the celebration");
        Strokes(4740,40,76);
        Pump(725);
        Check(!arc.IsVisible && !((DispatcherTimer)Field("_chargeClock")).IsEnabled &&
              Motion<string>("PoseKey")==look+"-Charge" && reaction.Interval.TotalMilliseconds==3180,
              look+" the original full reaction takes over once");
    }

    private static void Beats(int time,int n)
    {
        for(int i=0;i<n;i++) Invoke("TypingPulse",TimeSpan.FromMilliseconds(time+132*i));
    }

    private static void MouseButtonEvent(bool down)
    {
        var e=new MouseButtonEventArgs(Mouse.PrimaryDevice,Environment.TickCount,MouseButton.Left)
            { RoutedEvent=down?UIElement.MouseLeftButtonDownEvent:UIElement.MouseLeftButtonUpEvent };
        Invoke(down?"Pet_Down":"Pet_Up",null,e);
    }

    private static void CheckPointer(string look)
    {
        // Exercise the figure's projected hit areas and the same one-shot callbacks
        // as a stationary pointer without moving the user's system cursor.
        var delay=(DispatcherTimer)Field("_gesture");
        var reaction=(DispatcherTimer)Field("_reaction");
        var now=TimeSpan.FromHours(look=="Red"?2:3);
        var body=new Point(94,158);
        var cheek=new Point(look=="Red"?74:118,look=="JK"?84:98);
        Invoke("Resume");Invoke("LeaveFigure");
        Invoke("ObservePointer",body,now);
        Check(delay.IsEnabled && delay.Interval.TotalMilliseconds==290,look+" approach waits for a pause");
        Invoke("LeaveFigure");
        Invoke("CompleteDwell",body,now);
        Check(!delay.IsEnabled && Field("_interaction")==null,"passing by stays quiet");
        Invoke("ObservePointer",body,now);
        Invoke("ObservePointer",cheek,now);
        Check(delay.IsEnabled && delay.Interval.TotalMilliseconds==450,"cheek replaces pending approach");
        Invoke("ObservePointer",new Point(74,40),now);
        Invoke("ObservePointer",new Point(110,40),now+TimeSpan.FromMilliseconds(60));
        Invoke("ObservePointer",new Point(76,40),now+TimeSpan.FromMilliseconds(120));
        Check(!delay.IsEnabled && Motion<string>("PoseKey")==look+"-Pat","crown wins over both dwell gestures");
        Invoke("ObservePointer",cheek,now);
        Check(!delay.IsEnabled,"dwell cannot displace a pat");
        Invoke("Resume");Invoke("LeaveFigure");
        Invoke("ObservePointer",body,now);Invoke("CompleteDwell",body,now);
        Check(Motion<string>("PoseKey")==look+"-Near" && reaction.Interval.TotalMilliseconds==2240,look+" greeting");
        Pump(325); Capture("near-"+look);
        Invoke("ObservePointer",cheek,now);Invoke("CompleteDwell",cheek,now);
        Check(Motion<string>("PoseKey")==look+"-Cheek" && reaction.Interval.TotalMilliseconds==2150 &&
            !Part<Viewbox>("BlinkOverlay").IsVisible,look+" cheek interrupts greeting");
        Pump(455);Capture("cheek-"+look);
        Invoke("ObservePointer",cheek,now);
        Check(!delay.IsEnabled,"same cheek stays latched until pointer moves away");
        var cel=TapFrame();
        Pump(255);
        Check(!cel.SequenceEqual(TapFrame()),look+" cheek accents progress");
        Tap();
        Check(PlayingTap() && !delay.IsEnabled,
            "short click still draws the next tap during cheek");
        Invoke("Resume");Invoke("LeaveFigure");
        Invoke("ObservePointer",body,now+TimeSpan.FromSeconds(3));
        Check(!delay.IsEnabled,"greeting cooldown");
        Invoke("LeaveFigure");Invoke("ObservePointer",body,now+TimeSpan.FromSeconds(7));
        Check(delay.IsEnabled,"new visit after cooldown");
        MouseButtonEvent(true);
        Check(delay.IsEnabled && delay.Interval.TotalMilliseconds==550 && (bool)Field("_pressed"),
            "press postpones hold and cancels approach");
        Invoke("StartHold");
        Check(Motion<string>("PoseKey")==look+"-Hold" && reaction.Interval.TotalMilliseconds==2620 &&
            (bool)Field("_held") && !delay.IsEnabled,look+" hold owns this press");
        Pump(590); Capture("hold-"+look);
        Beats(16000,5);
        if (look=="White") Pump(2150);
        Check(Motion<string>("PoseKey")==look+"-Hold","sustained hold keeps the pose");
        MouseButtonEvent(false);
        Check(Motion<string>("PoseKey")==look+"-Hold" && !(bool)Field("_pressed") && !(bool)Field("_held") &&
            reaction.IsEnabled && reaction.Interval.TotalMilliseconds>=839,"release preserves tail without random tap");
        if (look=="White")
        {
            Pump(980);
            Check(Motion<string>("PoseKey")==look+"-Idle","hold returns to rest");
        }
        Invoke("Resume");
        MouseButtonEvent(true);Invoke("StartHold"); Invoke("DragCharacter");
        Check(Motion<string>("PoseKey")==look+"-Idle" && !(bool)Field("_held") && !(bool)Field("_pressed") &&
            Field("_interaction")==null && !delay.IsEnabled,"drag takes over after hold");
        MouseButtonEvent(true);Invoke("Pet_LostCapture",null,null);
        Invoke("StartHold");
        Check(!(bool)Field("_pressed") && !delay.IsEnabled && Field("_interaction")==null,"capture loss cancels pending hold");
        Invoke("LeaveFigure");Invoke("ObservePointer",cheek,now);
        OpenInteractions();
        Check(!delay.IsEnabled,"panel cancels pending cheek");
        for (int i=2;i<=4;i++) ToggleInteraction(i,false);
        Click("Back");
        Invoke("ObservePointer",body,now+TimeSpan.FromSeconds(10));
        Invoke("ObservePointer",cheek,now);
        Check(!delay.IsEnabled,"disabled dwell gestures stay quiet");
        MouseButtonEvent(true);
        Check(!delay.IsEnabled,"disabled hold preserves ordinary press");
        MouseButtonEvent(false);
        Check(PlayingTap(),"disabled hold preserves ordinary click");
        for (int i=1;i<=3;i++)
        {
            OpenInteractions();
            DailyPart<Button>(i+1,"Play","InteractionRows").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Check(Motion<string>("PoseKey")==look+"-"+new[]{"","Cheek","Near","Hold"}[i],
                "preview even while muted "+look+" "+i);
        }
        OpenInteractions();
        for (int i=2;i<=4;i++) ToggleInteraction(i,true);
        Click("Back");
    }

    private static int BondValue(string name)
    {
        var b=Field("_bond");
        return (int)b.GetType().GetProperty(name,Private).GetValue(b,null);
    }

    private static void OpenBook()
    {
        CloseMenu();
        Invoke("Resume");
        Press("BondNotice");Pump(60);
        Check(Part<Grid>("BondPanel").IsVisible && Part<ItemsControl>("BondRows").Items.Count==5,"five bond rows");
    }

    private static void PlayPage(int level)
    {
        DailyPart<Button>(level,"Play","BondRows").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
    }

    // Pin only the passive draws. Never replace the random generator used
    // for the normal click or idle decks, or any salary/reward clocks.
    private sealed class IdleDraw : Random
    {
        internal int Rolls;
        public override int Next(int bound)
        {
            if (bound!=100) return bound-1; // Last ticket is the preferred scene.
            Rolls++;
            return 0;
        }
    }

    private static void CheckIdleBond()
    {
        var day=DateTime.Today;
        File.WriteAllLines("XinTiao.ini",new[]{"outfit=Red","topmost=0","typingCompanion=1"});
        File.WriteAllLines("XinTiao.Salary.ini",new[]{"salary=9000","working=0","today=7","total=15"});
        File.WriteAllLines("XinTiao.Journal.log",new[]{"d0:0@2"});
        File.WriteAllText("XinTiao.Bond.ini","1|"+day.ToString("yyyyMMdd")+"|298|0|0|0|0|4");
        Open();
        ((DispatcherTimer)Field("_clock")).Stop();
        var idle=(DispatcherTimer)Field("_idle");
        var reaction=(DispatcherTimer)Field("_reaction");
        var draw=new IdleDraw();
        typeof(MainWindow).GetField("_bondRandom",Private).SetValue(window,draw);
        var now=TimeSpan.FromDays(500);
        Action<int,int> tick=(minutes,hour)=>{
            now+=TimeSpan.FromMinutes(minutes);
            Invoke("TickBond",day.AddHours(hour),now);
        };
        Action rest=()=>{Invoke("Resume");Pump(410);};
        string pay=Label("Amount"),book=File.ReadAllText("XinTiao.Journal.log"),score=File.ReadAllText("XinTiao.Bond.ini");
        rest();tick(0,15);tick(29,15);
        DrawIdle();
        string original=Motion<string>("PoseKey");
        tick(1,15);
        Check(draw.Rolls==0 && Field("_bondAct")==null && Motion<string>("PoseKey")==original,
            "the 30-minute boundary never replaces an existing idle clip");
        DrawIdle();Pump(410);tick(29,15);
        Check(draw.Rolls==0 && Field("_bondAct")==null,"no late playback of a missed slot");
        tick(1,15);
        Check(draw.Rolls==1 && Motion<string>("PoseKey")=="red-cake" && idle.IsEnabled && !reaction.IsEnabled &&
            (bool)Field("_playingIdle") && Part<StackPanel>("Chat").IsVisible && !Part<Button>("BondReply").IsVisible,
            "afternoon cake at max rank uses only the idle timer, with no reply button");
        Pump(1150);Capture("passive-red");
        Press("BondReply");
        Check(Field("_bondAct")!=null && !reaction.IsEnabled,"passive act rejects manual reply events");
        Pump(4050);
        Check(Motion<string>("PoseKey")=="Red-Idle" && idle.IsEnabled && Field("_bondAct")==null &&
            Label("Words")=="" && !Part<StackPanel>("Chat").IsVisible,"automatic five-second return with clean caption");
        tick(30,17);Pump(300);tick(30,17);
        Check(draw.Rolls==2 && Motion<string>("PoseKey")=="red-music","evening music after a full hour");
        Invoke("TryDaily",day.AddDays(1).AddHours(7),now);
        Check(Field("_daily").ToString()=="Morning" && Field("_bondAct")==null && reaction.IsEnabled,
            "scheduled greeting can immediately preempt a passive scene");
        tick(60,7);
        Check(draw.Rolls==2 && Field("_daily").ToString()=="Morning","pending daily action wins its slot");
        rest();tick(30,16);Tap();
        Check(draw.Rolls==3 && Field("_bondAct")==null && reaction.IsEnabled && !idle.IsEnabled,"tap preempts without a second scene");
        tick(60,16);
        Check(draw.Rolls==3,"active tap cannot be interrupted");
        rest();tick(30,12);Strokes(1000,40,76,117,76);
        Check(draw.Rolls==4 && Motion<string>("PoseKey")=="Red-Pat" && Field("_bondAct")==null,"a real pat has priority");
        rest();tick(60,14);Beats(5000,4);
        Check(draw.Rolls==5 && Motion<string>("PoseKey")=="Red-Typing" && Field("_bondAct")==null,"typing has priority");
        rest();tick(60,21);MouseButtonEvent(true);Invoke("DragCharacter");
        Check(draw.Rolls==6 && Field("_bondAct")==null && Motion<string>("PoseKey")=="Red-Idle","drag takes over");
        OpenBook();PlayPage(0);tick(0,9);tick(60,9);
        Check(draw.Rolls==6 && Part<Button>("BondReply").IsVisible && reaction.IsEnabled,"manual playback keeps its own reply and priority");
        Press("BondReply");
        Check(!Part<Button>("BondReply").IsVisible && reaction.IsEnabled,"manual reply still works");
        Check(pay==Label("Amount") && book==File.ReadAllText("XinTiao.Journal.log") && score==File.ReadAllText("XinTiao.Bond.ini"),
            "passive playback preserves salary, collection and bond points");
        Click("Closet");Press("WhiteDress");Click("Back");Click("Work");rest();
        tick(0,21);tick(25,21);
        Click("Hide");tick(165,21);Invoke("ShowFromTray");Pump(410);tick(0,21);tick(4,21);
        Check(draw.Rolls==6 && Motion<string>("PoseKey")=="White-Work","hidden time pauses the draw even on shift");
        tick(1,21);Pump(1450);Capture("passive-white");
        Check(draw.Rolls==7 && Motion<string>("PoseKey")=="white-moon" && Label("Status")=="上班中",
            "current white outfit selects moon at night while working");
        var salary=Field("_salary");
        salary.GetType().GetMethod("EnqueueDaily",Private).Invoke(salary,new object[]{3});
        Check(Field("_bondAct")==null && CurrentItem()!=null && reaction.IsEnabled,"real reward preempts passive action");
        tick(60,21);
        Check(draw.Rolls==7 && CurrentItem()!=null,"a reward consumes the opportunity without queuing");
        window.Close();
    }

    private static readonly string[] SchoolActs={"Pinwheel","IcePop","Cups","Umbrella","Train"};

    private static void CheckCampusIdleBond()
    {
        DateTime day=DateTime.Today;
        string stamp="1|"+day.ToString("yyyyMMdd")+"|";
        File.WriteAllLines("XinTiao.ini",new[]{"outfit=JK","topmost=0"});
        File.WriteAllLines("XinTiao.Salary.ini",new[]{"salary=9000","working=0","today=7","total=15"});
        File.WriteAllLines("XinTiao.Journal.log",new[]{"d0:0@2"});
        File.WriteAllText("XinTiao.Bond.ini",stamp+"8|0|0|0|0|1");
        Open();
        ((DispatcherTimer)Field("_clock")).Stop();
        OpenBook();
        Capture("campus-heartbook-locked");
        PlayPage(2);
        Check(BondValue("Total")==10 && Field("_bondAct")==null &&
            !DailyPart<Button>(2,"Play","BondRows").IsVisible,"JK paper cups remain locked at ten points");
        PlayPage(1);Pump(260);
        Check(Motion<string>("PoseKey")=="JK-Bond-IcePop","JK ice pop available at exactly ten points");
        window.Close();

        File.WriteAllLines("XinTiao.ini",new[]{"outfit=JK","topmost=0"});
        File.WriteAllText("XinTiao.Bond.ini",stamp+"298|0|0|0|0|4");
        Open();
        ((DispatcherTimer)Field("_clock")).Stop();
        var draw=new IdleDraw();
        typeof(MainWindow).GetField("_bondRandom",Private).SetValue(window,draw);
        var now=TimeSpan.FromDays(500);
        int[] hours={8,15,12,18,22};
        for(int i=0;i<hours.Length;i++)
        {
            Invoke("Resume");Pump(410);
            Invoke("TickBond",day.AddHours(hours[i]),now);
            now+=TimeSpan.FromMinutes(i==0?30:60);
            Invoke("TickBond",day.AddHours(hours[i]),now);
            var act=Field("_bondAct");
            Check(act!=null && Motion<string>("PoseKey")=="JK-Bond-"+SchoolActs[i] &&
                ((DispatcherTimer)Field("_idle")).IsEnabled && !((DispatcherTimer)Field("_reaction")).IsEnabled &&
                (bool)Field("_playingIdle") && !Part<Button>("BondReply").IsVisible,
                "JK passive time slot "+hours[i]+" selects "+SchoolActs[i]);
            if(i==2) Check(Label("Words")=="两短一长，我们的暗号。","passive cups need no answer");
            Press("BondReply");
            Check(Field("_bondAct")==act,"passive "+SchoolActs[i]+" cannot be answered");
            Tap();
            Check(Field("_bondAct")==null,"tap takes priority over "+SchoolActs[i]);
        }
        window.Close();
    }

    private static void CheckBond()
    {
        CheckIdleBond();
        CheckCampusIdleBond();
        File.WriteAllLines("XinTiao.ini",new[]{"outfit=Red","topmost=0"});
        File.WriteAllLines("XinTiao.Salary.ini",new[]{"salary=9000","working=0","today=7","total=15"});
        File.WriteAllLines("XinTiao.Journal.log",new[]{"d0:0@2"});
        string today=DateTime.Now.ToString("yyyyMMdd");
        File.WriteAllText("XinTiao.Bond.ini","1|"+today+"|0|0|0|0|0|0");
        Open();
        ((DispatcherTimer)Field("_clock")).Stop();
        Invoke("Resume");
        string pay=Label("Amount"),journal=File.ReadAllText("XinTiao.Journal.log");
        var now=DateTime.Now;
        var time=TimeSpan.FromHours(1);
        Invoke("TickBond",now,time);
        Invoke("TickBond",now,time.Add(TimeSpan.FromMinutes(19)));
        Check(BondValue("Total")==2 && BondValue("Minutes")==19,"fresh meeting and partial time");
        OpenBook();Capture("bond-entry");
        Invoke("TickBond",now,time.Add(TimeSpan.FromHours(2)));
        Check(BondValue("Minutes")==19,"panel time excluded");
        Check(CanClick("BondDetails"),"heartbook rules reachable");
        Capture("bond-locked");
        PlayPage(4);
        Check(Field("_bondAct")==null && Part<Grid>("BondPanel").IsVisible && !DailyPart<Button>(4,"Play","BondRows").IsVisible,
            "unearned actions stay locked even on a direct click event");
        Press("BondDetails");Pump(65);Capture("bond-rules");
        Press("BondDetails");Click("Back");OpenInteractions();
        DailyPart<Button>(0,"Play","InteractionRows").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        CloseMenu();Invoke("FinishReaction");
        Check(BondValue("Total")==2,"settings previews earn nothing");
        Strokes(1000,40,76,117,76);
        Strokes(1500,40,115);
        Check(BondValue("Total")==2,"partial charge is not double counted");
        Strokes(1860,40,76);
        Check(BondValue("Total")==2 && BondValue("Gestures")==0,"three strokes no longer complete a game");
        FillCharge("Red");
        Check(BondValue("Total")==4 && BondValue("Gestures")==0,"full arc counts as one special");
        Invoke("Resume");
        Strokes(3000,40,76,117,76);
        Invoke("FinishReaction");Tap();
        Check(BondValue("Gestures")==1 && BondValue("Total")==5,"ordinary pat and tap share cooldown");
        Invoke("Resume");TapUntil("Bloom");
        Invoke("FollowGarden",new Point(120,143),Motion<double>("PoseAge"));
        Invoke("FinishReaction");
        Check(BondValue("Games")==2 && BondValue("Total")==7,"finished petal trail adds two");
        Invoke("TickBond",now,time);Invoke("TickBond",now,time.Add(TimeSpan.FromMinutes(21)));
        Check(BondValue("Total")==11 && CanClick("BondNotice"),"level up presents nonblocking heart");
        Capture("bond-notice");Press("BondNotice");Pump(50);
        Check(DailyPart<Button>(1,"Play","BondRows").IsVisible && !DailyPart<Button>(2,"Play","BondRows").IsVisible,"threshold unlocks exactly one pair");
        PlayPage(1);Pump(180);
        Check(Motion<string>("PoseKey")=="red-cake","red outfit unlock");
        Click("Closet");Press("WhiteDress");Click("Back");OpenBook();
        PlayPage(1);Pump(180);
        Check(Motion<string>("PoseKey")=="white-cookie" && BondValue("Total")==11,"clothes share unlocks and scores");
        Click("Hide");Invoke("TickBond",now,time.Add(TimeSpan.FromHours(5)));
        Check(BondValue("Total")==11 && Field("_bondAct")==null,"tray hide stops action and time");
        Invoke("ShowFromTray");window.Close();
        Open();((DispatcherTimer)Field("_clock")).Stop();
        Check(BondValue("Total")==11 && BondValue("Games")==2 && BondValue("Minutes")==40,"restart preserves progress and daily counts");
        Invoke("Resume");
        Invoke("ObserveActivity",now,time,(uint)1);
        Invoke("ObserveActivity",now.AddMinutes(5),time.Add(TimeSpan.FromMinutes(5)),(uint)1);
        Invoke("TickBond",now.AddMinutes(50),time.Add(TimeSpan.FromMinutes(50)));
        Check((bool)Field("_away") && BondValue("Minutes")==40,"absence pauses the bond clock");
        Invoke("ReturnFromAbsence",now,time,true);
        window.Close();
        File.WriteAllText("XinTiao.Bond.ini","1|"+today+"|18|0|0|0|0|1");
        Open();((DispatcherTimer)Field("_clock")).Stop();
        Invoke("Resume");
        MouseButtonEvent(true);Invoke("StartHold");Invoke("DragCharacter");
        Check(BondValue("Total")==20,"dragging after a hold gives no points");
        MouseButtonEvent(true);Invoke("StartHold");MouseButtonEvent(false);
        Check(BondValue("Gestures")==1,"completed long press counts once");
        Invoke("Resume");TapUntil("Chase");
        Invoke("FollowGarden",new Point(87,156),Motion<double>("PoseAge"));Pump(1800);
        Check(BondValue("Games")==1 && BondValue("Total")==23,"butterfly landing earns once");
        Invoke("FinishReaction");
        Check(BondValue("Total")==23,"landing and end of animation do not stack");
        window.Close();
        File.WriteAllText("XinTiao.Bond.ini","1|"+today+"|298|0|0|0|0|3");
        Open();((DispatcherTimer)Field("_clock")).Stop();
        string[] ids={"red-bell","white-mail","red-cake","white-cookie","red-camera","white-paint","red-music","white-box","red-spark","white-moon"};
        for (int d=0;d<2;d++)
        {
            Click("Closet");Press(d==0?"RedDress":"WhiteDress");Click("Back");
            for (int i=0;i<5;i++)
            {
                OpenBook();
                if(i==0) Capture("bond-full-"+d);
                PlayPage(i);
                string id=ids[i*2+d];
                Pump(280);
                Check(Motion<string>("PoseKey")==id && CanClick("BondReply") && !Part<Viewbox>("BlinkOverlay").IsVisible &&
                    !((DispatcherTimer)Field("_idle")).IsEnabled,"play "+id);
                var act=Field("_bondAct");
                var before=TapFrame();
                string initial=Label("Words");
                Invoke("ObservePointer",new Point(94,158),time);
                Invoke("Idle_Tick",null,EventArgs.Empty);
                Strokes(3000,40,76,117,76);
                Beats(2000,10);
                Pump(i==2?1950:1120);
                Capture("bond-"+id);
                Check(act==Field("_bondAct") && Field("_interaction")==null && !before.SequenceEqual(TapFrame()),"live effects protected from idle, typing and incidental hover "+id);
                Press("BondReply");Pump(300);
                Check(Label("Words")!=initial && !Part<Button>("BondReply").IsVisible && Motion<string>("PoseKey")==id,"second reply "+id);
                if (i==0) { Tap();Check(Field("_bondAct")==null,"normal tap interrupts"); }
                if (i==1) { MouseButtonEvent(true);Invoke("StartHold");Check(Motion<string>("PoseKey").EndsWith("-Hold"),"hold interrupts");Invoke("DragCharacter"); }
                if (i==2) { MouseButtonEvent(true);Invoke("DragCharacter");Check(Field("_bondAct")==null && Motion<string>("PoseKey").EndsWith("-Idle"),"drag interrupts"); }
                if (i==3)
                {
                    if(d==0) Pump(4960); else Invoke("FinishReaction");
                    Check(Field("_bondAct")==null && ((DispatcherTimer)Field("_idle")).IsEnabled,"idle resumed");
                }
            }
        }
        Check(Label("Amount")==pay && journal==File.ReadAllText("XinTiao.Journal.log"),"playback preserves salary and collection");
        var salary=Field("_salary");
        salary.GetType().GetMethod("EnqueueDaily",Private).Invoke(salary,new object[]{3});
        Check(CurrentItem()!=null && Field("_bondAct")==null && !Part<Button>("BondReply").IsVisible,"earned reward preempts bond action");
        Invoke("ApplyReset",true);
        Check(BondValue("Total")==300,"income reset leaves bond untouched");
        window.Close();
    }

    // Draw the last two cards first so both games run before the first
    // ordinary tap. Its cooldown must not mask an extra gesture credit.
    private sealed class TailDraw : Random
    {
        public override int Next(int minValue,int maxValue) { return maxValue-1; }
    }

    private static void CheckGarden()
    {
        File.WriteAllLines("XinTiao.ini",new[]{"outfit=Red","topmost=0","butterflyChase=0","mouseBloom=0"});
        File.WriteAllText("XinTiao.Bond.ini","1|"+DateTime.Today.ToString("yyyyMMdd")+"|0|0|0|0|0|0");
        File.WriteAllLines("XinTiao.Salary.ini",new[]{"salary=9000","working=0","today=7","total=15"});
        File.WriteAllLines("XinTiao.Journal.log",new[]{"d0:0@2"});
        Open();
        ((DispatcherTimer)Field("_clock")).Stop();
        var timer=(DispatcherTimer)Field("_gardenClock");
        var reaction=(DispatcherTimer)Field("_reaction");
        var dwell=(DispatcherTimer)Field("_gesture");
        var idle=(DispatcherTimer)Field("_idle");
        string pay=Label("Amount"),book=File.ReadAllText("XinTiao.Journal.log");
        Check((bool)Field("_chargeEnabled") && (bool)Field("_patEnabled") && (bool)Field("_typingEnabled"),
            "charge and typing default on with no saved setting");
        Check(window.FindName("ChaseButton")==null && window.FindName("BloomButton")==null &&
            window.FindName("GardenLink")==null && window.FindName("GardenSettings")==null,"no side buttons or separate garden page");
        Invoke("Resume");
        var random=typeof(MainWindow).GetField("_random",Private);
        var original=random.GetValue(window);
        random.SetValue(window,new TailDraw());
        foreach (string name in new[]{"Bloom","Chase"})
        {
            int games=BondValue("Games");
            Tap();
            Check(Motion<string>("PoseKey")=="Red-"+name && BondValue("Gestures")==0 && BondValue("Games")==games,
                name+" starts on a tap with no extra gesture credit even with legacy switches off");
            WaitForTapEnd();
            Check(!timer.IsEnabled && Motion<string>("PoseKey")=="Red-Idle" &&
                BondValue("Gestures")==0 && BondValue("Games")==games+1,
                name+" finishes once without mouse movement and returns to idle");
        }
        random.SetValue(window,original);
        Tap();
        Check(BondValue("Gestures")==1 && BondValue("Total")==7,"ordinary tap still earns its own point after both games");
        Invoke("Resume");
        foreach (string look in new[]{"Red","White"})
        {
            Click("Closet");Press(look+"Dress");Click("Back");Pump(300);
            var now=TimeSpan.FromHours(look=="Red"?5:6);
            var body=new Point(94,158);
            Invoke("Pet_Enter",null,null);
            Check(CanClick("WorkButton") && CanClick("Character"),"existing character and work controls stay reachable "+look);
            Capture("entry-"+look);
            Invoke("ObservePointer",body,now);
            Check(dwell.IsEnabled,"moving onto the body still arms the greeting");
            Invoke("CompleteDwell",body,now);
            Check(Motion<string>("PoseKey")==look+"-Near","ordinary approach keeps the old pose");
            TapUntil("Chase");Pump(290);
            Check(Motion<string>("PoseKey")==look+"-Chase" && !dwell.IsEnabled && timer.IsEnabled && !idle.IsEnabled &&
                !Part<Viewbox>("BlinkOverlay").IsVisible,"tap deck starts butterfly follow "+look);
            Invoke("FollowGarden",new Point(22,-9),.3);
            Check(reaction.Interval.TotalMilliseconds==5000,"off-stage movements cannot extend the preview path");
            Invoke("FollowGarden",new Point(78,132),Motion<double>("PoseAge"));
            Pump(120);
            Invoke("FollowGarden",new Point(248,112),Motion<double>("PoseAge"));
            Pump(230);Capture("chase-"+look);
            var chase=Field("_interaction");
            Invoke("ObservePointer",new Point(74,98),now);
            Strokes(120,40,73,109,76);
            Check(chase==Field("_interaction") && !dwell.IsEnabled && reaction.Interval.TotalMilliseconds==2850,
                "motion across cheeks and crown follows the butterfly without extra gestures");
            Pump(1450);
            Check(Label("Words").Contains(look=="White"?"花上":"停好"),"butterfly lands when input pauses "+look);
            var landing=(Point)chase.GetType().GetMethod("ButterflyAt",Private).Invoke(chase,new object[]{Motion<double>("PoseAge")});
            Check((landing-(look=="White"?new Point(295,163):new Point(130,134))).Length<.1,
                "face avoidance releases the exact net or daisy anchor "+look);
            Capture("land-"+look);
            var before=TapFrame();Pump(170);
            Check(!before.SequenceEqual(TapFrame()),"landed wings continue fluttering");
            Tap();
            Check(PlayingTap() && Field("_interaction")!=chase && Motion<string>("PoseKey")!=look+"-Chase",
                "another tap immediately replaces the butterfly");
            Invoke("Resume");TapUntil("Bloom");Pump(180);
            for(int i=0;i<9;i++){
                Invoke("FollowGarden",new Point(60+i*27,175-82*Math.Sin(i*Math.PI/8)),Motion<double>("PoseAge"));
                Pump(55);
            }
            Capture("bloom-"+look);
            Check(Motion<string>("PoseKey")==look+"-Bloom" && timer.IsEnabled && !idle.IsEnabled &&
                reaction.Interval.TotalMilliseconds==2050,"petals follow local movement "+look);
            MouseButtonEvent(true);Invoke("StartHold");
            Check(Motion<string>("PoseKey")==look+"-Hold" && !timer.IsEnabled,"hold interrupts scattering");
            Invoke("DragCharacter");
            Check(Motion<string>("PoseKey")==look+"-Idle" && idle.IsEnabled && Field("_interaction")==null,"drag after hold clears the garden");
            TapUntil("Chase");MouseButtonEvent(true);Invoke("DragCharacter");
            Check(!timer.IsEnabled && idle.IsEnabled && !(bool)Field("_pressed"),"direct drag releases pursuit");
            Strokes(1000,40,76,117,76);
            var pat=Field("_interaction");
            Check(Motion<string>("PoseKey")==look+"-Pat" && ChargeAt(0)==10,"first accepted pat fills 10% "+look);
            Pump(400);Strokes(1500,40,115);
            Check(pat==Field("_interaction") && ChargeAt(0)==20,"second stroke extends the same drawing");
            Pump(335);Capture("two-"+look);
            Strokes(1860,40,76);
            FillCharge(look);
            Check(Label("Words").Contains(look=="Red"?"喜欢":"点亮"),"original celebration line "+look);
            var full=Field("_interaction");
            Strokes(2420,40,70,117,74);
            Pump(look=="Red"?990:1590);Capture("charge-"+look);
            Check(full==Field("_interaction") && !dwell.IsEnabled && !Part<Viewbox>("BlinkOverlay").IsVisible,
                "continued motion cannot replay the full charge");
            if(look=="White") {Pump(1720);Check(idle.IsEnabled && Field("_interaction")==null,"full charge returns to idle");}
            Invoke("Resume");Strokes(3100,40,74,111,78);Tap();Invoke("Resume");
            Strokes(4100,40,74,111,78);Strokes(4610,40,114);
            Check(Motion<string>("PoseKey")==look+"-Pat" && ChargeAt(0)==20,"an intervening ordinary click clears partial charge");
            OpenInteractions();Capture("options-"+look);
            Check(Part<ItemsControl>("InteractionRows").Items.Count==8 && window.FindName("AbsenceLink")==null && window.FindName("BondLink")==null &&
                DailyPart<ToggleButton>(1,"Switch","InteractionRows").IsChecked==true,
                "charge is directly accessible below head pats "+look);
            ToggleInteraction(1,false);
            Check((bool)Field("_patEnabled") && !(bool)Field("_chargeEnabled"),"turning off charge keeps pats enabled");
            Click("Back");
            Strokes(6000,40,74,111,78);Strokes(6510,40,114);Strokes(6960,40,78);
            Check(Motion<string>("PoseKey")==look+"-Pat" && !Part<FrameworkElement>("ChargeArc").IsVisible &&
                ChargeAt(0)==0,"muting charge retains original pat behavior");
            int beforePreview=BondValue("Total");
            OpenInteractions();
            DailyPart<Button>(1,"Play","InteractionRows").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Check(Motion<string>("PoseKey")==look+"-Pat" && reaction.Interval.TotalMilliseconds==560 &&
                Part<FrameworkElement>("ChargeArc").IsVisible,"charge can be previewed while muted");
            Pump(1340);Check(ChargeAt(0)==30,"preview uses the same 10% increments");
            Pump(4770);Check(Motion<string>("PoseKey")==look+"-Charge" && BondValue("Total")==beforePreview &&
                !Part<FrameworkElement>("ChargeArc").IsVisible,"preview reaches the final drawing without credit");
            OpenInteractions();ToggleInteraction(1,true);
            Click("Back");TapUntil("Bloom");Click("Hide");
            Check(!timer.IsEnabled && Field("_interaction")==null,"hide cancels active petals");
            Invoke("ShowFromTray");
        }
        Check(pay==Label("Amount") && book==File.ReadAllText("XinTiao.Journal.log"),"all six drawings preserve the ledger");
        OpenInteractions();ToggleInteraction(1,false);window.Close();
        Open();((DispatcherTimer)Field("_clock")).Stop();
        Check(!(bool)Field("_chargeEnabled") && (bool)Field("_patEnabled") &&
            !File.ReadAllLines("XinTiao.ini").Any(s=>s.StartsWith("mouseBloom=") || s.StartsWith("butterflyChase=")),
            "independent charge switch persists and obsolete switches are gone");
        Click("Work");Invoke("Resume");TapUntil("Bloom");
        Pump(115);Invoke("FollowGarden",new Point(100,159),Motion<double>("PoseAge"));Pump(2200);
        Check(Motion<string>("PoseKey")=="White-Work" && Label("Status")=="上班中","petals finish in the reading pose on shift");
        TapUntil("Bloom");
        var salary=Field("_salary");
        salary.GetType().GetMethod("EnqueueDaily",Private).Invoke(salary,new object[]{3});
        Check(CurrentItem()!=null && !((DispatcherTimer)Field("_gardenClock")).IsEnabled &&
            Field("_interaction")==null,"a reward interrupts the garden without leaving the pointer timer running");
        window.Close();
    }

    private static void CheckAbsence()
    {
        File.WriteAllLines("XinTiao.ini",new[]{"outfit=Red","topmost=0"});
        File.WriteAllLines("XinTiao.Salary.ini",new[]{"salary=9000","working=0","today=7","total=15"});
        File.WriteAllLines("XinTiao.Journal.log",new[]{"d0:0@2"});
        Open();
        ((DispatcherTimer)Field("_clock")).Stop();
        var idle=(DispatcherTimer)Field("_idle");
        var reaction=(DispatcherTimer)Field("_reaction");
        var log=File.ReadAllText("XinTiao.Journal.log");
        var pay=Label("Amount");
        Check(Field("_readInput")==null && (bool)Field("_awayEnabled") && (bool)Field("_backEnabled") &&
            (int)Field("_awayMinutes")==5 && (bool)Field("_typingEnabled"),"default five minute absence independent of typing");
        var local=DateTime.Today.AddDays(2).AddHours(8);
        var now=TimeSpan.FromDays(500);
        Action<int,uint> sample=(s,stamp)=>Invoke("ObserveActivity",local.AddSeconds(s),now+TimeSpan.FromSeconds(s),stamp);
        foreach (var look in new[]{"Red","White"})
        {
            Click("Closet");Press(look+"Dress");Click("Back");
            OpenInteractions();
            Check(Part<ItemsControl>("InteractionRows").Items.Count==8 && DailyPart<Button>(6,"Interval","InteractionRows").IsVisible &&
                DailyPart<Button>(7,"Play","InteractionRows").IsVisible,"both absence controls visible "+look);
            Capture("absence-"+look);
            sample(0,1);sample(600,1);
            Check(!(bool)Field("_away"),"panels suspend absence detection");
            Click("Back");
            typeof(MainWindow).GetField("_hover",Private).SetValue(window,false);
            sample(0,1);sample(250,uint.MaxValue);sample(549,uint.MaxValue);
            Invoke("Idle_Tick",null,EventArgs.Empty);
            Check((bool)Field("_playingIdle") && !(bool)Field("_away"),"a fresh input resets the full quiet interval");
            sample(550,uint.MaxValue);
            Check(Motion<string>("PoseKey")==look+"-Away" && !idle.IsEnabled && !(bool)Field("_playingIdle") &&
                !Part<Viewbox>("BlinkOverlay").IsVisible && reaction.Interval.TotalMilliseconds==4800,
                "rest displaces random idle without a second face "+look);
            var rest=Field("_interaction");
            Pump(480); Capture("away-"+look);var frame=TapFrame();Pump(310);
            Check(!frame.SequenceEqual(TapFrame()),"resting props move "+look);
            if (look=="Red") Pump(4200);
            sample(2000,uint.MaxValue);
            Invoke("Idle_Tick",null,EventArgs.Empty);
            Invoke("TryDaily",local,now+TimeSpan.FromSeconds(2000));
            Invoke("ObservePointer",new Point(94,158),now);
            Check(rest==Field("_interaction") && !idle.IsEnabled && !((DispatcherTimer)Field("_gesture")).IsEnabled &&
                (look!="Red" || !reaction.IsEnabled),"rest loops without restarting, a stale idle tick, hover or greeting");
            sample(2001,0);
            var back=Field("_interaction");
            sample(2002,2);sample(2003,3);
            Check(!(bool)Field("_away") && back==Field("_interaction") && Motion<string>("PoseKey")==look+"-Back" &&
                reaction.Interval.TotalMilliseconds==3750,"first new input across tick wrap welcomes once "+look);
            Pump(look=="Red"?510:1560);Capture("back-"+look);
            if (look=="White") Pump(2320); else Invoke("Resume");
            Invoke("TryDaily",local,now+TimeSpan.FromSeconds(2600));
            Check(Motion<string>("PoseKey")==look+"-Idle" && idle.IsEnabled && idle.Interval.TotalSeconds>=15 &&
                idle.Interval.TotalSeconds<=28,"no second greeting and a fresh idle interval "+look);
            sample(2400,3);Tap();
            Check(!(bool)Field("_away") && PlayingTap(),
                "a direct tap takes priority over the welcome");
            Invoke("Resume");
            sample(2500,4);sample(2800,4);MouseButtonEvent(true);Invoke("DragCharacter");
            Check(!(bool)Field("_away") && idle.IsEnabled && Motion<string>("PoseKey")==look+"-Idle",
                "dragging wakes without replaying a pending welcome");
            sample(2900,5);sample(3200,5);Click("Hide");sample(3201,6);Invoke("ShowFromTray");
            Check(Field("_interaction")==null && !(bool)Field("_away"),"hide and reveal discard the old absence");
            local=local.AddHours(11);
            now+=TimeSpan.FromHours(11);
        }
        Check(pay==Label("Amount") && log==File.ReadAllText("XinTiao.Journal.log"),"absence leaves pay and collection unchanged");
        OpenInteractions();
        DailyPart<Button>(6,"Interval","InteractionRows").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        ToggleInteraction(7,false);
        DailyPart<Button>(7,"Play","InteractionRows").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Check(Motion<string>("PoseKey")=="White-Back" && !(bool)Field("_away"),"welcome can be previewed while muted");
        window.Close();
        Open();((DispatcherTimer)Field("_clock")).Stop();
        Check(!(bool)Field("_backEnabled") && (bool)Field("_awayEnabled") && (int)Field("_awayMinutes")==10,
            "independent rest and welcome preferences and delay restored");
        Click("Work");Invoke("Resume");
        sample(0,5);sample(599,5);
        Check(Motion<string>("PoseKey")=="White-Work","custom absence delay respected");
        sample(600,5);
        Check(Motion<string>("PoseKey")=="White-Away" && Label("Status")=="上班中","rest preserves work status");
        sample(601,6);
        Check(Motion<string>("PoseKey")=="White-Work","muted welcome resumes work directly");
        OpenInteractions();
        ToggleInteraction(6,false);ToggleInteraction(7,true);Click("Back");
        sample(700,7);sample(1300,7);
        Check((bool)Field("_away") && Motion<string>("PoseKey")=="White-Work","welcome-only keeps the normal pose");
        sample(1301,8);
        Check(Motion<string>("PoseKey")=="White-Back","welcome can operate independently");
        window.Close();
    }

    private static Cursor FigureCursor(double y)
    {
        return (Cursor)typeof(MainWindow).GetMethod("FigureCursor",Private).Invoke(window,new object[]{new Point(96,y)});
    }

    private static Cursor QueryCursorOn(string name)
    {
        var query=new QueryCursorEventArgs(Mouse.PrimaryDevice,Environment.TickCount) { RoutedEvent=Mouse.QueryCursorEvent };
        Part<UIElement>(name).RaiseEvent(query);
        return query.Handled ? query.Cursor : null;
    }

    private static void CheckPageHands(params string[] names)
    {
        var hand=FigureCursor(145);
        foreach (string name in names)
            Check(Part<UIElement>(name).IsVisible && hand!=Cursors.Hand && QueryCursorOn(name)==hand &&
                  Mouse.OverrideCursor==null,name+" uses the figure's pointing hand");
    }

    private static void CheckHoverCursors(string look)
    {
        Cursor hand=FigureCursor(145), palm=FigureCursor(40);
        Check(hand!=Cursors.Hand && palm!=Cursors.Hand && hand!=palm,look+" body and crown have distinct custom cursors");
        Check(hand==FigureCursor(145) && palm==FigureCursor(40),look+" cursor handles are reused");
        var cursor=QueryCursorOn("Sprite");
        Check(cursor==hand || cursor==palm,look+" figure responds to cursor queries");
        Check(!((DispatcherTimer)Field("_patCursorTimer")).IsEnabled && Mouse.OverrideCursor==null,
            look+" hovering leaves both animation and desktop cursor alone");
    }

    private static void CheckPatCursors(string look)
    {
        var timer=(DispatcherTimer)Field("_patCursorTimer");
        Cursor start=FigureCursor(40);
        Check(timer.IsEnabled && start!=Cursors.Hand && start!=FigureCursor(145),look+" accepted stroke animates the palm");
        Invoke("PatCursor_Tick",null,EventArgs.Empty);
        Check(start!=FigureCursor(40),look+" wrist advances a frame");
        for (int i=0; i<20 && timer.IsEnabled; i++) Invoke("PatCursor_Tick",null,EventArgs.Empty);
        Check(!timer.IsEnabled && start!=FigureCursor(40) && FigureCursor(40)!=FigureCursor(145),
            look+" pat finishes on a resting palm");
    }

    private static void CheckInteractions()
    {
        CheckGarden();
        CheckAbsence();
        // This constructor has no system keyboard registration. Drive only the
        // timing callback with synthetic timestamps in an isolated directory.
        File.WriteAllLines("XinTiao.ini",new[]{"outfit=Red","topmost=0","typingCompanion=0"});
        File.WriteAllLines("XinTiao.Salary.ini",new[]{"salary=9000","working=0","today=7","total=15"});
        File.WriteAllLines("XinTiao.Journal.log",new[]{"d0:0@2"});
        Open();
        ((DispatcherTimer)Field("_clock")).Stop();
        Invoke("Resume");
        var log=File.ReadAllText("XinTiao.Journal.log");
        var pay=Label("Amount");
        Check(Field("_keyboard")==null && (bool)Field("_patEnabled") && !(bool)Field("_typingEnabled"),
            "existing explicit opt-out survives the new default");
        Beats(0,10);
        Check(Field("_interaction")==null,"disabled typing ignores pulses");
        foreach (var look in new[]{"Red","White"})
        {
            Click("Closet");Press(look+"Dress");Click("Back");
            OpenInteractions();
            Check(Menu.IsOpen && Part<ItemsControl>("InteractionRows").Items.Count==8 &&
                DailyPart<Button>(5,"Play","InteractionRows").IsVisible,"eight choices available in "+look);
            Capture("interactions-"+look);
            ToggleInteraction(0,false);ToggleInteraction(5,false);
            DailyPart<Button>(5,"Play","InteractionRows").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Pump(1950);
            Check(Motion<string>("PoseKey")==look+"-Typing" && !(bool)Field("_typingEnabled"),
                "typing demo plays while disabled and does not change preferences");
            Capture("typing-"+look);
            var first=TapFrame();
            Pump(860);
            Check(!first.SequenceEqual(TapFrame()),look+" typing accents move");
            if (look=="White")
            {
                Capture("airplane");
                Check(Label("Words").Contains("写好"),"white preview dispatches the letter");
            }
            Invoke("Resume");
            Strokes(100,40,72,108,77);
            Check(Field("_interaction")==null,"muted pats stay off");
            Check(FigureCursor(40)==FigureCursor(145),"muting pats also disables the palm");
            OpenInteractions();
            ToggleInteraction(0,true);ToggleInteraction(5,true);
            DailyPart<Button>(0,"Play","InteractionRows").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            CloseMenu();Pump(305);Capture("pat-"+look);
            Check(Motion<string>("PoseKey")==look+"-Pat" && !((DispatcherTimer)Field("_idle")).IsEnabled &&
                !Part<Viewbox>("BlinkOverlay").IsVisible,"intact head-pat drawing "+look);
            Tap();
            var tapKey=Motion<string>("PoseKey");
            Beats(360,6);
            Strokes(50,40,71,104,74);
            Check(PlayingTap() && tapKey==Motion<string>("PoseKey"),
                "tap wins over preview, subsequent pats and typing");
            Invoke("Resume");
            Pump(330);
            var sprite=Part<FrameworkElement>("Sprite");
            var hit=window.InputHitTest(sprite.TranslatePoint(new Point(95,40),window)) as DependencyObject;
            Check(hit==sprite || sprite.IsAncestorOf(hit),"mouse can hit the crown "+look);
            CheckHoverCursors(look);
            Strokes(1000,145,75,100,72);
            Strokes(1400,40,74,77,75,80,102,126);
            Check(Field("_interaction")==null,"body, jitter and a single sweep do not start a pat");
            Check(!((DispatcherTimer)Field("_patCursorTimer")).IsEnabled,"a single sweep cannot animate the palm");
            Strokes(1820,40,93);
            Check(Motion<string>("PoseKey")==look+"-Pat","a return stroke triggers the matching pat");
            CheckPatCursors(look);
            object pat=Field("_interaction");
            Pump(465);
            Strokes(2150,38,72,115);
            Check(pat==Field("_interaction") && Motion<double>("PoseAge")>.4,"repeat stroke extends without restarting");
            Invoke("LeaveFigure");
            Check(!((DispatcherTimer)Field("_patCursorTimer")).IsEnabled,"leaving cancels the cursor animation");
            Beats(2000,8);
            Check(pat==Field("_interaction"),"keyboard cannot interrupt a pat");
            Pump(2150);
            Check(Motion<string>("PoseKey")==look+"-Idle" && Label("Words")=="" &&
                ((DispatcherTimer)Field("_idle")).IsEnabled,"pat releases speech and restarts idle");
            Check(Part<FrameworkElement>("ChargeArc").IsVisible,"partial arc survives the return to idle");
            Beats(3600,2);
            Check(Field("_interaction")==null,"one key press and release ignored");
            Beats(3900,1);
            Check(Motion<string>("PoseKey")==look+"-Typing","short burst starts "+look+" typing");
            Check(!Part<FrameworkElement>("ChargeArc").IsVisible,"typing replaces a decaying arc");
            object typing=Field("_interaction");
            for(int i=0;i<11;i++){ Pump(118); Beats(4050+132*i,1); }
            Pump(140);
            Check(typing==Field("_interaction") && Motion<double>("PoseAge")>1 &&
                (look=="White")==Label("Words").Contains("写好"),"continuous typing preserves timing and costume-specific effects");
            if (look=="White") Capture("live-letter");
            Pump(1580);
            Check(Motion<string>("PoseKey")==look+"-Idle" && Field("_interaction")==null,"typing stops when activity ends");
            Beats(6300,3);
            var down=new MouseButtonEventArgs(Mouse.PrimaryDevice,Environment.TickCount,MouseButton.Left)
                { RoutedEvent=UIElement.MouseLeftButtonDownEvent };
            Invoke("Pet_Down",null,down);
            Strokes(6600,40,77,108,79);
            Beats(6900,5);
            Check((bool)Field("_pressed") && Motion<string>("PoseKey")==look+"-Typing","press reserves the drag path");
            Invoke("DragCharacter");
            Check(Field("_interaction")==null && !(bool)Field("_pressed") && !(bool)Field("_dragging") &&
                Motion<string>("PoseKey")==look+"-Idle","drag cancels props and lands in the original pose");
            Beats(8000,3);Tap();
            Check(PlayingTap(),"tap replaces typing immediately");
            Invoke("Resume");Beats(9200,3);
            Click("Journal");Beats(9800,6);Strokes(10100,40,75,105,75);
            Check(Field("_interaction")==null && !Motion<bool>("Running"),"journal suppresses gestures and typing");
            Click("Back");Beats(11000,3);Click("Hide");Beats(11600,5);
            Check(Field("_interaction")==null && !Motion<bool>("Running"),"hidden pet stays quiet");
            Invoke("ShowFromTray");
            CheckPointer(look);
        }
        Check(Label("Amount")==pay && File.ReadAllText("XinTiao.Journal.log")==log && Label("Status")=="休息中",
            "ten actions and repeats preserve money and journal");
        OpenInteractions();ToggleInteraction(2,false);ToggleInteraction(4,false);
        window.Close();
        Open();
        ((DispatcherTimer)Field("_clock")).Stop();
        Check((bool)Field("_typingEnabled") && (bool)Field("_patEnabled") && !window.Topmost,"interaction and pin preferences restored");
        Check(!(bool)Field("_cheekEnabled") && (bool)Field("_nearEnabled") && !(bool)Field("_holdEnabled"),
            "pointer preferences restored independently");
        Click("Work");Invoke("Resume");
        OpenInteractions();ToggleInteraction(2,true);ToggleInteraction(4,true);Click("Back");
        var readingCheek=new Point(118,106);
        Invoke("ObservePointer",readingCheek,TimeSpan.FromHours(4));
        Invoke("CompleteDwell",readingCheek,TimeSpan.FromHours(4.001));
        Check(Motion<string>("PoseKey")=="White-Cheek","reading pose accepts the projected cheek");
        Invoke("Resume");
        MouseButtonEvent(true); Invoke("StartHold"); Invoke("DragCharacter");
        Check(Motion<string>("PoseKey")=="White-Work" && Label("Status")=="上班中","drag after hold returns to book");
        Beats(20000,4);
        Check(Motion<string>("PoseKey")=="White-Typing","typing available on shift");
        typeof(MainWindow).GetField("_hover",Private).SetValue(window,false);
        Invoke("TryDaily",DateTime.Today.AddDays(1).AddHours(8),TimeSpan.FromDays(500));
        Beats(21200,6);
        Check(Motion<string>("PoseKey")=="White-Daily-Morning","typing yields to scheduled reminders");
        Invoke("Resume");
        Strokes(24000,56,71,116,82);
        Check(Motion<string>("PoseKey")=="White-Pat","working pose also accepts pats");
        Pump(2210);
        Check(Motion<string>("PoseKey")=="White-Work" && Label("Status")=="上班中","reading and work resume after pat");
        Check(Part<FrameworkElement>("ChargeArc").IsVisible,"work pose lets the arc decay independently");
        Pump(2050);
        Check(!Part<FrameworkElement>("ChargeArc").IsVisible && !((DispatcherTimer)Field("_chargeClock")).IsEnabled,
            "one pat drains after the grace period, hides and releases its clock");
        window.Close();

        File.WriteAllLines("XinTiao.Salary.ini",new[]{"salary=626400","workdays=21.75","hours=8","working=0",
            "today=0","total=0","surprise_target=100"});
        Open();
        Click("Work"); Invoke("Resume");
        var before=File.ReadAllText("XinTiao.Journal.log");
        ReachFirstGift();
        for(int i=0;i<20 && CurrentItem()==null;i++){Beats(30000+i*132,1);Pump(130);}
        var gift=CurrentItem();
        Beats(34000,6);Strokes(34000,45,70,120,79);
        Invoke("ObservePointer",new Point(118,100),TimeSpan.FromHours(6));
        MouseButtonEvent(true); Invoke("StartHold"); MouseButtonEvent(false);
        Check(gift!=null && CurrentItem()==gift && Field("_interaction")==null &&
            File.ReadAllText("XinTiao.Journal.log")!=before,"a real milestone interrupts typing and protects the earned gift");
        ((DispatcherTimer)Field("_clock")).Stop();
        var active=TimeSpan.FromHours(8);
        Invoke("ObserveActivity",DateTime.Now,active,1u);
        Invoke("ObserveActivity",DateTime.Now,active+TimeSpan.FromMinutes(5),1u);
        Invoke("ObserveActivity",DateTime.Now,active+TimeSpan.FromMinutes(6),2u);
        Check(CurrentItem()==gift && (bool)Field("_welcomePending"),"a returning user waits for the current reward");
        Check(((System.Collections.ICollection)Field("_pending")).Count==0, "a timed gift does not queue a second award");
        Invoke("Resume");
        Check(Motion<string>("PoseKey")=="White-Back" && !(bool)Field("_welcomePending"),"play queued welcome exactly once after the gift");
        Invoke("Resume");
        Invoke("ObserveActivity",DateTime.Now,active+TimeSpan.FromMinutes(7),3u);
        Invoke("ObserveActivity",DateTime.Now,active+TimeSpan.FromMinutes(12),3u);
        var salary=Field("_salary");
        salary.GetType().GetMethod("EnqueueDaily",Private).Invoke(salary,new object[]{2});
        Check(CurrentItem()!=null && (bool)Field("_away"),"a new gift preempts rest");
        Invoke("Resume");
        Check(Motion<string>("PoseKey")=="White-Away" && !((DispatcherTimer)Field("_reaction")).IsEnabled,
            "still absent after a gift resumes rest without repeating the caption");
        Beats(50000,1);
        Check(Motion<string>("PoseKey")=="White-Back","a typing pulse on return welcomes before following the rhythm");
        window.Close();
    }

    private static void Preview(int row)
    {
        DailyPart<Button>(row,"Play").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
    }

    private static void CheckCompanion()
    {
        Open();
        var timer=(DispatcherTimer)Field("_clock");
        timer.Stop();
        Invoke("Resume");
        Click("Companion");
        Capture("daily");
        Check(Part<ItemsControl>("DailyRows").Items.Count==6 && !Motion<bool>("Running"), "six daily actions and paused sprite");
        var eye=DailyPart<ToggleButton>(5,"Switch");
        Check(eye.IsVisible && eye.IsChecked==true && DailyPart<Button>(5,"Change").IsVisible, "eye rest row and interval");
        DailyPart<Button>(5,"Change").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        eye=DailyPart<ToggleButton>(5,"Switch");
        eye.IsChecked=false;
        eye.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        Check(File.ReadAllText("XinTiao.ini").Contains("eyeRestMinutes=45"), "custom eye rest interval");
        Preview(5);
        Pump(1260);
        Check(Motion<string>("PoseKey")=="White-Daily-EyeRest" && Label("Words").Contains("远处"),"explicit preview of muted eye break");
        Capture("eye-rest");
        Tap();
        Check(Field("_daily").ToString()=="None" && Label("Words").Contains("云") && Motion<string>("PoseKey")=="White-Shy","eye break response");
        Click("Companion");
        var button=DailyPart<ToggleButton>(2,"Switch");
        button.IsChecked=false;
        button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        DailyPart<Button>(2,"Change").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Check(DailyPart<ToggleButton>(2,"Switch").IsChecked==false && File.ReadAllText("XinTiao.ini").Contains("waterMinutes=60"),
            "individual toggle and interval control");
        var log=File.ReadAllText("XinTiao.Journal.log");
        var money=Label("Amount");
        Preview(2);
        Pump(1970);
        Capture("water");
        Check(Field("_daily").ToString()=="Water" && Motion<string>("PoseKey")=="White-Daily-Water" &&
            CurrentItem()==null && Label("Words").Contains("水"),"preview drink while muted and off duty");
        var mouse=new MouseButtonEventArgs(Mouse.PrimaryDevice,Environment.TickCount,MouseButton.Left);
        mouse.RoutedEvent=UIElement.MouseLeftButtonDownEvent;
        Invoke("Pet_Down",null,mouse);
        mouse.RoutedEvent=UIElement.MouseLeftButtonUpEvent;
        Invoke("Pet_Up",null,mouse);
        Check(Label("Words").Contains("碰杯") && Motion<string>("PoseKey")=="White-Heart","tap replies to water invitation");
        Click("Companion");
        Preview(3);
        Pump(2010);
        Capture("stretch");
        Check(Field("_daily").ToString()=="Stretch" && Motion<string>("PoseKey")=="White-Daily-Stretch" &&
            Label("Amount")==money && File.ReadAllText("XinTiao.Journal.log")==log &&
            Label("Status")=="休息中", "daily previews leave salary and rewards untouched");
        Click("Settings");
        Part<TextBox>("SalaryBox").Text="5555";
        Press("CompanionLink");
        Click("DailyDone");
        Check(Part<Border>("Settings").IsVisible && Part<TextBox>("SalaryBox").Text=="5555","return to unsaved salary settings");
        Click("Back");
        var tomorrow=DateTime.Today.AddDays(1);
        var now=(TimeSpan)typeof(MainWindow).GetMethod("AwakeNow",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);
        Click("Journal");
        Invoke("TryDaily",tomorrow.AddHours(7),now+TimeSpan.FromMinutes(10));
        Check(Field("_daily").ToString()=="None","panels defer scheduled greetings");
        Click("Back");
        Invoke("TryDaily",tomorrow.AddHours(7),now+TimeSpan.FromMinutes(11));
        Pump(810);
        Capture("morning");
        Check(Field("_daily").ToString()=="Morning" && Motion<string>("PoseKey")=="White-Daily-Morning","morning delivered when ready");
        Invoke("TryDaily",tomorrow.AddHours(19),now+TimeSpan.FromMinutes(20));
        Check(Field("_daily").ToString()=="Morning","active reactions cannot be overwritten by another reminder");
        Invoke("Resume");
        Invoke("TryDaily",tomorrow.AddHours(19),now+TimeSpan.FromMinutes(21));
        Pump(940);
        Capture("evening");
        Check(Field("_daily").ToString()=="Evening" && Motion<string>("PoseKey")=="White-Daily-Evening","evening at local time");
        Invoke("Resume");
        Invoke("TryDaily",tomorrow.AddHours(23),now+TimeSpan.FromMinutes(31));
        Pump(1670);
        Capture("nap");
        Check(Motion<string>("PoseKey")=="White-Daily-Nap" && Field("_daily").ToString()=="Nap","quiet time nap uses the book pillow");
        Invoke("Pet_Down",null,mouse);
        Invoke("Pet_Up",null,mouse);
        Check(Label("Words").Contains("醒啦") && Motion<string>("PoseKey")=="White-Peace","tap to wake");
        Click("Hide");
        Invoke("TryDaily",tomorrow.AddDays(1).AddHours(7),now+TimeSpan.FromMinutes(65));
        Check(Field("_daily").ToString()=="None" && !window.IsVisible,"no greetings in tray");
        window.Close();
        Open();
        Click("Companion");
        Check(DailyPart<ToggleButton>(2,"Switch").IsChecked==false && DailyPart<ToggleButton>(5,"Switch").IsChecked==false,
            "reminder preferences restored after restart");
        var water=DailyPart<ToggleButton>(2,"Switch");
        water.IsChecked=true;
        water.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        DailyPart<Button>(2,"Change").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Click("Back");
        Click("Work");
        Invoke("Resume");
        now=(TimeSpan)typeof(MainWindow).GetMethod("AwakeNow",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);
        var afternoon=DateTime.Today.AddHours(14);
        Invoke("TryDaily",afternoon,now+TimeSpan.FromMinutes(59));
        Check(Field("_daily").ToString()=="None" && Label("Status")=="上班中","break interval measured from actual shift start");
        Invoke("TryDaily",afternoon.AddHours(1),now+TimeSpan.FromMinutes(60));
        Check(Field("_daily").ToString()=="Stretch" && Label("Status")=="上班中","shift schedules a stretch at one hour");
        Invoke("Resume");
        Invoke("TryDaily",afternoon.AddMinutes(90),now+TimeSpan.FromMinutes(90));
        Check(Field("_daily").ToString()=="Water" && Label("Status")=="上班中","shift honors a customized drink interval");
        Click("Work");
        Invoke("Resume");
        Invoke("TryDaily",afternoon.AddHours(3),now+TimeSpan.FromMinutes(180));
        Check(Field("_daily").ToString()=="None" && Label("Status")=="休息中","off duty stops automatic work reminders");
        window.Close();

        // Let the salary timer cross the first timed reward while a nap is playing.
        File.WriteAllLines("XinTiao.Salary.ini",new[] { "salary=626400","workdays=21.75","hours=8","working=0","today=0","total=0" });
        Open();
        Click("Work");
        Click("Companion");
        Preview(4);
        Check(Field("_daily").ToString()=="Nap","nap starts before first milestone");
        ReachFirstGift();
        Pump(2460);
        Check(CurrentItem()!=null && Field("_daily").ToString()=="None" && File.ReadAllLines("XinTiao.Journal.log").Length>0,
            "earned rewards take priority over daily interactions and persist");
        window.Close();
    }

    private static void SelectCard(int index)
    {
        var tile = (Button)Part<UniformGrid>("Stamps").Children[index];
        tile.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
    }

    private static string AlbumPose()
    {
        var figure = Part<FrameworkElement>("AlbumSprite");
        if (!(bool)figure.GetType().GetProperty("Running", Private).GetValue(figure, null)) return null;
        return (string)figure.GetType().GetProperty("PoseKey", Private).GetValue(figure, null);
    }

    private static Rect ScreenBounds(FrameworkElement element)
    {
        return new Rect(element.PointToScreen(new Point()),
                        element.PointToScreen(new Point(element.ActualWidth, element.ActualHeight)));
    }

    private static void CheckPageFrames(string outfit, string target, Action change)
    {
        // WPF can report a correct layout while the compositor still presents the
        // previous bitmap at a new origin. Watch the native pet window as well.
        var root = (FrameworkElement)window.Content;
        var journal = Part<Viewbox>("Journal");
        var pet = Part<Grid>("PetLayer");
        var bond = Part<Grid>("BondPanel");
        var settings = Part<Border>("Settings");
        var stamps = Part<UniformGrid>("Stamps");
        FrameworkElement surface = target == "Journal" ? journal : root;
        var desktop = ScreenBounds(root);
        var source = (System.Windows.Interop.HwndSource)PresentationSource.FromVisual(window);
        int moves = 0;
        System.Windows.Interop.HwndSourceHook observe = delegate(IntPtr hwnd, int message, IntPtr w, IntPtr l, ref bool handled)
        {
            if (message == 3 || message == 5) moves++; // WM_MOVE, WM_SIZE
            return IntPtr.Zero;
        };
        Rect first = Rect.Empty;
        bool valid = true;
        EventHandler render = delegate
        {
            valid &= ScreenBounds(root) == desktop;
            if (target == "Journal" && !journal.IsVisible) return; // Host is still hidden while being positioned.
            var bounds = ScreenBounds(surface);
            if (first.IsEmpty) first = bounds;
            valid &= bounds == first && (pet.IsVisible && pet.IsHitTestVisible) == (target == "Pet") &&
                     settings.IsVisible == (target == "Settings") &&
                     bond.IsVisible == (target == "Bond") && journal.IsVisible == (target == "Journal") &&
                     (!journal.IsVisible || (Window.GetWindow(journal).Owner == window && stamps.Children.Count == 6));
        };
        source.AddHook(observe);
        CompositionTarget.Rendering += render;
        try { change(); Pump(120); }
        finally { CompositionTarget.Rendering -= render; source.RemoveHook(observe); }
        Check(moves == 0 && desktop == ScreenBounds(root), outfit + " keeps the pet HWND stationary for " + target);
        Check(valid && surface.IsVisible && first == ScreenBounds(surface), outfit + " renders " + target + " at final bounds from the first frame");
        CheckAltTab(Window.GetWindow(surface),outfit+" "+target);
    }

    private static void CheckPageTransitions()
    {
        foreach (string outfit in new[] { "Red", "White", "JK" })
        {
            File.WriteAllLines("XinTiao.ini", new[] { "outfit=" + outfit, "topmost=0", "typingCompanion=0" });
            File.WriteAllLines("XinTiao.Salary.ini", new[] { "salary=9000", "working=0", "today=7", "total=15" });
            File.WriteAllLines("XinTiao.Journal.log", new[] { "d0:0@2" });
            Open();
            ((DispatcherTimer)Field("_clock")).Stop();
            Invoke("Resume");
            window.Top = SystemParameters.WorkArea.Bottom - window.ActualHeight - 2;
            window.Left = SystemParameters.WorkArea.Right - window.ActualWidth - 3;
            Pump(80);
            var root = (FrameworkElement)window.Content;
            var desktop = ScreenBounds(root);
            var stage = ScreenBounds(Part<Grid>("PetLayer"));
            Invoke("Pet_Enter", null, null);
            Pump(80);
            Check(CanClick("DockSettings"), outfit + " bottom settings gear receives input");
            CheckAltTab(window,outfit+" startup");
            CheckPageHands("WorkButton","DockSettings");
            CheckPageFrames(outfit, "Settings", () => Press("DockSettings"));
            CheckPageHands("Board","Settings","SaveSettings");
            Check(QueryCursorOn("SalaryBox")==Cursors.IBeam,outfit+" settings keep the text cursor on salary input");
            Part<TextBox>("SalaryBox").Text = "12345";
            Invoke("RevealExisting");
            Check(CanClick("SalaryBox") && Part<TextBox>("SalaryBox").Text == "12345",
                  outfit + " relaunch preserves an unsaved salary edit");
            var board = ScreenBounds(Part<Border>("Board"));
            Check(Math.Abs(board.Top + board.Bottom - stage.Top - stage.Bottom) <= 2 &&
                  CanClick("SalaryBox") && CanClick("SaveSettings"), outfit + " settings stay centered on the pet stage");
            CheckPageFrames(outfit, "Pet", () => Click("Back"));
            Check(ScreenBounds(Part<Grid>("PetLayer")) == stage && CanClick("Character"),
                  outfit + " closing settings restores the original pet hit area");
            CheckPageFrames(outfit, "Journal", () => Click("Journal"));
            CheckPageHands("AlbumBook","AlbumClose","AlbumReplay");
            CheckPageFrames(outfit, "Pet", () => Press("AlbumClose"));
            Check(ScreenBounds(root) == desktop && ScreenBounds(Part<Grid>("PetLayer")) == stage,
                  outfit + " restores window and pet at the screen edge");
            CheckPageFrames(outfit, "Journal", () => Click("Journal"));
            Press("AlbumReplay");
            Pump(80);
            var book = Window.GetWindow(Part<Viewbox>("Journal"));
            Invoke("RevealExisting");
            Check(book.IsVisible && Field("_albumWindow") == book, outfit + " relaunch keeps the same journal open");
            Check(((DispatcherTimer)Field("_albumClock")).IsEnabled && book.Owner == window &&
                  !book.ShowInTaskbar && window.OwnedWindows.Count == 1, outfit + " replay uses one owned book window");
            CheckPageFrames(outfit, "Pet", () => book.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice,
                PresentationSource.FromVisual(book), Environment.TickCount, Key.Escape) { RoutedEvent = Keyboard.PreviewKeyDownEvent }));
            Check(!((DispatcherTimer)Field("_albumClock")).IsEnabled && ScreenBounds(root) == desktop &&
                  window.OwnedWindows.Count == 0 && book.Content == null,
                  outfit + " Escape during replay restores the original desktop");
            CheckPageFrames(outfit, "Bond", () => Click("BondLink"));
            CheckPageHands("BondPanel","BondRows");
            CheckPageFrames(outfit, "Pet", () => Click("Back"));
            Check(ScreenBounds(root) == desktop && ScreenBounds(Part<Grid>("PetLayer")) == stage,
                  outfit + " heart book preserves the desktop and headroom");
            Click("Journal");
            Window.GetWindow(Part<Viewbox>("Journal")).Close();
            Pump(80);
            Check(window.IsVisible && window.OwnedWindows.Count == 0 && ScreenBounds(root) == desktop &&
                  CanClick("Character"), outfit + " window close also restores the pet");
            Click("Journal");
            Pump(100);
            Check(CanClick("AlbumClose") && window.OwnedWindows.Count == 1, outfit + " can reopen the closed book");
            CheckAltTab(Window.GetWindow(Part<Viewbox>("Journal")),outfit+" reopened journal");
            CheckPageHands("AlbumClose");
            Press("AlbumClose");
            Click("Closet");
            Pump(80);
            CheckPageHands("Closet","RedDress","WhiteDress","JKDress");
            window.Close();
        }
    }

    private static void CheckAlbum()
    {
        CheckPageTransitions();
        File.WriteAllLines("XinTiao.ini",new[]{"outfit=Red","position=0,0"});
        File.WriteAllLines("XinTiao.Salary.ini",new[]{"salary=626400","workdays=21.75","hours=8","working=0","total=0","today=0","surprise_target=100",
            "last_start_date="+DateTime.Today.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)});
        string[] log = {"d0:0","s0@2","s1@2","s2@2","s0@2","s4@2","s6@2","s7@2","s8@2","s10@2","s12@2","s13@2","s14@2","s0@2"};
        File.WriteAllLines("XinTiao.Journal.log",log);
        Open();
        Invoke("Resume");
        double x=window.Left, y=window.Top;
        Click("Journal");
        Pump(220);
        Check(Part<Viewbox>("Journal").IsVisible && !Part<Border>("Board").IsVisible &&
              Window.GetWindow(Part<Viewbox>("Journal")).ActualWidth > 344 && window.ActualWidth == 344,
            "double-page book expands independently of the other panels");
        Check(CanClick("AlbumClose") && CanClick("AlbumReplay") && CanClick("LegacyToggle") && CanClick("JournalSettings"), "book controls receive input");
        Part<RadioButton>("SurpriseItems").IsChecked=true;
        Pump(160);
        Check(Label("CardNumber")=="No. 055" && Label("CollectedCount")=="已收获 × 3" && Label("CollectionSize").Contains("11 / 16"),
            "duplicate receipts do not inflate the number of unlocked items");
        Capture("album-owned");
        SelectCard(3);
        Pump(100);
        Check(Label("CardTitle")=="神秘藏品" && Label("CardWords").Contains("随机") && !Part<Button>("AlbumReplay").IsEnabled &&
            !((Button)Part<UniformGrid>("Stamps").Children[3]).ToolTip.ToString().Contains("行星"),"locked surprise conceals title and explains acquisition");
        Press("AlbumReplay");
        Check(AlbumPose()==null,"locked item cannot be replayed");
        Capture("album-locked");
        SelectCard(0);
        Press("AlbumReplay");
        Pump(1320);
        Check(AlbumPose()=="Red-Butterfly" && CurrentItem()==null && Label("ReplayLabel")=="返回大图", "in-place replay uses current dress");
        Capture("album-replay");
        Press("AlbumReplay");
        Check(AlbumPose()==null && Part<FrameworkElement>("LargeArt").IsVisible, "manual return");
        Press("AlbumReplay");
        Press("NextPage");
        Check(AlbumPose()==null && Label("CardNumber")=="No. 061", "turning page stops replay");
        Press("PreviousPage");
        Part<RadioButton>("CareerItems").IsChecked=true;
        Check(Label("CardWords").Contains(4000.ToString("N0")), "cumulative amount reflects milestone");
        Press("NextPage");
        SelectCard(2);
        Check(Label("CardWords").Contains(108000.ToString("N0")), "final souvenir has the correct threshold");
        Press("LegacyToggle");
        Part<RadioButton>("SurpriseItems").IsChecked=true;
        Check(Part<StackPanel>("EmptyJournal").IsVisible && !Part<Button>("AlbumReplay").IsVisible, "empty legacy category has no stale details");
        Press("LegacyToggle");
        Part<RadioButton>("DailyItems").IsChecked=true;
        Check(Label("CollectionSize").Contains("0 / 54") && Label("CardWords").Contains("35 分钟"), "legacy d0 cannot unlock a new d0 card");
        Capture("album-daily-hint");
        Press("AlbumClose");
        Pump(140);
        Check(Math.Abs(x-window.Left)<1 && Math.Abs(y-window.Top)<1 && window.Width==344 && window.Height==388, "restores desktop point at monitor edge");
        Check(File.ReadAllLines("XinTiao.Journal.log").SequenceEqual(log) && Label("Status")=="休息中", "browsing and replay preserve records and status");
        Click("Work");
        Click("Journal");
        Press("AlbumReplay");
        ReachFirstGift();
        for (int i=0; i<36 && File.ReadAllLines("XinTiao.Journal.log").Length==log.Length; i++) Pump(100);
        Check(Label("CollectionSize").Contains("12 / 79") && Label("CardTitle")=="晚霞瓶" && AlbumPose()!=null &&
            Label("Status")=="上班中" && File.ReadAllLines("XinTiao.Journal.log").Length==log.Length+1, "one timed gift unlocks without interrupting the open replay");
        Press("PreviousPage");
        Check(Label("CardNumber")=="No. 049", "live unlocks preserve reading position");
        window.Close();
        Check(File.ReadAllLines("XinTiao.ini").Contains("position=0,0"), "closing from the book saves the desktop position");
        Open();
        Click("Journal");
        Check(Label("CollectionSize").Contains("12 / 79"), "reopening preserves mixed collection and new awards");
        window.Close();
    }

    private static void CheckGifts()
    {
        File.WriteAllLines("XinTiao.Salary.ini",new[]{"salary=12800","working=0","total=0","today=0","surprise_target=100"});
        var codes=new System.Collections.Generic.List<string>{"d5:0","s0","c0"};
        for(int d=0;d<18;d++) for(int p=0;p<3;p++) codes.Add("d"+d+":"+p+"@2");
        for(int i=15;i>=0;i--) codes.Add("s"+i+"@2");
        for(int i=0;i<9;i++) codes.Add("c"+i+"@2");
        File.WriteAllLines("XinTiao.Journal.log",codes);
        Open();
        Invoke("Resume");
        Click("Journal");
        Pump(250);
        var tiles=Part<UniformGrid>("Stamps");
        Check(tiles.Children.Count==6 && Label("CollectionSize").Contains("79 / 79") && Label("PageNumber").Contains("14 页"),
            "79 gifts are paged separately from the original records");
        Capture("gifts");
        for(int i=1;i<=79;i++)
        {
            if(i>1 && (i-1)%6==0) Press("NextPage");
            SelectCard((i-1)%6);
            window.UpdateLayout();
            Check(Label("CardNumber")=="No. "+i.ToString("000") && Label("CardWords").Length>0 &&
                Part<Button>("AlbumReplay").IsEnabled && Label("CollectedCount")=="已收获 × 1", "illustration and dialogue "+i);
        }
        Check(tiles.Children.Count==1 && !Part<Button>("NextPage").IsEnabled, "last gift alone on final page");
        Part<RadioButton>("DailyItems").IsChecked = true;
        Pump(110);
        Check(Label("CollectionSize").Contains("54 / 54"),"all daily items without original milk tea");
        Capture("gifts-daily");
        Part<RadioButton>("SurpriseItems").IsChecked = true;
        Pump(110);
        Check(Label("CollectionSize").Contains("16 / 16"),"surprise pool independent of the old daily items");
        Capture("gifts-surprise");
        Press("AlbumReplay");
        Pump(1200);
        Check(Label("CardTitle")=="晚霞瓶" && Label("CardWords").Replace("\n","")=="刚才你在忙，我就装了一点晚霞回来。" &&
            ((DispatcherTimer)Field("_albumClock")).Interval.TotalSeconds==4 && AlbumPose()!=null, "four-second sunset with approved dialogue");
        Capture("sunset");
        Part<RadioButton>("CareerItems").IsChecked = true;
        Pump(120);
        Check(Label("CollectionSize").Contains("9 / 9") && AlbumPose()==null,"nine souvenirs, changing filters stops replay");
        SelectCard(4);
        Capture("souvenirs");
        Press("NextPage");
        SelectCard(2);
        Press("AlbumReplay");
        Pump(1240);
        Check(Label("CardTitle")=="下次也坐靠窗吧" && Label("CardWords").Contains("票我买好啦") &&
            ((DispatcherTimer)Field("_albumClock")).Interval.TotalSeconds==6 && AlbumPose()!=null,"album replays for six seconds");
        Capture("album");
        Check(File.ReadAllLines("XinTiao.Journal.log").SequenceEqual(codes) && Label("Status")=="休息中", "gift replays leave mixed journal and work status intact");
        window.Close();
    }

    private static void CampusGallery()
    {
        string[] poses={"Idle","Work","Watch","Seedling","Grade","Soda","Badminton","Taiyaki"};
        var gallery=new DrawingVisual();
        using(var dc=gallery.RenderOpen())
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(255,246,232)),null,new Rect(0,0,960,632));
            for(int i=0;i<poses.Length;i++)
            {
                var shot=new BitmapImage(new Uri(Path.GetFullPath("JK-"+poses[i]+".png")));
                var art=new CroppedBitmap(shot,new Int32Rect(104,152,480,608));
                dc.DrawImage(art,new Rect(i%4*240,6+i/4*316,240,304));
            }
        }
        var board=new RenderTargetBitmap(1440,948,144,144,PixelFormats.Pbgra32);
        board.Render(gallery);
        SaveImage("campus-actions",board);
        using(var dc=gallery.RenderOpen())
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(255,246,232)),null,new Rect(0,0,1280,400));
            int x=0;
            foreach(string name in new[]{"Backpack","Blink","Wave","Smile"})
            {
                var shot=new BitmapImage(new Uri(Path.GetFullPath("JK-"+name+".png")));
                dc.DrawImage(shot,new Rect(x,0,320,400));
                x+=320;
            }
        }
        board=new RenderTargetBitmap(1280,400,96,96,PixelFormats.Pbgra32);
        board.Render(gallery);
        SaveImage("campus-greetings",board);
    }

    // Sample the real WPF renderer at fixed times. The closed portion of a
    // blink lasts only 39 ms, too short to assert reliably with a UI timer.
    private static BitmapSource CampusFrame(double age,string rewardSurface)
    {
        // The harvest preview uses an 860 x 965 canvas with 8 units of headroom.
        return FigureFrame(rewardSurface,age,344,386,965,8);
    }

    private static BitmapSource CampusFrame(double age,bool bond=false)
    {
        // Include the additional clearance for the umbrella and the track.
        return bond ? FigureFrame("Sprite",age,320,426,1104,53) : FigureFrame("Sprite",age,320,400,958,0);
    }

    private static BitmapSource FigureFrame(string surface,double age,int width,int height,double sourceHeight,double top)
    {
        var sprite=Part<FrameworkElement>(surface);
        var type=sprite.GetType();
        object pose=type.GetField("_current",Private).GetValue(sprite);
        object act=type.GetField("_action",Private).GetValue(sprite);
        var frame=(Rect)pose.GetType().GetField("Bounds",Private).GetValue(pose);
        var visual=new DrawingVisual();
        RenderOptions.SetBitmapScalingMode(visual,BitmapScalingMode.HighQuality);
        using(var dc=visual.RenderOpen())
        {
            double k=height/sourceHeight;
            dc.PushTransform(new TranslateTransform(0,(frame.Y+top)*k));
            type.GetMethod("Draw",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,
                new object[]{dc,new Size(width,frame.Height*k),pose,null,age,age,0.0,0.0,0.0,act,null});
            dc.Pop();
        }
        var image=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);
        image.Render(visual);
        return image;
    }

    private static int EyeInk(double age)
    {
        int[] pixels=ReadPixels(CampusFrame(age));
        int ink=0;
        for(int y=162;y<191;y++)
        for(int x=115;x<205;x++)
            if(((pixels[y*320+x]>>16)&255)<150) ink++;
        return ink;
    }

    private static void CheckCampusGreeting()
    {
        Check(Math.Abs(Part<ScaleTransform>("Breath").ScaleY-1)<.0001,"JK uses its own breath without stretching");
        int open=EyeInk(1.3), shut=EyeInk(1.43);
        Check(open>shut*2 && EyeInk(1.57)>shut*2 && EyeInk(5.70)<open*.6 &&
            EyeInk(5.9)>shut*2 && EyeInk(6.04)<open*.6,"JK single and double blink with eyes reopening");
        SaveImage("JK-Backpack",CampusFrame(.82));
        SaveImage("JK-Blink",CampusFrame(1.43));
        Click("Wave");
        Check(Motion<string>("PoseKey")=="JK-Greet" &&
            ((DispatcherTimer)Field("_reaction")).Interval.TotalMilliseconds==2260,"JK wave timing");
        var wave=CampusFrame(.30);
        SaveImage("JK-Wave",wave);
        Check(EyeInk(1.37)<open*.6 && EyeInk(1.6)>shut*2 &&
            !ReadPixels(wave).SequenceEqual(ReadPixels(CampusFrame(.92))),"JK wave moves and blinks");
        WaitForTapEnd();
        Check(Motion<string>("PoseKey")=="JK-Idle" && Label("Status")=="休息中","wave returns to backpack");
    }

    private static void CheckCampusIdle()
    {
        string[] cards={"Watch","Seedling","Idle-Pencil","Idle-Console","Idle-Fan","Idle-Cloud","Idle-Yoyo","Idle-Globe"};
        int[] durations={3100,3800,3800,4600,4200,4800,4000,5000};
        double[] sample={1.108,.86,1.64,2.02,1.023,2.3};
        var idle=(DispatcherTimer)Field("_idle");
        var reaction=(DispatcherTimer)Field("_reaction");
        var gallery=new DrawingVisual();
        string last="",balance=Label("Amount"),journal=File.ReadAllText("XinTiao.Journal.log");
        Invoke("Pet_Enter",null,null);
        Invoke("Idle_Tick",null,EventArgs.Empty);
        Check(!(bool)Field("_playingIdle") && Motion<string>("PoseKey")=="JK-Idle","hover defers campus break");
        Invoke("Pet_Leave",null,null);
        using(var dc=gallery.RenderOpen())
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(255,246,235)),null,new Rect(0,0,960,800));
            for(int round=0;round<3;round++)
            {
                var seen=new bool[cards.Length];
                for(int i=0;i<cards.Length;i++)
                {
                    if(!idle.IsEnabled || idle.Interval.TotalSeconds<15 || idle.Interval.TotalSeconds>28)
                        throw new Exception("JK idle timer lost its quiet interval");
                    DrawIdle();
                    string key=Motion<string>("PoseKey");
                    int slot=Array.FindIndex(cards,name=>key=="JK-"+name);
                    if(slot<0 || seen[slot] || last==key || idle.Interval.TotalMilliseconds!=durations[slot] ||
                        !(bool)Field("_playingIdle") || reaction.IsEnabled || Label("Words")!="" ||
                        Motion<bool>("Transitioning") || Part<Viewbox>("BlinkOverlay").IsVisible)
                        throw new Exception("Invalid JK idle selection "+key);
                    seen[slot]=true;
                    last=key;
                    if(round==0)
                    {
                        Pump(slot<2?1280:(int)(sample[slot-2]*1000));
                        Capture(key);
                        if(slot>=2)
                        {
                            int cell=slot-2;
                            var shot=CampusFrame(sample[cell]);
                            Check(Part<ScaleTransform>("Breath").ScaleY==1 &&
                                !ReadPixels(shot).SequenceEqual(ReadPixels(CampusFrame(sample[cell]+.38))),
                                key+" prop moves without stretching");
                            dc.DrawImage(shot,new Rect(cell%3*320,cell/3*400,320,400));
                        }
                    }
                    if(round==1 && i==2)
                    {
                        Click("Closet"); Press("RedDress"); Press("JKDress"); Click("Back");
                    }
                    else DrawIdle();
                    if((bool)Field("_playingIdle") || Motion<string>("PoseKey")!="JK-Idle")
                        throw new Exception(key+" did not return to backpack");
                }
            }
        }
        var board=new RenderTargetBitmap(960,800,96,96,PixelFormats.Pbgra32);
        board.Render(gallery);
        SaveImage("campus-idle",board);
        Check(Label("Amount")==balance && File.ReadAllText("XinTiao.Journal.log")==journal,
            "JK three silent rounds of eight, no repeats, wardrobe interruption keeps deck and accounting");
    }

    private static readonly string[] RecessNames={"PaperPlane","BubbleGum","ChalkCat","WalkReply","KiteReply","WakeReply"};
    private static readonly BitmapSource[] RecessShots=new BitmapSource[6];
    private static void CheckRecess(int index)
    {
        string key="JK-"+RecessNames[index];
        string[] words={"接好，里面藏着一句悄悄话。","噗！你也闻到草莓味了吗？","猜猜我画的是谁？",
            "走吧，一起去散散步！","看见啦，风筝飞得好高！","嗯？醒啦，我在听呢！"};
        int[] milliseconds={2650,2450,2720,2500,2300,2300};
        double[] samples={.90,1.28,1.74,.85,1.10,1.01};
        Check(Motion<string>("PoseKey")==key && Label("Words")==words[index] &&
            ((DispatcherTimer)Field("_reaction")).Interval.TotalMilliseconds==milliseconds[index] &&
            Field("_daily").ToString()=="None" && Field("_interaction")==null && !Motion<bool>("Transitioning") &&
            Math.Abs(Part<ScaleTransform>("Breath").ScaleY-1)<.0001,"JK approved line, timing and direct cut "+key);
        var shot=FigureFrame("Sprite",samples[index],360,480,960,0);
        var pixels=ReadPixels(shot);
        var other=ReadPixels(FigureFrame("Sprite",.62,360,480,960,0));
        // In the seated drawing the bracelet shines over the skirt, above the socks.
        int legs=360*(key=="JK-WakeReply"?405:375);
        Check(!pixels.SequenceEqual(other) && pixels.Skip(legs).SequenceEqual(other.Skip(legs)),
            "moving accents, still legs and shoes "+key);
        RecessShots[index]=shot;
    }

    private static void CheckCampusDaily()
    {
        string[] names={"Morning","Evening","Water","Stretch","Nap","EyeRest"};
        string[] cues={"吐司","弹首歌","温温的","走两步","小橘","风筝"};
        int[] ms={3900,3900,5200,5600,7200,5000};
        double[] sample={.83,1.57,2.76,2.55,2.45,2.33};
        var balance=Label("Amount");
        var log=File.ReadAllText("XinTiao.Journal.log");
        var gallery=new DrawingVisual();
        using(var dc=gallery.RenderOpen())
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(255,246,235)),null,new Rect(0,0,960,800));
            foreach(int i in new[]{0,1,2,3,5,4})
            {
                Click("Companion"); Preview(i); Pump(260);
                Check(Motion<string>("PoseKey")=="JK-Daily-"+names[i] && Label("Words").Contains(cues[i]) &&
                    ((DispatcherTimer)Field("_reaction")).Interval.TotalMilliseconds==ms[i] &&
                    Math.Abs(Part<ScaleTransform>("Breath").ScaleY-1)<.0001 && !Motion<bool>("Transitioning"),
                    "JK daily preview, line, timing and scale "+names[i]);
                var shot=CampusFrame(sample[i]);
                Check(!ReadPixels(shot).SequenceEqual(ReadPixels(CampusFrame(sample[i]+.39))),
                    "JK daily effects move "+names[i]);
                int cell=i==4 ? 5 : i==5 ? 4 : i;
                dc.DrawImage(shot,new Rect(cell%3*320,cell/3*400,320,400));
                Tap();
                if(i<3) Check(Motion<string>("PoseKey")=="JK-Heart","JK keeps heart reply "+names[i]);
                else CheckRecess(cell);
            }
        }
        var board=new RenderTargetBitmap(960,800,96,96,PixelFormats.Pbgra32);
        board.Render(gallery);
        SaveImage("campus-daily",board);
        var replies=new DrawingVisual();
        using(var dc=replies.RenderOpen())
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(255,246,235)),null,new Rect(0,0,1080,960));
            for(int i=0;i<6;i++)dc.DrawImage(RecessShots[i],new Rect(i%3*360,i/3*480,360,480));
        }
        var recess=new RenderTargetBitmap(1080,960,96,96,PixelFormats.Pbgra32);
        recess.Render(replies);
        SaveImage("campus-recess",recess);
        Invoke("Resume");
        Check(Motion<string>("PoseKey")=="JK-Idle" && Label("Amount")==balance &&
            File.ReadAllText("XinTiao.Journal.log")==log,"JK daily preview returns to idle without pay or rewards");
    }

    private static void CheckCampusInteractions()
    {
        // Exercise the two tap cards and eight menu commands, including the
        // same live pat/typing clocks used when the menu is closed.
        var balance=Label("Amount");
        var book=File.ReadAllText("XinTiao.Journal.log");
        var reaction=(DispatcherTimer)Field("_reaction");
        Invoke("Resume");
        CheckHoverCursors("JK");
        Strokes(1000,40,76,117,76);
        var pat=Field("_interaction");
        Check(Motion<string>("PoseKey")=="JK-Pat" && ChargeAt(0)==10,"JK first stroke");
        CheckPatCursors("JK");
        Strokes(1500,40,115);
        Check(pat==Field("_interaction") && ChargeAt(0)==20,"JK second stroke without restarting");
        Strokes(1860,40,76);
        FillCharge("JK");
        Check(Label("Words").Contains("颁个奖"),"JK full heart reveals medal");
        Invoke("Resume");
        Beats(3100,3);
        var piano=Field("_interaction");
        Beats(3500,18);
        Check(Motion<string>("PoseKey")=="JK-Typing" && piano==Field("_interaction") &&
            Label("Words").Contains("我弹") && reaction.Interval.TotalMilliseconds==1550,"JK continuous piano");
        Invoke("Resume");
        string[] names={"Pat","Charge","Cheek","Near","Hold","Typing","Away","Back","Chase","Bloom"};
        string[] cues={"摸两下","颁个奖","桃子","悄悄","小熊","我弹","等你","分你听","停在","春天"};
        int[] ms={3400,3180,2150,2240,2620,5500,4800,3750,5000,4000};
        double[] sample={1.13,2.58,.82,.93,1.37,2.62,1.43,1.41,3.78,1.68};
        int[] slots={0,9,1,2,3,4,5,6,7,8};
        var gallery=new DrawingVisual();
        using(var dc=gallery.RenderOpen())
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(255,246,235)),null,new Rect(0,0,1600,800));
            foreach(int i in new[]{8,9,0,1,2,3,4,5,6,7})
            {
                if(i==0) { Invoke("Resume"); OpenInteractions(); }
                if(i>=8) TapUntil(names[i]);
                else DailyPart<Button>(i,"Play","InteractionRows").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                if(i==1) { Pump(1290);Check(ChargeAt(0)==30,"JK preview starts on the pat arc");Pump(4850); }
                else Pump(230);
                Check(Motion<string>("PoseKey")=="JK-"+names[i] && Label("Words").Contains(cues[i]) &&
                    reaction.Interval.TotalMilliseconds==ms[i] && Math.Abs(Part<ScaleTransform>("Breath").ScaleY-1)<.0001,
                    "JK interaction, caption, timing and scale "+names[i]);
                var shot=CampusFrame(sample[i]);
                Check(!ReadPixels(shot).SequenceEqual(ReadPixels(CampusFrame(sample[i]+.33))),"JK animated accents "+names[i]);
                dc.DrawImage(shot,new Rect(slots[i]%5*320,slots[i]/5*400,320,400));
                if(i>=8)
                {
                    Invoke("FollowGarden",new Point(78,132),.3);
                    Invoke("FollowGarden",new Point(248,112),.4);
                    Check(reaction.Interval.TotalMilliseconds==(i==8?2850:2050),"JK follows the pointer "+names[i]);
                    if(i==8)
                    {
                        var chase=Field("_interaction");
                        var p=(Point)chase.GetType().GetMethod("ButterflyAt",Private).Invoke(chase,new object[]{2.2});
                        // The upper rim of the calibrated fan is at (186.4, 413.8) on the 720px drawing.
                        Check((p-new Point(140.1,142.7)).Length<1.0,"JK butterfly lands on the fan");
                    }
                }
                if(i==0 || i==1 || i==5 || i==6) { Pump(270); Capture("campus-interaction-"+i); }
            }
        }
        var board=new RenderTargetBitmap(1600,800,96,96,PixelFormats.Pbgra32);
        board.Render(gallery);
        SaveImage("campus-interactions",board);
        Check(Label("Amount")==balance && File.ReadAllText("XinTiao.Journal.log")==book,"JK interactions preserve pay and journal");
    }

    private static void CheckCampusBond()
    {
        string[] titles={"早安风车","一人一半","纸杯暗号","同撑一把伞","星光列车"};
        string[] lines={"早呀，送你一阵风。","刚好掰开了，这半给你。","喂，听得见吗？","往我这边靠靠，别淋湿啦。","两张票，一起回家吧。"};
        string[] replies={"再吹一下，它转得好快！","碰个棒冰，夏天快乐！","两短一长，暗号对啦！","咦，伞下又挤进来一位！","你看，每一站都是我们呀。"};
        double[] first={1.62,2.1,1.63,2.1,2.44},second={2.28,1.75,2.51,2.53,2.44};
        string pay=Label("Amount"),book=File.ReadAllText("XinTiao.Journal.log");
        int points=BondValue("Total");
        var gallery=new DrawingVisual();
        using(var dc=gallery.RenderOpen())
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(255,246,235)),null,new Rect(0,0,1600,852));
            for(int i=0;i<SchoolActs.Length;i++)
            {
                OpenBook();
                if(i==0) Capture("campus-heartbook");
                object row=DailyPart<Button>(i,"Play","BondRows").DataContext;
                Check((string)row.GetType().GetProperty("Name").GetValue(row,null)==titles[i],"JK book title "+titles[i]);
                PlayPage(i);Pump(270);
                string key="JK-Bond-"+SchoolActs[i];
                Check(Motion<string>("PoseKey")==key && CanClick("BondReply") && Label("Words")==lines[i] &&
                    !((DispatcherTimer)Field("_idle")).IsEnabled,"manual JK scene "+key);
                if(i==1) { Pump(320); Capture("campus-bond"); }
                if(i==3) { Pump(730); Capture("campus-umbrella"); }
                var shot=CampusFrame(first[i],true);
                var pixels=ReadPixels(shot);
                dc.DrawImage(shot,new Rect(320*i,0,320,426));
                Check(!pixels.SequenceEqual(ReadPixels(CampusFrame(first[i]+.36,true))),"animated JK scene "+key);

                Press("BondReply");Pump(275);
                var timer=(DispatcherTimer)Field("_reaction");
                Check(Motion<string>("PoseKey")==key && Label("Words")==replies[i] &&
                    !Part<Button>("BondReply").IsVisible && timer.IsEnabled && timer.Interval.TotalMilliseconds==5000,
                    "JK second line and timer "+key);
                var reply=Field("_bondAct");
                Press("BondReply");
                Check(Field("_bondAct")==reply,"reply can only play once "+key);
                var answer=CampusFrame(second[i],true);
                Check(!pixels.SequenceEqual(ReadPixels(CampusFrame(first[i],true))) &&
                    !ReadPixels(answer).SequenceEqual(ReadPixels(CampusFrame(second[i]+.36,true))),"distinct animated JK reply "+key);
                dc.DrawImage(answer,new Rect(320*i,426,320,426));
                if(i==4)
                {
                    Invoke("Pet_Enter",null,null);Pump(1670);
                    Capture("campus-train-hover");
                    Invoke("Pet_Leave",null,null);
                }
                Invoke("Resume");
            }
        }
        var board=new RenderTargetBitmap(1600,852,96,96,PixelFormats.Pbgra32);
        board.Render(gallery);
        SaveImage("campus-friendship",board);
        Check(pay==Label("Amount") && book==File.ReadAllText("XinTiao.Journal.log") && points==BondValue("Total"),
            "campus book and replies leave salary, collection and points intact");
    }

    private static void CheckCampusHarvest()
    {
        string[] scenes={"Tray","Lens","Picnic","Map","Blanket","Stamp","Magic","Album"};
        int[] samples={1,14,21,36,45,52,58,78};
        File.WriteAllLines("XinTiao.ini",new[]{"outfit=JK","topmost=0"});
        File.WriteAllLines("XinTiao.Salary.ini",new[]{"salary=12800","working=0","total=0","today=0","surprise_target=100"});
        var log=new System.Collections.Generic.List<string>{"d5:0"};
        for(int d=0;d<18;d++) for(int p=0;p<3;p++) log.Add("d"+d+":"+p+"@2");
        for(int i=0;i<16;i++) log.Add("s"+i+"@2");
        for(int i=0;i<9;i++) log.Add("c"+i+"@2");
        File.WriteAllLines("XinTiao.Journal.log",log);
        Open();
        ((DispatcherTimer)Field("_clock")).Stop();
        Invoke("Resume");
        string pay=Label("Amount");
        int points=BondValue("Total");
        var reaction=(DispatcherTimer)Field("_reaction");
        var album=(DispatcherTimer)Field("_albumClock");
        var motion=Field("_motion");
        var receive=motion.GetType().GetMethod("Receive",Private);
        Click("Journal");Pump(160);
        var gallery=new DrawingVisual();
        using(var dc=gallery.RenderOpen())
        {
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(255,246,235)),null,new Rect(0,0,1376,772));
            for(int i=1;i<=79;i++)
            {
                if(i>1 && (i-1)%6==0) Press("NextPage");
                SelectCard((i-1)%6);
                window.UpdateLayout();
                string name=Label("CardTitle"),line=Label("CardWords").Replace("\n","").Replace("\r","");
                int group=i<=54?(i-1)/9:i<=70?6:7;
                string key="JK-Harvest-"+scenes[group];
                int seconds=i>70?6:4;
                Press("AlbumReplay");
                Check(AlbumPose()==key && album.Interval.TotalSeconds==seconds && CurrentItem()==null &&
                    Label("CardNumber")=="No. "+i.ToString("000") && Label("CollectedCount")=="已收获 × 1",
                    "JK replay "+i+" "+key+" "+name);
                double at=1.64+(group+1)*.068;
                var frame=CampusFrame(at,"AlbumSprite");
                var pixels=ReadPixels(frame);
                Check(!pixels.SequenceEqual(ReadPixels(CampusFrame(at+.41,"AlbumSprite"))),"animated JK item "+i);
                if(i==samples[group])
                {
                    dc.DrawImage(frame,new Rect(344*(group%4),386*(group/4),344,386));
                    if(i==36 || i==58 || i==78)
                    {
                        Pump(1680); Capture("campus-album-"+i);
                    }
                }
                Press("AlbumReplay");
                Check(!album.IsEnabled && AlbumPose()==null,"return to art "+i);
                // Compare the actual desktop and journal renderers at the
                // same timestamp, without generating a new salary event.
                receive.Invoke(motion,new object[]{"JK",name,(double)seconds,i>54});
                var reward=motion.GetType().GetProperty("CurrentReward",Private).GetValue(motion,null);
                string speech=(string)reward.GetType().GetField("Line",Private).GetValue(reward);
                Check(speech==line && Motion<string>("PoseKey")==key &&
                    pixels.SequenceEqual(ReadPixels(CampusFrame(at,"Sprite"))),"desktop and album agree "+i);
                motion.GetType().GetMethod("BeginIllustration",Private).Invoke(motion,null);
            }
        }
        var board=new RenderTargetBitmap(1376,772,96,96,PixelFormats.Pbgra32);
        board.Render(gallery);
        SaveImage("campus-harvest",board);
        Press("LegacyToggle");Pump(95);
        SelectCard(0);Press("AlbumReplay");Pump(130);
        Check(Part<Image>("BookPortrait").Tag==null && Part<Image>("BookPortrait").Height==109 &&
            album.IsEnabled && AlbumPose().StartsWith("JK-") && !AlbumPose().StartsWith("JK-Harvest-"),
            "original JK legacy replay remains available");
        Press("AlbumClose");Pump(160);
        Menu.Opacity=0;
        Invoke("PrepareMenu",false);Menu.IsOpen=true;Pump(85);
        ActivateItem(Part<MenuItem>("JournalMenu"));Press("HarvestLink");Pump(210);
        var presenter=(ContentPresenter)Part<ItemsControl>("SideStamps").ItemContainerGenerator.ContainerFromIndex(0);
        var stamp=(Button)VisualTreeHelper.GetChild(presenter,0);
        stamp.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));Pump(205);
        Press("StampPlay");Pump(350);
        Check(CurrentItem()!=null && Motion<string>("PoseKey").StartsWith("JK-Harvest-") &&
            reaction.IsEnabled && Menu.IsOpen,"JK notebook side menu plays on the desktop");
        CloseMenu();Invoke("Resume");Pump(210);
        Check(CurrentItem()==null && File.ReadAllLines("XinTiao.Journal.log").SequenceEqual(log) &&
            Label("Amount")==pay && BondValue("Total")==points,"JK replays preserve mixed log, salary and points");

        // Exercise all eight chapters via the real award queue. Each daily
        // slot has three possible gifts from the same chapter.
        var salary=Field("_salary");
        for(int i=0;i<6;i++) salary.GetType().GetMethod("EnqueueDaily",Private).Invoke(salary,new object[]{i*9});
        salary.GetType().GetMethod("EnqueueSurprise",Private).Invoke(salary,new object[]{3});
        salary.GetType().GetMethod("EnqueueCumulative",Private).Invoke(salary,new object[]{7});
        string[] earned=File.ReadAllLines("XinTiao.Journal.log");
        Check(earned.Length==log.Count+8 && earned.Take(log.Count).SequenceEqual(log),"eight earned gifts logged once before playback");
        for(int i=0;i<8;i++)
        {
            Pump(90);
            string key="JK-Harvest-"+scenes[i];
            Check(Motion<string>("PoseKey")==key && CurrentItem()!=null && Label("RewardName").Contains(CurrentItem()) &&
                reaction.IsEnabled && reaction.Interval.TotalSeconds==(i==7?6:4) && !Part<ScaleTransform>("Breath").HasAnimatedProperties,
                "queued JK reward "+key);
            if(i==0)
            {
                Tap();Check(Motion<string>("PoseKey")==key,"tap does not interrupt an earned JK item");
            }
            if(i==0 || i==2 || i==6 || i==7) { Pump(1570);Capture("campus-earned-"+scenes[i]); }
            Invoke("FinishReaction");
        }
        Check(CurrentItem()==null && Motion<string>("PoseKey")=="JK-Idle" &&
            File.ReadAllLines("XinTiao.Journal.log").SequenceEqual(earned) && Label("Amount")==pay,"no duplicate credit on return to idle");
        window.Close();
    }

    private static void CheckCampus()
    {
        File.WriteAllLines("XinTiao.Salary.ini",new[]{"salary=9000","working=0","today=7","total=15"});
        File.WriteAllLines("XinTiao.Journal.log",new[]{"d0:0@2"});
        File.WriteAllText("XinTiao.Bond.ini","1|"+DateTime.Today.ToString("yyyyMMdd")+"|298|0|0|0|0|4");
        Open();
        ((DispatcherTimer)Field("_clock")).Stop();
        Invoke("Resume");
        window.Top=Math.Max(SystemParameters.WorkArea.Top,SystemParameters.WorkArea.Bottom-window.Height-12);
        window.Left=SystemParameters.WorkArea.Left+12;
        Pump(80);
        double bottom=window.Top+window.ActualHeight;
        CheckDressSwitches();
        TrayOverview();
        Capture("campus-unselected");
        var slot=Part<Button>("JKDress");
        var look=(Image)slot.Template.FindName("Look",slot);
        var still=look.TranslatePoint(new Point(look.ActualWidth/2,look.ActualHeight),window);
        double stillHeight=look.ActualHeight*look.RenderTransform.Value.M22;
        Press("JKDress"); Pump(600);
        var live=Part<Grid>("Character");
        var foot=live.TranslatePoint(new Point(live.ActualWidth/2,live.ActualHeight),window);
        Check((foot-still).Length<1 && Math.Abs(stillHeight/live.ActualHeight-1.246)<.004,
            "static and live JK use the same shoe line and exclude the bun");
        Check(CanClick("Character") && CanClick("RedDress") && CanClick("WhiteDress") &&
            Selector.GetIsSelected(Part<Button>("JKDress")), "three reachable wardrobe cards");
        Capture("campus-closet");
        Click("Back"); Pump(850);
        Check((string)Field("_outfit")=="JK" && Motion<string>("PoseKey")=="JK-Idle" &&
            !Part<Viewbox>("BlinkOverlay").IsVisible && File.ReadAllLines("XinTiao.ini").Contains("outfit=JK"), "JK selected and saved");
        var tray=(System.Windows.Forms.NotifyIcon)Field("_tray");
        SaveImage("campus-tray",Portrait(tray.Icon));
        Capture("JK-Idle");
        CheckCampusGreeting();
        Check(Math.Abs(window.Top+window.ActualHeight-bottom)<1,"switching to JK keeps the desktop foot anchor");
        Invoke("Pet_Enter",null,null); Pump(90);
        Capture("campus-hover");
        Check(CanClick("Balance") && CanClick("WorkButton") && CanClick("Character"),"desktop controls stay reachable in JK");
        var head=live.TranslatePoint(new Point(96,-24),window);
        var hit=window.InputHitTest(head) as DependencyObject;
        Check(hit!=null && (hit==live || live.IsAncestorOf(hit)),"bun remains part of the draggable character");
        Invoke("Pet_Leave",null,null);
        Click("OutfitAction"); Pump(1800);
        Check(Motion<string>("PoseKey")=="JK-Work" && Label("Status")=="休息中","notes shortcut does not start pay");
        Capture("JK-Work");
        Invoke("Resume");
        CheckCampusIdle();
        DrawIdle();
        string last="";
        for(int round=0;round<3;round++)
        {
            var seen=new System.Collections.Generic.HashSet<string>();
            foreach(string name in TapNames("JK"))
            {
                Tap();
                string key=Motion<string>("PoseKey");
                Check(PlayingTap() && key!=last && seen.Add(key),"campus tap "+key);
                if(round==0 && seen.Count==1)
                    Check(!(bool)Field("_playingIdle") && !((DispatcherTimer)Field("_idle")).IsEnabled,
                        "a normal tap interrupts a JK idle clip");
                last=key;
                if(round>0 || Field("_interaction")!=null) continue;
                int recess=Array.IndexOf(RecessNames,key.Substring(3));
                if(recess>=0)CheckRecess(recess);
                else Check(((DispatcherTimer)Field("_reaction")).Interval.TotalMilliseconds==2400,"approved tap duration");
                if(key=="JK-Heart")
                {
                    Check(EyeInk(.85)*2<EyeInk(1.55) && Label("Words").Length>0 &&
                        Part<Canvas>("Sparkles").Children.Count==0,"JK heart smiles, reopens and uses only its own trail");
                    SaveImage("JK-Smile",CampusFrame(.85));
                }
                Pump(860); var frame=TapFrame(); Capture(key); Pump(185);
                Check(!frame.SequenceEqual(TapFrame()) && !Part<Viewbox>("BlinkOverlay").IsVisible,
                    "animated decorations, no old eyelids "+key);
            }
        }
        CampusGallery();
        CheckPointer("JK");
        CheckCampusInteractions();
        ActivateItem(Part<MenuItem>("ClosetMenu"));
        foreach(string outfit in new[]{"Red","White","JK"})
        {
            Press("Pocket"+outfit);
            CheckTrayOutfit(outfit);
        }
        Pump(230);
        Check(Menu.IsOpen && Selector.GetIsSelected(Part<Button>("PocketJK")) &&
            (string)Part<MenuItem>("OutfitAction").Header=="记笔记" && Motion<string>("PoseKey")=="JK-Idle" &&
            !Motion<bool>("Transitioning"),"quick wardrobe selection keeps the parent open");
        Check(Part<MenuItem>("OutfitAction").Icon==window.FindResource("CampusNotebook"),"JK uses the notebook icon");
        MenuSnapshot("campus-menu",Menu);
        ActivateItem(Part<MenuItem>("PayMenu"));
        var purse=Part<Image>("SidePayPortrait").Source as BitmapImage;
        Check(Part<Image>("SidePayPortrait").IsVisible && purse!=null &&
            purse.UriSource.OriginalString.EndsWith("/JK-Purse.png"),"JK purse on off-duty quick pay");
        MenuSnapshot("campus-quick-pay",Menu);
        CloseMenu();
        CheckCampusDaily();
        CheckCampusBond();
        Click("Journal"); Pump(150); SelectCard(0);
        var portrait=Part<Image>("BookPortrait");
        var unlocked=portrait.Source;
        Capture("campus-found");
        SelectCard(1);
        Check(portrait.Height==62 && portrait.Source!=unlocked && (string)portrait.Tag=="JK",
            "JK found and missing illustrations differ");
        Capture("campus-search");
        SelectCard(0); Press("AlbumReplay"); Pump(760);
        Check(AlbumPose()=="JK-Harvest-Tray" && File.ReadAllLines("XinTiao.Journal.log").SequenceEqual(new[]{"d0:0@2"}),"JK album replay without new entry");
        Check(Part<FrameworkElement>("AlbumSprite").ActualHeight==226 &&
            Part<Border>("AlbumCount").ActualWidth<=70,"album keeps the common height and a clear space for the bun");
        Capture("campus-replay");
        Press("AlbumClose"); Pump(120);
        Check(Math.Abs(window.Top+window.ActualHeight-bottom)<1,"JK position survives the album round trip");
        Click("Pay"); Pump(130);
        Check(Part<Image>("PayPortrait").Source==purse,"JK purse on off-duty pay panel");
        Capture("campus-purse"); Click("Settings"); Click("Back");
        Click("Work");Invoke("Resume");
        Check(Motion<string>("PoseKey")=="JK-Work","on-shift desk pose");
        DrawIdle(); DrawIdle();
        Check(Motion<string>("PoseKey")=="JK-Work" && Label("Status")=="上班中","campus break returns to desk");
        Click("Companion"); Preview(0); WaitForTapEnd();
        Check(Motion<string>("PoseKey")=="JK-Work" && Label("Status")=="上班中","JK daily returns to desk on shift");
        var now=(TimeSpan)typeof(MainWindow).GetMethod("AwakeNow",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);
        var reminders=new[]{"EyeRest","Water","Stretch"};
        for(int i=0;i<reminders.Length;i++)
        {
            var elapsed=TimeSpan.FromMinutes(30+15*i);
            DrawIdle();
            Invoke("TryDaily",DateTime.Today.AddHours(14)+elapsed,now+elapsed);
            Check(Motion<string>("PoseKey")=="JK-Daily-"+reminders[i] && Label("Status")=="上班中" && !(bool)Field("_playingIdle"),
                "scheduled JK reminder on shift "+reminders[i]);
            Tap();
            string response=i==0?"KiteReply":i==1?"Heart":"WalkReply";
            Check(Motion<string>("PoseKey")=="JK-"+response && Field("_daily").ToString()=="None",
                "scheduled JK tap reply "+response);
            if(i==2)WaitForTapEnd(); else Invoke("Resume");
        }
        Check(Motion<string>("PoseKey")=="JK-Work","JK reply returns to work");
        TapUntil("Badminton"); WaitForTapEnd();
        Check(Motion<string>("PoseKey")=="JK-Work" && Label("Status")=="上班中","return to notes after a tap");
        DrawIdle();Invoke("DragCharacter");
        Check(Motion<string>("PoseKey")=="JK-Work" && !(bool)Field("_playingIdle"),"drag cancels a break");
        window.Close();
        Open(); Invoke("Resume");Pump(240);
        Check((string)Field("_outfit")=="JK" && Motion<string>("PoseKey")=="JK-Work","reopen in JK on shift");
        CheckTrayOutfit("JK");
        Click("Closet");Press("RedDress");Click("Back");
        Pump(130);
        Check(Math.Abs(window.Top+window.ActualHeight-bottom)<1,"desktop position survives restart and return to red");
        Check(Motion<string>("PoseKey")=="Red-Work","return to original outfit");
        Check(Part<ScaleTransform>("Breath").HasAnimatedProperties,"breathing resumes when switching back from JK");
        window.Close();
    }

    [STAThread]
    public static int Main()
    {
        try
        {
            if (!File.Exists("isolated-tests.flag") || File.Exists("XinTiao.Salary.ini")) throw new Exception("Use a new isolated test directory.");
            var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            if (Environment.GetCommandLineArgs().Contains("--campus"))
            {
                CheckCampus();
                CheckCampusHarvest();
                app.Shutdown();
                return 0;
            }
            if (Environment.GetCommandLineArgs().Contains("--bond"))
            {
                CheckBond();
                app.Shutdown();
                return 0;
            }
            if (Environment.GetCommandLineArgs().Contains("--garden"))
            {
                CheckGarden();
                app.Shutdown();
                return 0;
            }
            if (Environment.GetCommandLineArgs().Contains("--interaction"))
            {
                CheckInteractions();
                app.Shutdown();
                return 0;
            }
            if (Environment.GetCommandLineArgs().Contains("--menu"))
            {
                CheckMenus();
                CheckResetCard(false);
                CheckResetCard(true);
                app.Shutdown();
                return 0;
            }
            if (Environment.GetCommandLineArgs().Contains("--idle"))
            {
                CheckIdle();
                app.Shutdown();
                return 0;
            }
            if (Environment.GetCommandLineArgs().Contains("--album"))
            {
                CheckAlbum();
                CheckGifts();
                CheckCampusHarvest();
                app.Shutdown();
                return 0;
            }
            File.WriteAllLines("XinTiao.Journal.log", new[]{"d5:0","d2:0","s1","d7:0","c0","d5:0","s3","d3:2"});
            Open();
            Capture("greeting");
            var firstPose = Motion<string>("PoseKey");
            Check((firstPose=="Red-Greet" || firstPose=="Red-Daily-Morning" || firstPose=="Red-Daily-Evening") &&
                Motion<bool>("Running"), "animated greeting");
            Invoke("Resume");
            Check(Motion<bool>("Transitioning"), "blend between greeting and idle");
            Pump(370);
            Check(Motion<string>("PoseKey") == "Red-Idle" && !Motion<bool>("Transitioning") && Part<Border>("Settings").Visibility == Visibility.Collapsed, "loads without salary");
            Invoke("Pet_Enter", null, null);
            Pump(40);
            Capture("idle");
            Press("Balance");
            Capture("pay-new");
            Press("PayWork");
            Check(Part<Border>("Settings").IsVisible && Label("Status") == "休息中", "configure before first shift from pay panel");
            Click("Back");
            Invoke("Pet_Enter", null, null);
            object motion = Field("_motion");
            motion.GetType().GetMethod("OnBlink",Private).Invoke(motion,new object[]{null,null});
            Capture("blink");
            Check(Part<Viewbox>("BlinkOverlay").Visibility == Visibility.Visible, "blink overlay");
            Pump(200);
            Check(Part<Viewbox>("BlinkOverlay").Visibility == Visibility.Collapsed, "eyes reopen");
            CheckTaps("Red");
            CheckDressSwitches();
            Pump(180);
            Capture("closet");
            Check((string)Field("_outfit") == "White" && Motion<string>("PoseKey") == "White-Idle" && !Motion<bool>("Transitioning"), "rapid outfit changes");
            Click("Back");
            Click("Wave");
            Pump(600);
            Check(Motion<string>("PoseKey") == "White-Greet", "wave in white outfit");
            Capture("wave-white");
            Click("OutfitAction");
            Pump(1300);
            Check(Motion<string>("PoseKey") == "White-Work" && Part<TextBlock>("WorkLabel").Text == "开始上班", "read without starting salary");
            Capture("page-turn");
            Invoke("Resume");
            Pump(400);
            var gesture = typeof(MainWindow).GetMethod("IsDrag",BindingFlags.Static|BindingFlags.NonPublic);
            Check(!(bool)gesture.Invoke(null, new object[]{new Vector(0,0)}) && (bool)gesture.Invoke(null,new object[]{new Vector(60,50)}), "drag threshold");
            motion.GetType().GetMethod("PickUp",Private).Invoke(motion,null);
            Pump(160);
            Check(Part<TranslateTransform>("Lift").Y < -5, "drag animation");
            motion.GetType().GetMethod("Land",Private).Invoke(motion,null);
            Pump(460);
            Check(Part<TranslateTransform>("Lift").Y == 0, "landing");
            CheckTaps("White");
            Click("Journal");
            Check(!Motion<bool>("Running"), "animation paused behind panel");
            Capture("journal");
            Press("LegacyToggle");
            Check(Label("CollectionSize") == "8 件 · 7 种", "journal groups legacy items");
            Click("Settings");
            Capture("settings");
            Part<TextBox>("SalaryBox").Text = "626400";
            Click("Save");
            ReachFirstGift();
            Pump(2600);
            Check(Part<TextBlock>("WorkLabel").Text == "下班", "salary starts");
            Capture("earning");
            Check(Part<ContentControl>("Gift").Content != null, "automatic reward");
            Check(CurrentItem()!=null && Label("RewardName").Contains(CurrentItem()), "automatic reaction matches awarded item");
            string awarded = CurrentItem();
            Tap();
            Check(CurrentItem() == awarded, "a tap cannot interrupt an earned reward");
            Invoke("TryDaily",DateTime.Today.AddDays(1).AddHours(8),TimeSpan.FromDays(500));
            Check(CurrentItem()!=null && Field("_daily").ToString()=="None","scheduled reminders wait for an earned reward");
            // Isolate the wardrobe assertion from unrelated timer work.
            ((DispatcherTimer)Field("_clock")).Stop();
            Click("Closet");
            Click("Back");
            Pump(380);
            Capture("reading");
            Check(Motion<string>("PoseKey") == "White-Work", "reading after closet");
            Tap();
            WaitForTapEnd();
            Check(Motion<string>("PoseKey") == "White-Work" && Label("Status") == "上班中", "return to work after tap");
            ((DispatcherTimer)Field("_clock")).Start();
            Click("Work");
            Check(Part<TextBlock>("WorkLabel").Text == "开始上班", "salary stops");
            Click("Hide");
            Check(!window.IsVisible && !Motion<bool>("Running"),"hide to tray stops rendering");
            Invoke("RevealExisting");
            Check(window.IsVisible && Motion<bool>("Running"),"relaunch restores the hidden pet");
            Click("Hide");
            Invoke("ShowFromTray");
            Check(window.IsVisible && Motion<bool>("Running"),"return from tray restores rendering");
            window.Close();
            Open();
            Check((string)Field("_outfit") == "White", "restore outfit");
            Invoke("Resume");
            Pump(360);
            Invoke("Pet_Enter", null, null);
            Capture("white-idle");
            window.Close();
            using (var sheet = preview.RenderOpen())
            {
                sheet.DrawRectangle(new SolidColorBrush(Color.FromRgb(255, 239, 223)), null, new Rect(0, 0, 688, 776));
                CheckPanels(sheet);
            }
            var overview = new RenderTargetBitmap(1376, 1552, 192, 192, PixelFormats.Pbgra32);
            overview.Render(preview);
            SaveImage("panels", overview);
            CheckCompanion();
            CheckGifts();
            CheckAlbum();
            CheckIdle();
            CheckInteractions();
            CheckBond();
            CheckCampusHarvest();
            app.Shutdown();
            return 0;
        }
        catch (Exception error)
        {
            Console.WriteLine(error);
            if (window != null && window.IsVisible) window.Close();
            return 1;
        }
    }
}
