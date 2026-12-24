using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Globalization;
using XinTiao;

internal static class RewardChecks
{
    private static readonly Dictionary<string, RewardAct> Actions = new Dictionary<string, RewardAct>();
    private static readonly LayeredPose[] Idle = new LayeredPose[2];
    private static readonly Dictionary<string, LayeredPose> Figures = new Dictionary<string, LayeredPose>();
    private static readonly Brush Paper = new SolidColorBrush(Color.FromRgb(253,235,217));
    private static readonly string[] Demo = { "爱心吐司","分你一朵烟花","听一首老歌","晚霞瓶","萤火小夜灯","夜班小列车",
        "靠窗的两张车票","初雪那晚的小屋","下次也坐靠窗吧" };
    private static readonly HashSet<string> LongGifts=new HashSet<string>();
    private const int Frames=310;
    private const int W = 708, H = 308;

    private static LayeredPose Figure(RewardAct act, int dress)
    {
        string key = (dress == 0 ? "Red-" : "White-") + act.Stance;
        if (!Figures.ContainsKey(key)) Figures.Add(key, PoseArt.Create(key,TapAct.For(act.Stance)));
        return Figures[key];
    }
    private static RewardAct Act(string name)
    {
        if (!Actions.ContainsKey(name)) Actions[name] = new RewardAct(name,4,false);
        return Actions[name];
    }
    private static void Draw(DrawingContext dc, string name, int dress, double t, int x, int y, double height)
    {
        var act = Act(name);
        int duration=LongGifts.Contains(name)?6:4;
        var pose = Figure(act,dress);
        dc.PushTransform(new TranslateTransform(x-108,y-height));
        var size = new Size(216,height);
        if (t < 0) PetFigure.Draw(dc,size,Idle[dress],null,t,0,0,0,0);
        else if (t < duration) PetFigure.Draw(dc,size,pose,t<.32 ? Idle[dress] : null,t,t,0,0,0,act);
        else PetFigure.Draw(dc,size,Idle[dress],t<duration+.32 ? pose : null,t,t-duration,t,0,0,null,act);
        dc.Pop();
    }
    private static BitmapSource Render(int width, int height, Action<DrawingContext> draw)
    {
        var v = new DrawingVisual();
        RenderOptions.SetBitmapScalingMode(v,BitmapScalingMode.HighQuality);
        using(var dc=v.RenderOpen())
        {
            dc.DrawRectangle(Paper,null,new Rect(0,0,width,height));
            draw(dc);
        }
        var b=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);
        b.Render(v);
        return b;
    }
    private static void Save(string name, BitmapSource b)
    {
        var png = new PngBitmapEncoder();
        png.Frames.Add(BitmapFrame.Create(b));
        using(var f=File.Create(name+".png")) png.Save(f);
    }
    private static BitmapSource Frame(int frame)
    {
        return Render(W,H,dc=>{
            int f=(frame+32)%Frames;
            int set=Math.Min(2,f/90);
            for(int i=0;i<3;i++)
            {
                double t=(f-set*90)*.05-.20;
                int x=118+i*236;
                dc.DrawEllipse(new RadialGradientBrush(Color.FromArgb(39,132,72,36),Color.FromArgb(0,132,72,36)),null,new Point(x,282),73,9);
                Draw(dc,Demo[3*set+i],(i+set)%2,t,x,282,256);
            }
        });
    }
    private static void Export(string folder)
    {
        var colors=new List<Color>{Colors.Magenta,Color.FromRgb(253,235,217)};
        var sample=Render(W,H*3,dc=>{
            dc.DrawImage(Frame(0),new Rect(0,0,W,H));
            dc.DrawImage(Frame(90),new Rect(0,H,W,H));
            dc.DrawImage(Frame(180),new Rect(0,H*2,W,H));
        });
        colors.AddRange(new BitmapPalette(sample,254).Colors);
        var palette=new BitmapPalette(colors);
        using(var file=File.Create(Path.Combine(folder,"rewards.gif")))
        {
            var last=new byte[W*H];
            for(int i=0;i<Frames;i++) AnimationPreview.WriteFrame(file,i,palette,last,Frame(i));
            file.WriteByte(0x3b);
        }
    }
    private static void Check(bool ok, string message)
    {
        if(!ok) throw new Exception(message);
        Console.WriteLine("PASS "+message);
    }

    private static byte[] Sample(RewardAct act, double age, bool effect = true)
    {
        // Freeze the underlying pose so breathing or cloth motion alone cannot
        // make a stationary reward look animated in the comparison.
        var b=Render(180,228,dc=>PetFigure.Draw(dc,new Size(180,228),Figure(act,0),null,0,age,0,0,0,effect ? act : null));
        var pixels=new byte[180*228*4];
        b.CopyPixels(pixels,180*4,0);
        return pixels;
    }

    private static void CheckGifts(string folder,string temp)
    {
        var rows=File.ReadAllLines(@"Tests\Fixtures\Gifts.csv").Skip(1).Select(s=>s.Split(',')).ToArray();
        File.WriteAllLines(Path.Combine(temp,"XinTiao.Journal.log"),rows.Select(r=>r[3]+"@2"));
        var entries=new SalarySession(temp).Journal.ToArray();
        Check(entries.Length==79 && entries.Select(e=>e.Item.Name).SequenceEqual(rows.Select(r=>r[5])),"79 slots match approved art catalogue");
        var masks=new HashSet<string>();
        var poses=new HashSet<string>();
        for(int i=0;i<entries.Length;i++)
        {
            var entry=entries[i];
            string name=entry.Item.Name;
            var art=GiftBook.Find(name);
            if(art.Art!=rows[i][0] || art.Dialogue!=rows[i][6]) throw new Exception("Catalogue mismatch "+name);
            var act=new RewardAct(name,entry.Cumulative?6:4,entry.Line[0]!='d');
            if (entry.Cumulative) LongGifts.Add(name);
            Actions.Add(name,act);
            var icon=RewardIcon.Get(name);
            var sprite=PoseArt.Load(art.Art,"Gifts");
            int w=sprite.PixelWidth;
            var bytes=new byte[w*w*4];
            sprite.CopyPixels(bytes,w*4,0);
            if(!icon.IsFrozen || w!=sprite.PixelHeight || w<220 ||
                Enumerable.Range(0,w).Any(x=>bytes[x*4+3]!=0 || bytes[(w*(w-1)+x)*4+3]!=0 ||
                    bytes[x*w*4+3]!=0 || bytes[(x*w+w-1)*4+3]!=0)) throw new Exception("Invalid transparent edge: "+name);
            var b=Render(55,55,dc=>dc.DrawImage(icon,new Rect(0,0,55,55)));
            var data=new byte[55*55*4];
            b.CopyPixels(data,55*4,0);
            masks.Add(Convert.ToBase64String(data));
            double end=entry.Cumulative?6:4;
            if(!act.Motion(.58).IsIdentity || !act.Motion(end-.7).IsIdentity || Sample(act,.86).SequenceEqual(Sample(act,1.83)) ||
                Sample(act,end-1).SequenceEqual(Sample(act,end-1,false)) || !Sample(act,end).SequenceEqual(Sample(act,end,false)))
                throw new Exception("Check gift motion: "+name);
        }
        Check(masks.Count==79,"79 distinct transparent PNGs from packaged resources");
        Check(entries.Select(e=>Act(e.Item.Name).Line).Distinct().Count()==79,"all 79 printed lines and effects match; no joint motion or residue");
        var dark=Render(1170,1170,dc=>{
            dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(45,48,69)),null,new Rect(0,0,1170,1170));
            for(int i=0;i<entries.Length;i++)
                dc.DrawImage(RewardIcon.Get(entries[i].Item.Name),new Rect(i%9*130+7,i/9*130+7,116,116));
        });
        Save(Path.Combine(folder,"gift-art"),dark);
        foreach(int dress in new[]{0,1})
        {
            var grid=Render(1458,1872,dc=>{
                for(int i=0;i<entries.Length;i++)
                    Draw(dc,entries[i].Item.Name,dress,1.46,81+i%9*162,201+i/9*208,193);
            });
            Save(Path.Combine(folder,"gifts"+dress),grid);
            for(int i=0;i<entries.Length;i++)
            {
                var pixels=new byte[156*166*4];
                grid.CopyPixels(new Int32Rect(i%9*162+3,i/9*208+4,156,166),pixels,156*4,0);
                poses.Add(Convert.ToBase64String(pixels));
            }
        }
        Check(poses.Count==158,"158 distinct new gift and outfit combinations");
    }

    [STAThread]
    public static void Main(string[] args)
    {
        try { Run(args); }
        catch(Exception ex)
        {
            while(ex!=null) { Console.WriteLine(ex.GetType().Name + " " + ex.Message); ex=ex.InnerException; }
            Environment.ExitCode = 1;
        }
    }
    private static void Run(string[] args)
    {
        string folder=AppDomain.CurrentDomain.BaseDirectory;
        new Application();
        for(int i=0;i<2;i++)
        {
            string key=(i==0?"Red":"White")+"-Idle";
            Idle[i]=PoseArt.Create(key,null);
        }
        var codes = new List<string>();
        for(int d=0;d<18;d++) for(int k=0;k<3;k++) codes.Add("d"+d+":"+k);
        for(int c=0;c<9;c++) codes.Add("c"+c);
        for(int s=0;s<16;s++) codes.Add("s"+s);
        string temp=Directory.CreateDirectory(Path.Combine(folder,Guid.NewGuid().ToString("N"))).FullName;
        File.WriteAllLines(Path.Combine(temp,"XinTiao.Journal.log"),codes);
        var names=new SalarySession(temp).Journal.Select(j=>j.Item.Name).Distinct().ToArray();
        Check(names.Length==64,"all 64 distinct reward items from storage");
        var icons=new HashSet<string>();
        foreach(string name in names)
        {
            ImageSource icon;
            try { icon=RewardIcon.Get(name); }
            catch(Exception error) { throw new Exception(name,error); }
            var image=Render(64,64,dc=>dc.DrawImage(icon,new Rect(0,0,64,64)));
            var bytes=new byte[64*64*4];
            image.CopyPixels(bytes,256,0);
            icons.Add(Convert.ToBase64String(bytes));
        }
        Check(icons.Count==64 && names.All(n=>RewardIcon.Get(n).IsFrozen),"64 distinct frozen reward stickers");
        Check(names.Select(n=>Act(n).Line).Distinct().Count()==64,"individual lines for all rewards");
        Check(names.Select(n=>Act(n).Kind).Distinct().Count()==14,"14 item reactions");
        var grid=Render(960,976,dc=>{
            for(int i=0;i<names.Length;i++)
            {
                int x=i%8*120,y=i/8*122;
                dc.DrawImage(RewardIcon.Get(names[i]),new Rect(x+20,y+8,80,80));
                var text = new FormattedText(names[i],CultureInfo.CurrentCulture,FlowDirection.LeftToRight,
                    new Typeface("Microsoft YaHei UI"),16,Brushes.SaddleBrown,1.0);
                dc.DrawText(text,new Point(x+60-text.Width/2,y+90));
            }
        });
        Save(Path.Combine(folder,"stickers"),grid);
        var poses = new HashSet<string>();
        foreach(int outfit in new[]{0,1})
        {
            var all=Render(1296,1664,dc=>{
                for(int i=0;i<names.Length;i++)
                    Draw(dc,names[i],outfit,1.82,81+i%8*162,201+i/8*208,193);
            });
            Save(Path.Combine(folder,"actions"+outfit),all);
            for(int i=0;i<names.Length;i++)
            {
                var area=new Int32Rect(i%8*162+13,i/8*208+21,136,130);
                var pixels=new byte[area.Width*area.Height*4];
                all.CopyPixels(area,pixels,area.Width*4,0);
                poses.Add(Convert.ToBase64String(pixels));
            }
        }
        Check(poses.Count==128,"128 visually distinct combinations in both dresses");
        var kinds=names.Select(Act).GroupBy(a=>a.Kind).Select(g=>g.First()).ToArray();
        Check(kinds.All(a=>!Sample(a,.85).SequenceEqual(Sample(a,1.85))),"all 14 reactions animate after the initial bounce");
        Check(kinds.All(a=>Sample(a,4).SequenceEqual(Sample(a,4,false))),"no visual residue after putting gifts away");
        Check(Figures.Count==8 && Figures.Values.All(f=>f.WholeDrawing),"four intact drawings in both outfits");
        Check(kinds.All(a=>Enumerable.Range(57,344).All(i=>a.Motion(i/100.0).IsIdentity)),"no body motion after the first 570 ms");
        var special = new RewardAct("钻戒",6,true);
        Check(!Sample(special,5).SequenceEqual(Sample(special,5,false)) && Sample(special,6).SequenceEqual(Sample(special,6,false)),
            "cumulative gift stays visible for the extended hold then clears");
        CheckGifts(folder,temp);
        if(args.Length>0)
        {
            foreach(int frame in new[]{0,23,60,90,125,150,180,230}) Save(Path.Combine(folder,"shot"+frame),Frame(frame));
            foreach(string n in Demo)
                Save(Path.Combine(folder,n),Render(430,530,dc=>Draw(dc,n,Array.IndexOf(Demo,n)%2,1.87,215,512,496)));
            if(args[0]=="gif") Export(folder);
        }
    }
}
