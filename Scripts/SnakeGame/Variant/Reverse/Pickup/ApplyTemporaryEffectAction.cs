namespace SnakeGame.Variant.Reverse.Pickup
{
    /// <summary>
    /// IPickupEffect that, on Apply, registers an IEffect with the EffectManager for the given duration.
    /// Bridges between instant pickup consumption and temporary state management.
    /// </summary>
    public class ApplyTemporaryEffectAction : IPickupEffect
    {
        private readonly EffectManager _effectManager;
        private readonly IEffect _effect;
        private readonly float _duration;

        public ApplyTemporaryEffectAction(EffectManager effectManager, IEffect effect, float duration)
        {
            _effectManager = effectManager;
            _effect = effect;
            _duration = duration;
        }

        public void Apply()
        {
            _effectManager.ApplyOrRefresh(_effect, _duration);
        }
    }
}