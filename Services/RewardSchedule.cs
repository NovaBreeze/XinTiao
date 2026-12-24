using System;
using System.Collections.Generic;
using System.Globalization;

namespace XinTiao
{
    // Deadlines are measured in paid seconds. Never replay a backlog of elapsed slots.
    internal sealed class RewardSchedule
    {
        internal enum Kind { None, Daily, Surprise, Souvenir }
        private const int Minute = 60, Period = 35 * Minute, Gap = 10 * Minute;
        private readonly Random _random;
        private double _worked, _dailyStart, _daily, _surprise, _ready, _souvenir;
        private long _settledAt;

        internal RewardSchedule(Random random) { _random = random; }
        internal double DailyRemaining { get { return Math.Max(0, _daily - _worked); } }
        internal double DailyProgress { get { return Math.Min(1, (_worked - _dailyStart) / (_daily - _dailyStart)); } }

        internal void StartDay(long now, bool inProgress = false)
        {
            // A shift restarting just after midnight must not bypass the shared gap.
            double offDuty = Math.Max(0, (now - _settledAt) / (double)TimeSpan.TicksPerSecond);
            _ready = inProgress ? Gap : Math.Max(0, _ready - _worked - offDuty);
            _souvenir = Math.Max(0, _souvenir - _worked - offDuty);
            _settledAt = now;
            _worked = _dailyStart = 0;
            _daily = inProgress ? Period : Math.Max(_ready, _random.Next(3 * Minute, 5 * Minute + 1));
            PlanSurprise();
        }

        private void PlanSurprise()
        {
            // Choose a free minute between daily slots. Leave one extra minute for timer jitter.
            var choices = new List<int>();
            for (int minutes = 40; minutes <= 90; ++minutes)
            {
                double phase = (_worked + minutes * Minute - _daily) % Period;
                if (phase >= Gap + Minute && phase <= Period - Gap - Minute) choices.Add(minutes);
            }
            _surprise = _worked + choices[_random.Next(choices.Count)] * Minute;
        }

        internal Kind Advance(long now, double seconds, bool souvenirDue)
        {
            if (seconds <= 0) return Kind.None;
            _settledAt = now;
            _worked += seconds;
            if (_worked < _ready) return Kind.None;

            double untilNext = Math.Min(_daily, _surprise) - _worked;
            Kind kind;
            // Fit milestones into open gaps. If the clock jumped, a milestone
            // takes precedence over missed slots. Space old saves' milestones out.
            if (souvenirDue && _worked >= _souvenir && Math.Abs(untilNext) >= Gap)
            {
                kind = Kind.Souvenir;
                _souvenir = _worked + 60 * Minute;
            }
            else if (_worked >= _daily) kind = Kind.Daily;
            else if (_worked >= _surprise) kind = Kind.Surprise;
            else return Kind.None;

            _ready = _worked + Gap;
            if (_daily <= _worked)
            {
                _dailyStart = _worked;
                _daily = _worked + Period;
            }
            if (_surprise <= _worked) PlanSurprise();
            _daily = Math.Max(_daily, _ready);
            _surprise = Math.Max(_surprise, _ready);
            return kind;
        }

        internal string Save()
        {
            return string.Join("|", Array.ConvertAll(new[] { _worked, _dailyStart, _daily, _surprise, _ready, _souvenir },
                value => value.ToString("R", CultureInfo.InvariantCulture))) + "|" + _settledAt.ToString(CultureInfo.InvariantCulture);
        }

        internal bool Restore(string saved)
        {
            string[] parts = saved.Split('|');
            long settled;
            if (parts.Length != 7 || !long.TryParse(parts[6], NumberStyles.Integer, CultureInfo.InvariantCulture, out settled)
                || settled < 0) return false;
            var v = new double[6];
            for (int i = 0; i < v.Length; ++i)
                if (!double.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out v[i]) ||
                    double.IsNaN(v[i]) || double.IsInfinity(v[i]) || v[i] < 0) return false;
            if (v[1] > v[0] || v[2] <= v[0] || v[3] <= v[0] || v[2] > v[0] + Period ||
                v[3] > v[0] + 90 * Minute || v[4] > v[0] + Gap || v[5] > v[0] + 60 * Minute) return false;
            _settledAt = settled;
            _worked = v[0]; _dailyStart = v[1]; _daily = v[2];
            _surprise = v[3]; _ready = v[4]; _souvenir = v[5];
            return true;
        }
    }

    // Rebuild from the current edition of the journal, including after a restart.
    internal sealed class GiftDraw
    {
        private readonly bool[] _owned;
        private readonly Queue<int> _recent = new Queue<int>();
        private int _last = -1, _distinct, _repeats;

        internal GiftDraw(int count) { _owned = new bool[count]; }

        internal void Record(int index)
        {
            if (_owned[index]) ++_repeats;
            else { _owned[index] = true; ++_distinct; _repeats = 0; }
            _recent.Enqueue(index);
            if (_recent.Count > 5) _recent.Dequeue();
            _last = index;
        }

        // A modest preference for the current chapter never locks out other shifts.
        internal int Pick(Random random, int chapter = -1)
        {
            bool seekNew = _repeats >= 8 && _distinct < _owned.Length;
            var weights = new int[_owned.Length];
            int total = 0;
            for (int i = 0; i < weights.Length; ++i)
            {
                if (i == _last || (seekNew && _owned[i])) continue;
                int weight = !_owned[i] ? 12 : _recent.Contains(i) ? 1 : 4;
                if (i / 9 == chapter) weight += weight / 2;
                weights[i] = weight;
                total += weight;
            }
            int roll = random.Next(total);
            for (int i = 0; i < weights.Length; ++i)
                if ((roll -= weights[i]) < 0) return i;
            throw new InvalidOperationException("Empty gift draw.");
        }
    }
}
