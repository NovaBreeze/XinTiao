using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace XinTiao
{
    internal enum DailyAction { None, Morning, Evening, Water, Stretch, Nap, EyeRest }

    // Two clocks serve different purposes. Local dates select a greeting, while
    // elapsed time with the PC awake measures breaks, independently of salary.
    internal sealed class CompanionSchedule
    {
        private readonly HashSet<DailyAction> _muted = new HashSet<DailyAction>();
        private static readonly int[] Intervals = { 30, 45, 60, 90, 120 };
        private DateTime _morning, _evening;
        private TimeSpan _napAfter, _quietUntil;
        private bool _working;

        private sealed class WorkReminder
        {
            internal readonly DailyAction Action;
            internal readonly string Key;
            internal int Minutes;
            internal TimeSpan Since;
            internal TimeSpan Due { get { return Since + TimeSpan.FromMinutes(Minutes); } }

            internal WorkReminder(DailyAction action, string key, int minutes)
            {
                Action = action;
                Key = key;
                Minutes = minutes;
            }
        }

        // Preserve the original stretch-before-water order for simultaneous breaks.
        private readonly WorkReminder[] _breaks = {
            new WorkReminder(DailyAction.Stretch, "stretch", 60),
            new WorkReminder(DailyAction.Water, "water", 45),
            new WorkReminder(DailyAction.EyeRest, "eyeRest", 30)
        };

        internal int Interval(DailyAction action) { return _breaks.First(b => b.Action == action).Minutes; }

        internal bool Enabled(DailyAction action) { return !_muted.Contains(action); }

        internal void SetEnabled(DailyAction action, bool active, TimeSpan now)
        {
            if (active) _muted.Remove(action);
            else _muted.Add(action);
            foreach (var b in _breaks) if (b.Action == action) b.Since = now;
        }

        internal void NextInterval(DailyAction action, TimeSpan now)
        {
            var b = _breaks.First(r => r.Action == action);
            b.Minutes = Intervals[(Array.IndexOf(Intervals, b.Minutes)+1) % Intervals.Length];
            b.Since = now;
        }

        internal void SetWorking(bool working, TimeSpan now)
        {
            if (_working == working) return;
            _working = working;
            foreach (var b in _breaks) b.Since = now;
        }

        internal void Contact(TimeSpan now)
        {
            // The caller supplies the current awake time, never input content.
            if (_napAfter < now + TimeSpan.FromMinutes(3)) _napAfter = now + TimeSpan.FromMinutes(3);
        }

        internal static DailyAction GreetingAt(DateTime local)
        {
            if (local.Hour >= 6 && local.Hour < 11) return DailyAction.Morning;
            if (local.Hour >= 18 && local.Hour < 22) return DailyAction.Evening;
            return DailyAction.None;
        }

        // A welcome counts as today's greeting in the current time slot. Leave
        // overdue work reminders queued, with a short pause before the first.
        internal bool Welcome(DateTime local, TimeSpan now)
        {
            Contact(now);
            var until = now + TimeSpan.FromMinutes(1);
            if (_quietUntil < until) _quietUntil = until;
            var greeting = GreetingAt(local);
            if (!Enabled(greeting)) return false;
            if (greeting==DailyAction.Morning && _morning < local.Date) _morning = local.Date;
            else if (greeting==DailyAction.Evening && _evening < local.Date) _evening = local.Date;
            else return false;
            return true;
        }

        internal DailyAction Poll(DateTime local, TimeSpan now, bool available, bool attentive = true)
        {
            if (!available || now < _quietUntil) return DailyAction.None;
            DailyAction choice = DailyAction.None;
            int hour = local.Hour;
            if (attentive && GreetingAt(local)==DailyAction.Morning && _morning < local.Date && Enabled(DailyAction.Morning))
            {
                _morning = local.Date;
                choice = DailyAction.Morning;
            }
            else if (attentive && GreetingAt(local)==DailyAction.Evening && _evening < local.Date && Enabled(DailyAction.Evening))
            {
                _evening = local.Date;
                choice = DailyAction.Evening;
            }
            else if (_working)
            {
                // Oldest first. Coalesce missed intervals into one reminder per type.
                WorkReminder next = null;
                foreach (var b in _breaks)
                    if (Enabled(b.Action) && b.Due <= now && (next == null || b.Due < next.Due)) next = b;
                if (next != null)
                {
                    next.Since = now;
                    choice = next.Action;
                }
            }
            if (attentive && choice == DailyAction.None && Enabled(DailyAction.Nap) && now >= _napAfter &&
                (hour >= 22 || hour < 6 || (hour >= 12 && hour < 14)))
            {
                _napAfter = now + TimeSpan.FromMinutes(45);
                choice = DailyAction.Nap;
            }
            if (choice != DailyAction.None) _quietUntil = now + TimeSpan.FromMinutes(5);
            return choice;
        }

        private static int ReadInt(string[] prefs, string key, int fallback)
        {
            string line = prefs.FirstOrDefault(s=>s.StartsWith(key+"=",StringComparison.Ordinal));
            int value;
            return line!=null && int.TryParse(line.Substring(key.Length+1),out value) && value>=0 ? value : fallback;
        }

        private static DateTime ReadDay(string[] prefs, string key)
        {
            DateTime day;
            DateTime.TryParseExact(ReadInt(prefs,key,0).ToString(CultureInfo.InvariantCulture),"yyyyMMdd",
                CultureInfo.InvariantCulture,DateTimeStyles.None,out day);
            return day;
        }

        internal void Restore(string[] prefs, bool working, TimeSpan now)
        {
            foreach (DailyAction action in Enum.GetValues(typeof(DailyAction)))
                if (prefs.Contains("daily."+action+"=0")) _muted.Add(action);
            _morning = ReadDay(prefs,"morningDay");
            _evening = ReadDay(prefs,"eveningDay");
            Contact(now);
            SetWorking(working,now);
            foreach (var b in _breaks)
            {
                int minutes = ReadInt(prefs, b.Key + "Minutes", b.Minutes);
                if (Intervals.Contains(minutes)) b.Minutes = minutes;
                if (working) b.Since = now - TimeSpan.FromSeconds(Math.Min(b.Minutes*60, ReadInt(prefs,b.Key+"Seconds",0)));
            }
        }

        internal IEnumerable<string> Preferences(TimeSpan now)
        {
            foreach (var action in _muted) yield return "daily."+action+"=0";
            yield return "morningDay="+_morning.ToString("yyyyMMdd",CultureInfo.InvariantCulture);
            yield return "eveningDay="+_evening.ToString("yyyyMMdd",CultureInfo.InvariantCulture);
            foreach (var b in _breaks)
            {
                yield return b.Key+"Minutes="+b.Minutes;
                if (_working) yield return b.Key+"Seconds="+(int)(now-b.Since).TotalSeconds;
            }
        }
    }
}
