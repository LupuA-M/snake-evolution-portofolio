using UnityEngine;

namespace Core
{
    // The GameContext class keeps info about the next game the player will play, the last game the player
    // has played, and the score he got in his play session.
    public class GameContext : MonoBehaviour
    {
        public static GameContext Instance { get; private set; }

        public string LastGameVariant { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        /// <summary>
        /// Saves the name of the last game variant played by the player
        /// </summary>
        /// <param name="variantName">The name of the game variant</param>
        public void SetLastGameVariant(string variantName)
        {
            LastGameVariant = variantName;
        }
    }
}