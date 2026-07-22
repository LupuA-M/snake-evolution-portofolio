namespace SnakeGame.Core
{
    /// <summary>
    /// A contributor to the effective tick interval. The TickClock multiplies
    /// its base interval by the product of all active modifier factors.
    /// </summary>
    public interface ITickClockModifier
    {
        float Factor { get; }
    }
}