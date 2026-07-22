namespace SnakeGame.Variant.Reverse.Pickup
{
    /// <summary>
    /// A temporary state managed by EffectManager. Apply is called when the effect becomes active;
    /// Remove is called when it's duration expires or when the EffectManager is cleared.
    /// </summary>
    public interface IEffect
    {
        void Apply();
        void Remove();
    }
}