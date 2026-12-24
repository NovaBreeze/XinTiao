using System;
using System.Linq;
using XinTiao;

internal static class ScheduleChecks
{
    private static TimeSpan Minute(double minutes) { return TimeSpan.FromMinutes(minutes); }
    private static void Check(bool ok,string message)
    {
        if (!ok) throw new Exception(message);
        Console.WriteLine("PASS "+message);
    }
    internal static void Main()
    {
        var morning=new DateTime(2026,12,16,6,0,0);
        var evening=morning.AddHours(12);
        var day=morning.AddHours(9);
        var sleep=morning.AddHours(17);
        var clock=new CompanionSchedule();
        Check(clock.Poll(morning,Minute(0),false)==DailyAction.None &&
            clock.Poll(morning.AddMinutes(1),Minute(1),true)==DailyAction.Morning,"busy desktop defers greeting");
        Check(clock.Poll(morning.AddHours(1),Minute(61),true)==DailyAction.None,"one greeting each morning");
        var restored=new CompanionSchedule();
        restored.Restore(clock.Preferences(Minute(62)).ToArray(),false,Minute(63));
        Check(restored.Poll(morning.AddHours(2),Minute(120),true)==DailyAction.None,"relaunch remembers greeting");
        Check(restored.Poll(evening,Minute(720),true)==DailyAction.Evening &&
              restored.Poll(evening.AddHours(1),Minute(780),true)==DailyAction.None,"one evening greeting even without salary");
        Check(restored.Poll(morning.AddDays(1),Minute(1440),true)==DailyAction.Morning,"next local day permits new greeting");
        Check(CompanionSchedule.GreetingAt(morning.AddSeconds(-1))==DailyAction.None &&
              CompanionSchedule.GreetingAt(morning.AddHours(5))==DailyAction.None &&
              CompanionSchedule.GreetingAt(evening.AddHours(4))==DailyAction.None,"greeting window boundaries");
        clock=new CompanionSchedule();
        Check(clock.Enabled(DailyAction.EyeRest) && clock.Interval(DailyAction.EyeRest)==30,"eye break default");
        clock.SetWorking(true,Minute(0));
        Check(clock.Poll(day,Minute(29.9),true)==DailyAction.None && clock.Poll(day,Minute(30),true)==DailyAction.EyeRest &&
            clock.Poll(day,Minute(45),true)==DailyAction.Water && clock.Poll(day,Minute(60),true)==DailyAction.Stretch &&
            clock.Poll(day,Minute(64.9),true)==DailyAction.None && clock.Poll(day,Minute(65),true)==DailyAction.EyeRest,
            "three independent reminders keep the shared quiet period");
        clock.NextInterval(DailyAction.EyeRest, Minute(66));
        restored=new CompanionSchedule();
        restored.Restore(clock.Preferences(Minute(81)).ToArray(),true,Minute(0));
        Check(restored.Poll(day,Minute(9),true)==DailyAction.Water && restored.Poll(day,Minute(29.9),true)==DailyAction.None &&
            restored.Poll(day,Minute(30),true)==DailyAction.EyeRest,"custom eye interval and elapsed time survive restart");
        restored.SetWorking(false,Minute(32));
        Check(restored.Poll(day,Minute(200),true)==DailyAction.None,"no eye reminder after work");
        clock=new CompanionSchedule();
        clock.SetEnabled(DailyAction.EyeRest,false,Minute(0));
        Check(clock.Poll(day,Minute(150),true)==DailyAction.None,"no off-duty break prompts");
        clock.SetWorking(true,Minute(150));
        Check(clock.Poll(day,Minute(194.99),true)==DailyAction.None && clock.Poll(day,Minute(195),true)==DailyAction.Water,"water at 45 work minutes");
        Check(clock.Poll(day,Minute(210),true)==DailyAction.Stretch,"stretch at 60 work minutes");
        clock.SetWorking(false,Minute(216));
        clock.SetWorking(true,Minute(230));
        Check(clock.Poll(day,Minute(260),true)==DailyAction.None,"new shift restarts intervals");
        clock.SetWorking(true,Minute(265));
        Check(clock.Poll(day,Minute(275),true)==DailyAction.Water,"unchanged work status preserves elapsed minutes");
        var prefs=clock.Preferences(Minute(280)).ToArray();
        restored=new CompanionSchedule();
        restored.Restore(prefs,true,Minute(0));
        Check(restored.Poll(day,Minute(9.5),true)==DailyAction.None && restored.Poll(day,Minute(10),true)==DailyAction.Stretch,
            "resume remaining minutes without counting time while closed");
        clock=new CompanionSchedule();
        clock.SetEnabled(DailyAction.EyeRest,false,Minute(0));
        clock.SetWorking(true,Minute(0));
        Check(clock.Poll(day,Minute(180),false)==DailyAction.None && clock.Poll(day,Minute(181),true)==DailyAction.Water &&
              clock.Poll(day,Minute(182),true)==DailyAction.None && clock.Poll(day,Minute(186),true)==DailyAction.Stretch &&
              clock.Poll(day,Minute(191),true)==DailyAction.None,"no reminder backlog after hiding");
        clock=new CompanionSchedule();
        clock.SetEnabled(DailyAction.EyeRest,false,Minute(0));
        clock.NextInterval(DailyAction.Water,Minute(0));
        clock.SetWorking(true,Minute(0));
        Check(clock.Poll(day,Minute(60),true)==DailyAction.Stretch && clock.Poll(day,Minute(64.9),true)==DailyAction.None &&
              clock.Poll(day,Minute(65),true)==DailyAction.Water,"simultaneous breaks spaced by five minutes");
        clock.SetEnabled(DailyAction.Water,false,Minute(65));
        restored=new CompanionSchedule();
        restored.Restore(clock.Preferences(Minute(65)).ToArray(),false,Minute(0));
        Check(!restored.Enabled(DailyAction.Water) && restored.Interval(DailyAction.Water)==60 &&
            !restored.Enabled(DailyAction.EyeRest),"muted actions and interval persist");
        restored.SetEnabled(DailyAction.Nap,false,Minute(0));
        Check(restored.Poll(sleep,Minute(5),true)==DailyAction.None,"disabled nap");
        clock=new CompanionSchedule();
        clock.Contact(Minute(8));
        Check(clock.Poll(sleep,Minute(10),true)==DailyAction.None && clock.Poll(sleep,Minute(11),true)==DailyAction.Nap,
              "late nap waits for quiet time");
        Check(clock.Poll(sleep,Minute(55),true)==DailyAction.None && clock.Poll(sleep,Minute(56),true)==DailyAction.Nap,
              "nap repeats at most once in 45 minutes");
        Check(clock.Poll(morning.AddHours(6),Minute(130),true)==DailyAction.Nap &&
              clock.Poll(morning.AddHours(8),Minute(190),true)==DailyAction.None,"noon nap window");
        clock=new CompanionSchedule();
        Check(clock.Poll(sleep,Minute(3),true,false)==DailyAction.None &&
              clock.Poll(sleep,Minute(4),true,true)==DailyAction.Nap,
            "a quiet computer defers the nap without using it up");
        clock=new CompanionSchedule();
        Check(clock.Poll(morning,Minute(4),true,false)==DailyAction.None &&
              clock.Welcome(morning,Minute(5)) && !clock.Welcome(morning,Minute(6)) &&
              clock.Poll(morning,Minute(9),true)==DailyAction.None,
            "one welcome replaces the deferred morning greeting");
        restored=new CompanionSchedule();
        restored.Restore(clock.Preferences(Minute(10)).ToArray(),false,Minute(0));
        Check(restored.Poll(morning,Minute(1),true)==DailyAction.None &&
              restored.Welcome(evening,Minute(3)) && restored.Poll(evening,Minute(10),true)==DailyAction.None &&
              restored.Poll(morning.AddDays(1),Minute(500),true)==DailyAction.Morning,
            "a welcome survives restart and only replaces the matching date and time slot");
        clock=new CompanionSchedule();
        clock.SetWorking(true,Minute(0));
        clock.Welcome(day,Minute(40));
        Check(clock.Poll(day,Minute(40.99),true)==DailyAction.None &&
              clock.Poll(day,Minute(41),true)==DailyAction.EyeRest &&
              clock.Poll(day,Minute(45),true)==DailyAction.None &&
              clock.Poll(day,Minute(46),true)==DailyAction.Water,
            "welcome postpones due breaks without resetting shift timers or their five minute spacing");
    }
}
