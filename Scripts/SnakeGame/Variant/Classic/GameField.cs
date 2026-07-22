using UnityEngine;
using SnakeGame.Core;

namespace SnakeGame.Variant.Classic
{
    public class GameField : MonoBehaviour
    {
        [SerializeField]
        private int width = 15;

        [SerializeField]
        private int height = 17;

        [SerializeField]
        private GameFieldView gameFieldView;

        public Grid2D Space { get; private set; }

        private void Awake()
        {
            if (gameFieldView == null)
            {
                Debug.LogError("[GameField] gameFieldView not assigned in Inspector.");
                enabled = false;
                return;
            }

            Space = new Grid2D(width, height);
            gameFieldView.Initialize(Space);
        }
    }
}