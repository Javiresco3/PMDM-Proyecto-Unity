using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState
    {
        Intro,
        Playing,
        Paused,
        Victory,
        Defeat
    }

    [Header("Referencias de Sistemas")]
    [SerializeField] private BaseHealth baseHealth;
    [SerializeField] private WaveManager waveManager;

    [Header("Configuración de Escenas y Fin")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private bool pauseOnGameEnd = true;

    private GameState currentState = GameState.Playing;
    private bool isSubscribed = false;

    public event Action OnVictory;
    public event Action OnDefeat;
    public event Action<bool> OnPauseChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        currentState = GameState.Playing;
        Time.timeScale = 1f;
    }

    private void Start()
    {
        if (baseHealth == null)
        {
            baseHealth = BaseHealth.Instance;
        }

        if (waveManager == null)
        {
            waveManager = WaveManager.Instance;
        }

        SubscribeToEvents();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        if (keyboard.pKey.wasPressedThisFrame)
        {
            TogglePause();
            return;
        }

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            if (currentState == GameState.Playing && TowerSelectionManager.Instance != null && TowerSelectionManager.Instance.HasSelection)
            {
                TowerSelectionManager.Instance.DeselectTower();
                return;
            }

            TogglePause();
        }
    }

    private void OnDestroy()
    {
        UnsubscribeFromEvents();
        Time.timeScale = 1f;

        if (Instance == this)
        {
            Instance = null;
        }
    }

    public GameState CurrentState => currentState;
    public bool IsPaused => currentState == GameState.Paused;
    public bool IsGameOver => currentState != GameState.Playing;

    public void BeginIntro()
    {
        if (currentState == GameState.Victory || currentState == GameState.Defeat)
        {
            return;
        }

        currentState = GameState.Intro;
        Time.timeScale = 0f;
    }

    public void EndIntro()
    {
        if (currentState != GameState.Intro)
        {
            return;
        }

        currentState = GameState.Playing;
        Time.timeScale = 1f;
    }

    public void TogglePause()
    {
        if (currentState == GameState.Playing)
        {
            PauseGame();
        }
        else if (currentState == GameState.Paused)
        {
            ResumeGame();
        }
    }

    public void PauseGame()
    {
        if (currentState != GameState.Playing)
        {
            return;
        }

        currentState = GameState.Paused;
        Time.timeScale = 0f;
        OnPauseChanged?.Invoke(true);
    }

    public void ResumeGame()
    {
        if (currentState != GameState.Paused)
        {
            return;
        }

        currentState = GameState.Playing;
        Time.timeScale = 1f;
        OnPauseChanged?.Invoke(false);
    }

    public void TriggerVictory()
    {
        if (currentState != GameState.Playing)
        {
            return;
        }

        currentState = GameState.Victory;

        if (pauseOnGameEnd)
        {
            Time.timeScale = 0f;
        }

        OnVictory?.Invoke();
    }

    public void TriggerDefeat()
    {
        if (currentState != GameState.Playing)
        {
            return;
        }

        currentState = GameState.Defeat;

        if (pauseOnGameEnd)
        {
            Time.timeScale = 0f;
        }

        OnDefeat?.Invoke();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void SubscribeToEvents()
    {
        if (isSubscribed)
        {
            return;
        }

        if (baseHealth != null)
        {
            baseHealth.OnHealthChanged += HandleBaseHealthChanged;
        }

        if (waveManager != null)
        {
            waveManager.OnAllWavesCompleted += HandleAllWavesCompleted;
        }

        isSubscribed = true;
    }

    private void UnsubscribeFromEvents()
    {
        if (!isSubscribed)
        {
            return;
        }

        if (baseHealth != null)
        {
            baseHealth.OnHealthChanged -= HandleBaseHealthChanged;
        }

        if (waveManager != null)
        {
            waveManager.OnAllWavesCompleted -= HandleAllWavesCompleted;
        }

        isSubscribed = false;
    }

    private void HandleBaseHealthChanged(int currentHealth, int maxHealth)
    {
        if (currentHealth <= 0)
        {
            TriggerDefeat();
        }
    }

    private void HandleAllWavesCompleted()
    {
        TriggerVictory();
    }
}