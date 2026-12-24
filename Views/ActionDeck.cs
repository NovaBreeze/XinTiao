using System;

namespace XinTiao
{
    // Each outfit has independent tap and idle decks. Keep the remaining
    // cards across outfit changes and never repeat at the round boundary.
    internal class ActionDeck<T>
    {
        private readonly T[] _cards;
        private int _remaining;

        internal ActionDeck(params T[] cards)
        {
            if (cards.Length < 2) throw new ArgumentException("Need at least two actions.", "cards");
            _cards = cards;
            _remaining = cards.Length;
        }

        internal T Next(Random random)
        {
            // The last card drawn in a round ends up at index zero.
            int first = _remaining == 0 ? 1 : 0;
            if (_remaining == 0) _remaining = _cards.Length;
            int index = random.Next(first, _remaining);
            var next = _cards[index];
            _cards[index] = _cards[--_remaining];
            _cards[_remaining] = next;
            return next;
        }
    }

    internal sealed class TapDeck : ActionDeck<Pose>
    {
        internal TapDeck(bool white)
            : base(Pose.Heart, Pose.Shy, Pose.Peace, Pose.Butterfly, Pose.Blossom,
                white ? Pose.Dandelion : Pose.Strawberry, white ? Pose.Bunny : Pose.Paw, white ? Pose.Wish : Pose.Cheer,
                Pose.Chase, Pose.Bloom)
        {
        }
    }
}
