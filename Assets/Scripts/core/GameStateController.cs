using System;
using models;
using UnityEngine;

namespace core
{
    public class GameStateController
    {
        public GameState CurrentState { get; private set; }

        public event Action<GameState> OnStateChanged;

        public void SetState(GameState state)
        {
            CurrentState = state;
            Debug.Log("State -> " + state);
            OnStateChanged?.Invoke(state);
        }
    }
}
