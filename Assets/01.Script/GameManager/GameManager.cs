using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public enum GameState
{
    LOAD,
    PLAY,
    OVER,
    CLEAR,
}

public class GameManager : StaticInstance<GameManager>
{

    [Header("State Events")]
    public UnityEvent OnGamePlay;
    public UnityEvent OnGameOver;
    public UnityEvent OnGameClear;

    public void ChangeGameState(GameState state)
    {
        switch (state)
        {
            case GameState.PLAY:
                OnGamePlay?.Invoke();
                break;
            case GameState.OVER:
                OnGameOver?.Invoke(); 
                break;
            case GameState.CLEAR:
                OnGameClear?.Invoke();
                break;
        }
    }
}
