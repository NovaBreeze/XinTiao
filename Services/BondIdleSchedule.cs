using System;
using System.Globalization;

namespace XinTiao
{
    // Measures visible companionship, independently of the daily 80-minute
    // point allowance. There is only one opportunity, never a replay queue.
    internal sealed class BondIdleSchedule
    {
        private const long Period = 30 * TimeSpan.TicksPerMinute;
        private const long Cooldown = 2 * Period;
        private static readonly int[] Chances = { 5, 8, 12, 16, 20 };
        private long _remaining = Period;
        private int _lastRed = -1, _lastWhite = -1, _lastCampus = -1;

        internal bool Advance(TimeSpan elapsed)
        {
            if (elapsed <= TimeSpan.Zero) return false;
            _remaining -= elapsed.Ticks;
            if (_remaining > 0) return false;
            // Consume the slot even if the pet is busy or the draw misses.
            _remaining = Period + _remaining % Period;
            return true;
        }

        private static int Preferred(int hour)
        {
            if (hour < 6 || hour >= 20) return 4;
            if (hour < 12) return 0;
            if (hour >= 17) return 3;
            if (hour >= 14 && hour < 16) return 1;
            return 2;
        }

        internal int Draw(int rank, bool white, int hour, Random random, bool campus = false)
        {
            if (random.Next(100) >= Chances[rank]) return -1;
            int last = campus ? _lastCampus : white ? _lastWhite : _lastRed;
            int preferred = Preferred(hour);
            // Start with one ticket per unlocked act. Remove the previous
            // one where possible and add two tickets for the time of day.
            int skip = rank > 0 && last <= rank ? last : -1;
            int count = rank + 1 - (skip >= 0 ? 1 : 0);
            bool bonus = preferred <= rank && preferred != skip;
            int ticket = random.Next(count + (bonus ? 2 : 0));
            int level = ticket >= count ? preferred : ticket;
            if (ticket < count && skip >= 0 && level >= skip) level++;
            if (campus) _lastCampus = level;
            else if (white) _lastWhite = level;
            else _lastRed = level;
            _remaining = Cooldown;
            return level;
        }

        // Store a duration rather than a wall-clock deadline. Exiting or
        // changing outfits neither advances the clock nor resets the cooldown.
        internal string Preference()
        {
            string value = string.Format(CultureInfo.InvariantCulture,"bondIdle={0},{1},{2}",_remaining,_lastRed,_lastWhite);
            return _lastCampus<0 ? value : value+","+_lastCampus.ToString(CultureInfo.InvariantCulture);
        }

        internal void Restore(string[] preferences)
        {
            const string key = "bondIdle=";
            string line = Array.Find(preferences,s=>s.StartsWith(key,StringComparison.Ordinal));
            if (line == null) return;
            string[] fields = line.Substring(key.Length).Split(',');
            long ticks;
            int red, white, campus = -1;
            if ((fields.Length != 3 && fields.Length != 4) ||
                (fields.Length == 4 && (!int.TryParse(fields[3],out campus) || campus < 0 || campus >= Chances.Length)) ||
                !long.TryParse(fields[0],out ticks) || ticks <= 0 || ticks > Cooldown ||
                !int.TryParse(fields[1],out red) || red < -1 || red >= Chances.Length ||
                !int.TryParse(fields[2],out white) || white < -1 || white >= Chances.Length) return;
            _remaining = ticks;
            _lastRed = red;
            _lastWhite = white;
            _lastCampus = campus;
        }
    }
}
