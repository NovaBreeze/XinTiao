using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using XinTiao;

internal static class SalaryChecks
{
    static void Check(bool ok, string message)
    {
        if (!ok) throw new InvalidOperationException(message);
        Console.WriteLine("PASS " + message);
    }

    // All tests use private clocks and fresh directories; no real balances are read.
    private sealed class Shift
    {
        public DateTime Now = new DateTime(2026, 1, 5, 9, 0, 0);
        public readonly string Folder = Directory.CreateDirectory(Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, Guid.NewGuid().ToString("N"))).FullName;
        public string Ini { get { return Path.Combine(Folder, "XinTiao.Salary.ini"); } }
        public string Log { get { return Path.Combine(Folder, "XinTiao.Journal.log"); } }
        public SalarySession S;
        public void Open()
        {
            S = new SalarySession(Folder, () => Now.Ticks, new Random(2026), () => Now);
        }
        public void Tick(double seconds)
        {
            Now = Now.AddSeconds(seconds);
            S.Tick();
        }
    }

    static void CheckClock()
    {
        var a = new Shift();
        a.Open();
        a.S.StartWorking();
        Check(!a.S.Working && a.S.Today == 0, "companion only");
        a.S.Configure(3600, 1, 1);
        double first = a.S.DailyRemaining;
        a.Tick(18.5);
        Check(a.S.Today == 18.5 && a.S.Total == 18.5 && a.S.Rate == 1, "fractional salary is unchanged");
        Check(!a.S.Journal.Any() && first >= 180 && first <= 300 && a.S.DailyRemaining == first-18.5,
              "early income no longer triggers a burst");
        a.S.StopWorking();
        a.Tick(7200);
        Check(a.S.Total == 18.5 && a.S.DailyRemaining == first-18.5, "time off does not advance either clock");
        a.S.StartWorking();
        a.Tick(first-19);
        a.S.Close();
        a.Now = a.Now.AddMinutes(30);
        a.Open();
        Check(a.S.Working && a.S.Today == first-.5 && a.S.DailyRemaining == .5 && !a.S.Journal.Any(),
              "restart resumes with the exact remaining time, excluding downtime");
        a.Tick(.5);
        Check(a.S.Today == first && a.S.Journal.Single().Line.StartsWith("d") && a.S.DailyProgress == 0 &&
              a.S.DailyRemaining == 2100, "first gift recorded once, progress restarts");
        a.Tick(120);
        a.S.Configure(7200, 1, 1);
        a.Tick(30);
        Check(a.S.DailyRemaining == 1950 && a.S.Today == first+180, "editing salary preserves paid time");
        a.Tick(7200);
        Check(a.S.Today == first+14580 && a.S.Journal.Count()==2, "a long gap accrues all pay but at most one award");
        a.S.Close(); a.Open(); a.Tick(599);
        Check(a.S.Journal.Count()==2, "cooldown survives a restart");
        double before = a.S.Total;
        a.S.Reset(false);
        a.Tick(1);
        Check(a.S.Today == 2 && a.S.Total == before+2 && a.S.Working && !a.S.Journal.Any() && a.S.Claimed(1),
              "today reset retains total and does not automatically replay cleared milestones");
        a.S.Reset(true);
        a.Open();
        Check(a.S.Today==0 && a.S.Total==0 && a.S.Working && !a.S.Journal.Any() && File.ReadAllText(a.Log)=="" &&
              !a.S.Claimed(0), "total reset also clears today, the entire journal and claims");
        a.Tick(a.S.DailyRemaining);
        Check(a.S.Journal.Count()==1, "fresh work interval earns exactly one gift");

        var night = new Shift();
        night.Now = night.Now.Date.AddHours(23).AddMinutes(54);
        night.Open(); night.S.Configure(10000, 21.75, 8);
        night.Tick(night.S.DailyRemaining);
        night.S.StopWorking();
        night.Now = night.Now.Date.AddDays(1);
        night.Open(); night.S.StartWorking();
        night.Tick(300);
        Check(night.S.Journal.Count()==1, "a late reward and a new workday still respect the ten-minute gap");
        night.Tick(night.S.DailyRemaining);
        Check(night.S.Journal.Count()==2, "the new workday still gets its first gift after cooldown");
    }

    static void CheckUpgrade()
    {
        var a = new Shift();
        File.WriteAllLines(a.Ini, new[]{"salary=3600","workdays=1","hours=1","today=15","total=108000",
            "working=1","last_start_date=2000-01-01","surprise_target=20","last_picks=d0:0,s:0"});
        File.WriteAllLines(a.Log,new[]{"d5:0","c0","s2","invalid","c1@2","d0:0@2","s0@2","s0@2"});
        string original = File.ReadAllText(a.Log);
        a.Open();
        Check(a.S.Journal.Count()==7 && !a.S.Working && a.S.Today==15 && a.S.Claimed(1) && !a.S.Claimed(0) &&
            a.S.Journal.Take(3).Select(j=>j.Item.Name).SequenceEqual(new[]{"奶茶","耳机","咖啡"}),
            "old codes and duplicate counts survive, only current souvenir IDs count");
        a.S.StartWorking();
        Check(a.S.Today==0 && a.S.Total==108000 && a.S.DailyRemaining>=180 && a.S.DailyRemaining<=300 &&
              File.ReadAllText(a.Log)==original,
              "first clock-in resets today without rewriting the mixed log");
        int last=-600, lastSouvenir=-3600, count=7;
        for(int minute=1;minute<=960;minute++)
        {
            if(minute==481)
            {
                a.S.StopWorking();
                a.Now=a.Now.Date.AddDays(1).AddHours(9);
                a.Open();
                a.S.StartWorking();
            }
            a.Tick(60);
            if (minute==42) { a.S.Close(); a.Open(); }
            int current = a.S.Journal.Count();
            if(current==count) continue;
            int at = minute*60 + (minute>480 ? 16*3600 : 0);
            if(current!=count+1 || at-last<600) throw new Exception("backfill burst");
            last=at; count=current;
            if(a.S.Journal.Last().Cumulative)
            {
                if(last-lastSouvenir<3600) throw new Exception("milestones too close");
                lastSouvenir=last;
            }
        }
        a.S.Close(); a.Open();
        var earned = a.S.Journal.Skip(7).ToArray();
        Check(File.ReadAllText(a.Log).StartsWith(original) && earned.All(j=>GiftBook.Find(j.Item.Name)!=null && j.Line.EndsWith("@2")) &&
              earned.Where(j=>j.Cumulative).Select(j=>j.Line).SequenceEqual(
                  Enumerable.Range(0,9).Where(i=>i!=1).Select(i=>"c"+i+"@2")),
              "all outstanding milestones arrive separately across a restart without repeating a claimed ID");
        Check(earned.First(j=>j.Line[0]=='d').Line!="d0:0@2" && earned.First(j=>j.Line[0]=='s').Line!="s0@2",
              "the latest picks in the journal prevent consecutive repeats");

        var b = new Shift();
        File.WriteAllLines(b.Ini,new[]{"salary=3600","workdays=1","hours=1","today=500","total=2400","working=1",
            "surprise_target=501","last_start_date=2026-01-05","reward_clock=NaN|0|3|20|0|0|0"});
        File.WriteAllLines(b.Log,new[]{"c0@2"});
        b.Open(); b.Tick(1800);
        Check(b.S.Working && b.S.Claimed(0) && b.S.Total==4200 && b.S.Journal.Count()==1 &&
              b.S.DailyRemaining==300, "in-progress migration ignores old money targets and honors past awards");
    }

    static void CheckDraw()
    {
        var deck = new GiftDraw(16);
        var random = new Random(19);
        for(int i=0;i<8;i++) deck.Record(i);
        int unseen=0;
        for(int n=0;n<10000;n++) if(deck.Pick(random)>=8) ++unseen;
        Check(unseen>7500 && unseen<9500, "uncollected and not-recent gifts get a measurable preference");
        for(int n=0;n<8;n++) deck.Record(n);
        Check(Enumerable.Range(0,100).All(i=>deck.Pick(random)>=8), "after eight duplicates a new item is guaranteed when available");
        for(int i=8;i<16;i++) deck.Record(i);
        Check(Enumerable.Range(0,500).All(i=>deck.Pick(random)!=15), "a complete pool keeps drawing without repeating the last pick");
    }

    static void CheckYear()
    {
        var a = new Shift();
        a.Open();
        var unique = new HashSet<string>();
        var souvenirs = new List<int>();
        string lastDaily = "", lastSurprise = "";
        int[] hours = new int[8];
        int day=0, last=0, lastS=0, d=0, s=0, minGap=480;
        a.S.Earned += gift =>
        {
            if(gift.Entry==null) return;
            string key = gift.Entry.Line;
            int at = (a.Now.Hour-9)*60+a.Now.Minute;
            minGap = Math.Min(minGap,at-last);
            if(at-last<10 || gift.Seconds!=(gift.Cumulative?6:4)) throw new Exception("spacing or animation length");
            last = at;
            unique.Add(key);
            if(gift.Cumulative)
            {
                if(key!="c"+souvenirs.Count+"@2" || a.S.Total<SalarySession.MilestoneAmount(souvenirs.Count))
                    throw new Exception("early or repeated milestone");
                souvenirs.Add(day);
            }
            else if(gift.Surprise)
            {
                if(at-lastS<40 || at-lastS>90 || lastSurprise==key) throw new Exception("surprise interval or repeat");
                lastS=at; lastSurprise=key; ++s;
            }
            else
            {
                if((d==0 && (at<3 || at>5)) || lastDaily==key) throw new Exception("first reward or repeat");
                ++hours[(at-1)/60]; lastDaily=key; ++d;
            }
        };
        DateTime start = a.Now;
        for(int date=0;date<365;date++)
        {
            a.Now=start.AddDays(date);
            if(a.Now.DayOfWeek==DayOfWeek.Saturday || a.Now.DayOfWeek==DayOfWeek.Sunday) continue;
            ++day; last=-10; lastS=d=s=0;
            if(day==1) a.S.Configure(10000,21.75,8); else a.S.StartWorking();
            for(int minute=0;minute<480;minute++) a.Tick(60);
            a.S.StopWorking();
            if(d!=14 || s<5 || s>11 || 480-lastS>90) throw new Exception("uneven shift "+day+" d="+d+" s="+s);
        }
        Check(Math.Abs(a.S.Total-day*10000/21.75)<.01 && Math.Abs(a.S.Today-10000/21.75)<.01,
              "annual simulation leaves the original salary formula intact");
        Check(unique.Count==79 && souvenirs.Count==9 && souvenirs.Last()>=235 && souvenirs.Last()<=236,
              "all 79 unique gifts within one working year, souvenirs on days "+string.Join(", ", souvenirs));
        Check(minGap>=10 && hours.All(v=>v>=day && v<=2*day),
              "14 daily gifts over eight hours, minimum interval "+minGap+" minutes, daily counts by hour "+string.Join(", ",hours));
        int previous=0, gap=0;
        for(int i=0;i<9;i++)
        {
            int next=SalarySession.MilestoneAmount(i);
            if(next-previous!=(i==0?4000:gap+2000)) throw new Exception("milestone curve");
            gap=next-previous; previous=next;
        }
        Check(previous==108000,"gently rising nine-tier curve");
    }

    static void Main()
    {
        CheckClock();
        CheckUpgrade();
        CheckDraw();
        CheckYear();
    }
}
