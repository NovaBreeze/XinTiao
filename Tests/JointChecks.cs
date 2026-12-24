using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using XinTiao;

internal static class JointChecks
{
    private static void Check(bool ok, string label)
    {
        if (!ok) throw new Exception(label);
        Console.WriteLine("PASS "+label);
    }

    private static int[] Pixels(BitmapSource image)
    {
        var data = new int[image.PixelWidth * image.PixelHeight];
        image.CopyPixels(data,image.PixelWidth*4,0);
        return data;
    }

    private static int[] Render(CompanionAct act, double time, bool effects)
    {
        return Render(act.Figure,act,time,effects);
    }

    private static int[] Render(LayeredPose pose, IPoseEffect act, double time, bool effects)
    {
        bool campus=pose.Bounds==CampusArt.Frame;
        var visual = new DrawingVisual();
        using(var dc=visual.RenderOpen())
        {
            if(campus) dc.PushTransform(new TranslateTransform(414,0));
            pose.Paint(dc,time,time,2,1);
            if (effects) act.Paint(dc,time);
            if(campus) dc.Pop();
        }
        var bmp = new RenderTargetBitmap(campus?828:512,campus?958:512,96,96,PixelFormats.Pbgra32);
        bmp.Render(visual);
        return Pixels(bmp);
    }

    // No articulating elbow, hand or ankle can drift from the cel. Check
    // the whole render path as well as the sub-frame entry transform.
    private static void Inspect(CompanionAct act)
    {
        var pose = act.Figure;
        var length = CompanionAct.Duration(act.Action)*.001;
        bool campus=pose.Key.StartsWith("JK-");
        int w=pose.Art.PixelWidth,h=pose.Art.PixelHeight;
        Check(pose.WholeDrawing && !pose.Reading &&
            (campus ? act is CampusAct.Daily && pose.Bounds==CampusArt.Frame && CampusArt.Placement(pose.Art).Bottom==912 && w%2==0 : w==512 && h==512),
            pose.Key+" uses one intact illustration");
        var source=Pixels(pose.Art);
        Check(source.Count(c=>(uint)c>>24==255)>64000 && source.Count(c=>(uint)c>>24==0)>64000 &&
            source.Take(w).All(c=>(uint)c>>24<10) && source.Skip((h-1)*w).All(c=>(uint)c>>24<10),
            pose.Key+" transparent outside and complete sticker");
        for (int i=0; i<=length*120; i++)
        {
            double t=i/120.0;
            Matrix m=act.Motion(t);
            if(campus && (m.M11!=1 || m.M22!=1 || m.M12!=0 || m.M21!=0 || m.OffsetX!=0 ||
                m.OffsetY>0 || m.OffsetY < -2.91)) throw new Exception(pose.Key+" must only lift the complete cel");
            if ((t>=.57 || act.Action==DailyAction.Nap) && !m.IsIdentity) throw new Exception(pose.Key+" lingering body motion");
            if (Math.Abs(m.M11-m.M22)>1e-6 || Math.Abs(m.M12+m.M21)>1e-6 || Math.Abs(m.Determinant-1)>.022)
                throw new Exception(pose.Key+" distorted proportions");
        }
        var still=Render(act,0,false);
        Check(still.SequenceEqual(Render(act,length-.5,false)) && still.SequenceEqual(Render(act,0,true)) &&
            still.SequenceEqual(Render(act,length,true)),pose.Key+" unaltered base, clean entrance and exit");
        int stride=campus?828:512;
        int x=(int)pose.EyeLine.X+(campus?414:0), y=(int)pose.EyeLine.Y;
        if(campus)
        {
            int top=Array.FindIndex(still,c=>c<0)/stride, bottom=Array.FindLastIndex(still,c=>c<0)/stride;
            // Verify the bun is intact separately from the natural-crown height.
            int expectedTop=act.Action==DailyAction.Nap ? 165 : act.Action==DailyAction.Evening ? 75 : 66;
            Check(Math.Abs(bottom-895)<=3 && Math.Abs(top-expectedTop)<=6,
                pose.Key+" matches the approved height and floor");
        }
        var previous = still;
        int moving=0;
        for(double t=.62;t<length-.26;t+=.31)
        {
            var frame=Render(act,t,true);
            // Check both eyes and the bridge of the nose against the source cel.
            for(int row=y-28;row<y+28;row++)
                for(int col=x-70;col<x+70;col++)
                    if(frame[row*stride+col]!=still[row*stride+col]) throw new Exception(pose.Key+" effects over eyes at "+t);
            if(!frame.SequenceEqual(previous)) moving++;
            previous=frame;
        }
        Check(moving>7,pose.Key+" moving accents and protected eyes");
    }

