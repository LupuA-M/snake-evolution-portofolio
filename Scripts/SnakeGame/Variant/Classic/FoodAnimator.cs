using UnityEngine;

namespace SnakeGame.Variant.Classic
{
    public class FoodAnimator : MonoBehaviour
    {
        [SerializeField]
        private float animationTickInterval = 0.75f;

        private float _accumulator;

        private void Update()
        {
            _accumulator += Time.deltaTime;
            if (_accumulator >= animationTickInterval)
            {
                transform.Rotate(0f, 45f, 0f);
                _accumulator -= animationTickInterval;
            }
        }
    }
}