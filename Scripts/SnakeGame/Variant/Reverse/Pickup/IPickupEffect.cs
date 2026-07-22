namespace SnakeGame.Variant.Reverse.Pickup
{
    /// <summary>
    ///  Effect triggered when a pickup is collected by the snake.
    /// Implementations capture their own dependencies at construction time.
    /// </summary>
    public interface IPickupEffect
    {
        void Apply();
    }
}