    private static void CheckCampusIdle()
    {
        var deck=CampusAct.IdleChoices();
        Check(deck.Length==8,"JK has two original and six new idle clips");
        foreach(var clip in deck.Skip(2))
        {
            var pose=clip.Figure;
            var name=pose.Key;
            double length=clip.Duration*.001;
            Check(pose.WholeDrawing && pose.Bounds==CampusArt.Frame && !pose.Reading,
                name+" uses a complete illustration");
            for(int i=0;i<=length*120;i++)
            {
                var m=clip.Motion(i/120.0);
                if(m.M11!=1 || m.M22!=1 || m.M12!=0 || m.M21!=0 || m.OffsetX!=0 ||
                    m.OffsetY>0 || m.OffsetY < -2.251)
                    throw new Exception(name+" changed proportions");
            }
            const int stride=828;
            var still=Render(pose,clip,0,false);
            int top=Array.FindIndex(still,c=>c<0)/stride, bottom=Array.FindLastIndex(still,c=>c<0)/stride;
            int expected=name=="JK-Idle-Globe" ? 168 : name=="JK-Idle-Console" ? 76 :
                         name=="JK-Idle-Fan" ? 60 : name=="JK-Idle-Pencil" ? 64 : 70;
            Check(Math.Abs(top-expected)<=4 && Math.Abs(bottom-895)<=3,name+" height and shoe line");
            int x=414+(int)pose.EyeLine.X,y=(int)pose.EyeLine.Y;
            // The seated globe is cradled just above the lap. Both shoes
            // extend to the right instead of directly below the torso.
            bool floorSeat=name=="JK-Idle-Globe";
            int hem=floorSeat?810:741,right=floorSeat?630:564;
            int moving=0;
            var previous=still;
            for(double t=.24;t<length;t+=.27)
            {
                // Compare in local coordinates so the whole-cel lift cancels out.
                var frame=Render(pose,clip,t,true);
                for(int row=y-27;row<y+27;row++)
                    for(int col=x-82;col<x+82;col++)
                        if(frame[row*stride+col]!=still[row*stride+col]) throw new Exception(name+" over eyes at "+t);
                for(int row=hem;row<898;row++)
                    for(int col=264;col<right;col++)
                    {
                        int p=row*stride+col;
                        if(still[p]<0 && frame[p]!=still[p]) throw new Exception(name+" altered foot or leg at "+t);
                    }
                if(!frame.SequenceEqual(previous)) moving++;
                previous=frame;
            }
            Check(moving>=10 && clip.Motion(0).IsIdentity && clip.Motion(length).IsIdentity,
                name+" moving props, intact eyes and legs, no distortion");
        }
    }

    [STAThread]
    public static void Main()
    {
        new Application();
        try { CheckDrawings(); }
        catch (Exception ex)
        {
            for (; ex != null; ex=ex.InnerException) Console.WriteLine(ex.GetType().Name+" "+ex.Message);
            Environment.ExitCode=1;
        }
    }

    private static void CheckDrawings()
    {
        var poses = new HashSet<string>();
        foreach(string outfit in new[]{"Red","White","JK"})
            foreach(DailyAction kind in Enum.GetValues(typeof(DailyAction)))
            {
                if(kind==DailyAction.None) continue;
                var act = CompanionAct.For(outfit,kind);
                Inspect(act);
                using (var hash = System.Security.Cryptography.SHA256.Create())
                {
                    var pixels=Pixels(act.Figure.Art);
                    var bytes=new byte[pixels.Length*4];
                    Buffer.BlockCopy(pixels,0,bytes,0,bytes.Length);
                    poses.Add(Convert.ToBase64String(hash.ComputeHash(bytes)));
                }
            }
        Check(poses.Count==18,"six different daily actions in three outfits");
        CheckCampusIdle();
    }
}
