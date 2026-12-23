using System;
using UnityEngine;

public class KitchenGameManager : MonoBehaviour
{

  public static KitchenGameManager Instance { get; private set; }
  private enum State { WaitingToStart, CountdownToStart, GamePlaying, GameOver }
  public event EventHandler OnStateChanged;
  public event EventHandler OnGamePaused;
  public event EventHandler OnGameUnpaused;
  public bool isGamePaused = false;

  private State state;
  private float WaitingToStartTimer = 1f;
  private float CountdownToStartTimer = 3f;
  private float GamePlayingTimer;
  private float GamePlayingTimerMax = 60f;

  private void Start()
  {
    GameInput.OnAnyPauseGame += GameInput_PauseGame;
  }

  private void OnDestroy()
  {
    GameInput.OnAnyPauseGame -= GameInput_PauseGame;
  }

  private void GameInput_PauseGame(object sender, EventArgs e)
  {
    TogglePauseGame();
  }

  private void Awake()
  {
    Instance = this;
    state = State.WaitingToStart;
  }

  private void Update()
  {
    switch (state)
    {
      case State.WaitingToStart:
        WaitingToStartTimer -= Time.deltaTime;
        if (WaitingToStartTimer < 0f)
        {
          state = State.CountdownToStart;
          OnStateChanged?.Invoke(this, EventArgs.Empty);
        }
        break;

      case State.CountdownToStart:
        CountdownToStartTimer -= Time.deltaTime;
        if (CountdownToStartTimer < 0f)
        {
          state = State.GamePlaying;
          GamePlayingTimer = GamePlayingTimerMax;
          OnStateChanged?.Invoke(this, EventArgs.Empty);
        }
        break;

      case State.GamePlaying:
        // Round now ends when all limited recipes are finished (via EndGame).
        break;

      case State.GameOver:
        break;
    }
  }

  public void EndGame()
  {
    if (state == State.GameOver) return;

    state = State.GameOver;
    OnStateChanged?.Invoke(this, EventArgs.Empty);
  }

  public bool IsGamePlaying()
  {
    return state == State.GamePlaying;
  }

  public bool IsCountdownToStartActive()
  {
    return state == State.CountdownToStart;
  }

  public float GetCountdownToStartTimer()
  {
    return CountdownToStartTimer;
  }

  public float GetPlayingTimerMax()
  {
    return GamePlayingTimerMax;
  }

  public float GetPlayingTimer()
  {
    return GamePlayingTimer;
  }
  public bool IsGameOver()
  {
    return state == State.GameOver;
  }


  public void TogglePauseGame()
  {
    isGamePaused = !isGamePaused;
    if (isGamePaused)
    {
      Time.timeScale = 0f;
      OnGamePaused.Invoke(this, EventArgs.Empty);
    }
    else
    {
      Time.timeScale = 1f;
      OnGameUnpaused.Invoke(this, EventArgs.Empty);
    }
  }
  public float GetGamePlayingTimer()
  {
    return GamePlayingTimer / GamePlayingTimerMax;
  }
}
