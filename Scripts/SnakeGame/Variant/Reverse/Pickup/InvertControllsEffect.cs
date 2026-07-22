namespace SnakeGame.Variant.Reverse.Pickup
{
    /// <summary>
    /// While active, the KeyboardProvider inverts new directional inputs.
    /// </summary>
    public class InvertControllsEffect : IEffect
    {
        private readonly KeyboardDirectionProvider _directionProvider;

        public InvertControllsEffect(KeyboardDirectionProvider directionProvider)
        {
            _directionProvider = directionProvider;
        }

        public void Apply()
        {
            _directionProvider.SetInverted(true);
        }

        public void Remove()
        {
            _directionProvider.SetInverted(false);
        }
    }
}