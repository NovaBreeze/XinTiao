using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace XinTiao
{
    // Six dedicated drawings per outfit. Keep every original hand, face and prop
    // on a single cel. Only the accents have their own motion.
    internal partial class CompanionAct : IPoseEffect
    {
        private static readonly Dictionary<string, CompanionAct> Cache = new Dictionary<string, CompanionAct>();
        internal readonly LayeredPose Figure;
        internal readonly DailyAction Action;
        internal readonly string Line;
        private readonly bool _white;

        internal static CompanionAct For(string outfit, DailyAction action)
        {
            string key = outfit + "-Daily-" + action;
            CompanionAct act;
            if (!Cache.TryGetValue(key, out act))
            {
                act = outfit == CampusAct.Outfit ? CampusAct.Daily.Create(key,action)
                    : new CompanionAct(key, outfit == "White", action);
                Cache.Add(key, act);
            }
            return act;
        }

        protected CompanionAct(DailyAction action, LayeredPose figure, string line)
        {
            Action = action;
            Figure = figure;
            Line = line;
        }

        private CompanionAct(string key, bool white, DailyAction action)
        {
            Action = action;
            _white = white;
            // These are source coordinates on the 512px atlas grid. The
            // registration frame fixes head size and shoe height independently
            // of transparent padding (and the wider seated silhouettes).
            double center, bottom;
            Point eyes;
            switch (action)
            {
                case DailyAction.Morning:
                    center=white?255:284; bottom=white?502:496;
                    eyes=white?new Point(255,184):new Point(289,167); break;
                case DailyAction.Evening:
                    center=white?245:253; bottom=white?505:496;
                    eyes=white?new Point(249,201):new Point(257,165); break;
                case DailyAction.EyeRest:
                    center=white?245:206; bottom=white?504:499;
                    eyes=white?new Point(228,177):new Point(232,164); break;
                case DailyAction.Water:
                    center=white?252:282; bottom=white?511:503;
                    eyes=white?new Point(254,182):new Point(282,176); break;
                case DailyAction.Stretch:
                    center=white?244:230; bottom=white?505:503;
                    eyes=white?new Point(250,171):new Point(234,172); break;
                case DailyAction.Nap:
                    center=white?245:220; bottom=white?484:505;
                    eyes=white?new Point(256,257):new Point(216,207); break;
                default: throw new ArgumentOutOfRangeException("action");
            }

            bool asleep = action == DailyAction.Nap;
            double w = asleep ? 456 : 384, h = asleep ? 520 : 500;
            var frame = new Rect(center-w/2, bottom-h, w, h);
            Figure = new LayeredPose(key,PoseArt.Load(key,"Companion/Cels"),frame,eyes);
        }

        internal static int Duration(DailyAction action)
        {
            switch(action)
            {
                case DailyAction.Nap: return 7200;
                case DailyAction.Stretch: return 5600;
                case DailyAction.Water: return 5200;
                case DailyAction.EyeRest: return 5000;
                default: return 3900;
            }
        }

        public virtual Matrix Motion(double t)
        {
            if (Action == DailyAction.Nap) return Matrix.Identity;
            double energy = Action == DailyAction.Morning || Action == DailyAction.Stretch ? .52 :
                            Action == DailyAction.Water ? .36 : .22;
            return TapAct.Settle(t, Figure.Bounds, energy);
        }

        public virtual void Paint(DrawingContext dc, double t)
        {
            double remaining = Duration(Action) * .001 - t;
            double fade = LayeredPose.Ease((t-.14)/.27) * LayeredPose.Ease((remaining-.09)/.37);
            if (fade <= 0) return;
            dc.PushOpacity(fade);
            switch (Action)
            {
                case DailyAction.Morning: Morning(dc,t); break;
                case DailyAction.Evening: Evening(dc,t); break;
                case DailyAction.Water: Water(dc,t); break;
                case DailyAction.Stretch: Stretch(dc,t); break;
                case DailyAction.Nap: Nap(dc,t); break;
                case DailyAction.EyeRest: LookOut(dc,t); break;
            }
            dc.Pop();
        }
    }
}
