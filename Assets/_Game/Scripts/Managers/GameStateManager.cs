using _Game.Scripts.Data;
using UnityEngine;

namespace _Game.Scripts.Managers
{
    public class GameStateManager : Singleton<GameStateManager>
    {
        public GameState CurrentState { get; private set; }

        public void ChangeState(GameState newState)
        {
            if (CurrentState == newState)
                return;

            ExitState(CurrentState);

            CurrentState = newState;

            EnterState(CurrentState);

            Debug.Log($"Changed State => {CurrentState}");
        }

        private void EnterState(GameState state)
        {
            switch (state)
            {
                case GameState.Loading:
                    break;

                case GameState.Gameplay:
                    Time.timeScale = 1f;
                    break;

                case GameState.Pause:
                    Time.timeScale = 0f;
                    break;
            }
        }

        private void ExitState(GameState state)
        {
            switch (state)
            {
                case GameState.Pause:
                    Time.timeScale = 1f;
                    break;
            }
        }
    }
}