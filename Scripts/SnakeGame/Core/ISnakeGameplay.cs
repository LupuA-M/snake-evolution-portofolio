using System;

namespace SnakeGame.Core
{
    /// <summary>
    /// Contract exposed by a Snake gameplay controller for observers
    /// (scoring, state management, UI) to react to in-game events.
    /// </summary>
    public interface ISnakeGameplay
    {
        event Action OnFoodEaten;
        event Action OnPlayerDied;
        event Action OnGridFull;
        event Action OnPlayerMoved;
    }
}