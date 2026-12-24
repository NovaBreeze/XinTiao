using System;
using System.IO;
using XinTiao;

internal static class BondChecks
{
    private static void Check(bool test,string name)
    {
        if (!test) throw new Exception(name);
        Console.WriteLine("PASS "+name);
    }

    private sealed class Ticket : Random
    {
        private readonly int _roll, _choice;
        internal Ticket(int roll,int choice=0) { _roll=roll; _choice=choice; }
        public override int Next(int maxValue)
        {
            int n=maxValue==100 ? _roll : _choice;
            if (n<0 || n>=maxValue) throw new Exception("invalid ticket count");
            return n;
        }
    }

    private static void CheckIdleSchedule()
    {
        var half=TimeSpan.FromMinutes(30);
        var schedule=new BondIdleSchedule();
        Check(!schedule.Advance(TimeSpan.FromMinutes(29)),"no early opportunity");
        var restored=new BondIdleSchedule();
        restored.Restore(new[]{schedule.Preference()});
        Check(restored.Advance(TimeSpan.FromMinutes(1)),"half-hour opportunity survives restart");
        Check(!restored.Advance(TimeSpan.FromMinutes(29)) && restored.Advance(TimeSpan.FromMinutes(1)),
            "skipped busy slot consumed without retry");
        Check(restored.Draw(4,false,8,new Ticket(20))==-1 && restored.Advance(half),
            "a miss waits 30 minutes, not the full cooldown");
        Check(restored.Draw(4,false,8,new Ticket(0))==0,"first red scene");
        schedule.Restore(new[]{restored.Preference()});
        Check(!schedule.Advance(half) && !schedule.Advance(half-TimeSpan.FromTicks(1)) &&
            schedule.Advance(TimeSpan.FromTicks(1)),"one-hour cooldown across restart");
        Check(schedule.Draw(4,false,8,new Ticket(0))==1,"last act excluded even at its preferred time");
        Check(schedule.Advance(half+half) && schedule.Draw(4,true,8,new Ticket(0))==0,
            "both outfits share cooldown but have separate draws");
        Check(schedule.Advance(half+half) && schedule.Draw(4,false,8,new Ticket(0,1))==2,
            "changing clothes preserves each outfit's last act");
        Check(schedule.Advance(half+half) && schedule.Draw(4,false,8,new Ticket(0),true)==0,
            "campus has a separate first scene");
        restored.Restore(new[]{schedule.Preference()});
        Check(!restored.Advance(half) && restored.Advance(half) &&
            restored.Draw(4,false,8,new Ticket(0),true)==1 &&
            restored.Draw(4,true,8,new Ticket(0))==1 && restored.Draw(4,false,8,new Ticket(0,2))==3,
            "shared cooldown and three last scenes survive restart");
        Check(schedule.Advance(TimeSpan.FromHours(6)) && !schedule.Advance(TimeSpan.FromSeconds(1)),
            "a late tick cannot create a burst");
        var rates=new[]{5,8,12,16,20};
        for (int rank=0;rank<rates.Length;rank++)
        {
            int hits=0;
            for (int roll=0;roll<100;roll++)
            {
                var s=new BondIdleSchedule();
                if (s.Draw(rank,false,21,new Ticket(roll))>=0) hits++;
            }
            Check(hits==rates[rank],"rank "+rank+" exact probability "+hits+"%");
        }
        int[] byHour={4,4,4,4,4,4,0,0,0,0,0,0,2,2,1,1,2,3,3,3,4,4,4,4};
        for (int rank=0;rank<rates.Length;rank++)
        for (int hour=0;hour<24;hour++)
        {
            int favorite=byHour[hour];
            int[] counts=new int[rank+1];
            int tickets=rank+1+(favorite<=rank?2:0);
            for(int i=0;i<tickets;i++)
            {
                int action=new BondIdleSchedule().Draw(rank,true,hour,new Ticket(0,i));
                counts[action]++;
            }
            for(int i=0;i<=rank;i++)
                if(counts[i]!=(i==favorite?3:1)) throw new Exception("wrong time weight at "+hour);
        }
        Check(true,"all 24 hours and five levels: time weights affect only unlocked actions");
        var random=new Random(711);
        for(int rank=0;rank<5;rank++)
        {
            var s=new BondIdleSchedule();
            int last=-1;
            for(int i=0;i<5000;i++)
            {
                int next=s.Draw(rank,false,i%24,random);
                if (next<0) continue;
                if (next>rank || (rank>0 && next==last)) throw new Exception("locked or repeated scene");
                last=next;
            }
        }
        Check(true,"no locked scene or immediate duplicate with alternatives");
    }

    public static void Main()
    {
        CheckIdleSchedule();
        var local=new DateTime(2026,12,17,9,0,0,DateTimeKind.Local);
        var b=new BondProgress();
        b.Meet(local);
        b.Meet(local);
        Check(b.Total==2 && b.Rank==0 && !b.Unread,"one meeting per local day");
        b.Accompany(TimeSpan.FromSeconds(1199));
        b=BondProgress.Parse(b.Record());
        b.Accompany(TimeSpan.FromSeconds(1));
        Check(b.Blocks==1 && b.Total==4,"split 20-minute block survives restart");
        b.Gesture(local);
        b=BondProgress.Parse(b.Record());
        b.Gesture(local.AddSeconds(59));
        Check(b.Gestures==1,"shared 60-second gesture cooldown survives restart");
        b.Gesture(local.AddSeconds(60));
        b.Complete(local,BondGame.Charge);
        b.Complete(local,BondGame.Charge);
        Check(b.Gestures==2 && b.Games==1 && b.Total==8,"each special type once");
        b.Complete(local,BondGame.Chase);
        b.Complete(local,BondGame.Bloom);
        Check(b.Total==10 && b.Rank==1 && b.Unread && !b.Has(BondGame.Bloom),"two different games and first unlock");
        b.MarkSeen();
        b=BondProgress.Parse(b.Record());
        Check(!b.Unread,"unread marker acknowledged");
        b.Accompany(TimeSpan.FromDays(2));
        for(int i=2;i<12;i++) b.Gesture(local.AddMinutes(i));
        Check(b.Total==20 && b.Minutes==80 && b.Gestures==6,"20-point day capped independently");
        b.Meet(local.AddDays(-1));
        Check(b.Today==20,"backwards date does not refresh allowances");
        b.Meet(local.AddDays(12));
        Check(b.Total==22 && b.Today==2 && b.Games==0 && b.Minutes==0,"no loss or offline credit across a break");
        b=new BondProgress();
        for(int d=0;d<30;d++)
        {
            b.Meet(local.AddDays(d));
            b.Accompany(TimeSpan.FromMinutes(80));
            int expected=d==29?4:d>=13?3:d>=4?2:1;
            if(b.Rank!=expected || b.Total!=10*(d+1))throw new Exception("rank threshold on day "+(d+1));
        }
        Check(b.Rank==4 && b.Total==300,"meeting and time alone unlock all five ranks");
        b.Meet(local.AddDays(32));
        b.Gesture(local.AddDays(32));
        Check(b.Today==0 && b.Total==300,"no further accrual above 300");
        bool rejected=false;
        try { BondProgress.Parse("1|20261217|300|0|50|0|0|0"); }
        catch (InvalidDataException) { rejected=true; }
        Check(rejected,"malformed counters rejected");
    }
}
