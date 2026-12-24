using System;
using System.Globalization;
using System.IO;

namespace XinTiao
{
    [Flags]
    internal enum BondGame { Chase=1, Bloom=2, Charge=4 }

    // One ledger for both outfits. The total is derived from the carried balance
    // and today's capped counters, so switching clothes cannot duplicate credit.
    internal sealed class BondProgress
    {
        internal static readonly string[] Names = { "初见", "熟悉", "默契", "知心", "挚友" };
        internal static readonly int[] Levels = { 0, 10, 50, 140, 300 };
        internal const int Limit = 300;
        private int _balance;
        private long _activeTicks, _lastGesture;
        private BondGame _games;
        internal DateTime Day { get; private set; }
        internal int Gestures { get; private set; }
        internal int Seen { get; private set; }
        internal int Minutes { get { return (int)(_activeTicks/TimeSpan.TicksPerMinute); } }
        internal int Blocks { get { return Minutes/20; } }
        internal int Games { get { return _games==0 ? 0 : (_games==BondGame.Chase || _games==BondGame.Bloom || _games==BondGame.Charge) ? 1 : 2; } }
        internal int Today { get { return Day==DateTime.MinValue ? 0 : Math.Min(Limit-_balance,2+Blocks*2+Gestures+Games*2); } }
        internal int Total { get { return _balance+Today; } }
        internal int Rank { get { return Array.FindLastIndex(Levels,threshold=>threshold<=Total); } }
        internal bool Unread { get { return Seen<Rank; } }
        internal void MarkSeen() { Seen=Rank; }
        internal bool Has(BondGame game) { return (_games & game)!=0; }

        internal void Meet(DateTime local)
        {
            // Ignore a backwards date change instead of resetting the daily caps twice.
            if (local.Date<=Day) return;
            _balance=Total;
            Day=local.Date;
            _activeTicks=0;
            Gestures=0;
            _games=0;
        }

        internal void Accompany(TimeSpan elapsed)
        {
            if (Day==DateTime.MinValue || Total==Limit || elapsed<=TimeSpan.Zero) return;
            long max=80*TimeSpan.TicksPerMinute;
            _activeTicks+=Math.Min(max-_activeTicks,elapsed.Ticks);
        }

        internal void Gesture(DateTime local)
        {
            Meet(local);
            long now=local.ToUniversalTime().Ticks;
            if (Total==Limit || Gestures>=6 || now-_lastGesture<TimeSpan.TicksPerMinute) return;
            _lastGesture=now;
            Gestures++;
        }

        internal void Complete(DateTime local,BondGame game)
        {
            Meet(local);
            if (Total<Limit && Games<2) _games|=game;
        }

        // Persist only aggregates and the last credited gesture's cooldown.
        internal string Record()
        {
            return string.Format(CultureInfo.InvariantCulture,"1|{0:yyyyMMdd}|{1}|{2}|{3}|{4}|{5}|{6}",
                Day,_balance,_activeTicks,Gestures,(int)_games,_lastGesture,Seen);
        }

        internal static BondProgress Parse(string text)
        {
            string[] fields=text.Trim().Split('|');
            int balance,gestures,games,seen;
            long ticks,last;
            DateTime day;
            if (fields.Length!=8 || fields[0]!="1" ||
                !DateTime.TryParseExact(fields[1],"yyyyMMdd",CultureInfo.InvariantCulture,DateTimeStyles.None,out day) ||
                !int.TryParse(fields[2],out balance) || balance<0 || balance>Limit ||
                !long.TryParse(fields[3],out ticks) || ticks<0 || ticks>80*TimeSpan.TicksPerMinute ||
                !int.TryParse(fields[4],out gestures) || gestures<0 || gestures>6 ||
                !int.TryParse(fields[5],out games) || games<0 || games>6 ||
                !long.TryParse(fields[6],out last) || last<0 || last>DateTime.MaxValue.Ticks ||
                !int.TryParse(fields[7],out seen) || seen<0 || seen>=Levels.Length)
                throw new InvalidDataException("心意手账记录格式无效，原文件已保留。");
            return new BondProgress { Day=day,_balance=balance,_activeTicks=ticks,Gestures=gestures,
                _games=(BondGame)games,_lastGesture=last,Seen=seen };
        }
    }
}
