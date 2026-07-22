using SnakeGame.Core;

namespace SnakeGame.Variant.Reverse.Pickup
{
    /// <summary>
    /// Temporary speed boost.
    /// </summary>
    public class SpeedEffect : IEffect, ITickClockModifier
    {
        private readonly TickClock _tickClock;
        private readonly float _factor;

        public float Factor => _factor;

        public SpeedEffect(TickClock tickClock, float factor)
        {
            _tickClock = tickClock;
            _factor = factor;
        }

        public void Apply()
        {
            _tickClock.AddModifier(this);
        }

        public void Remove()
        {
            _tickClock.RemoveModifier(this);
        }
    }
}