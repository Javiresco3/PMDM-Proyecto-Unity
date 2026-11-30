using UnityEngine;
using UnityEngine.UI;

public class PauseUI : MonoBehaviour
{
    [Header("Panel de Pausa")]
    [SerializeField] private GameObject pausePanel;

    [Header("Botones")]
    [SerializeField] private Button hudPauseButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;

    [Header("Referencias")]
    [SerializeField] private GameManager gameManager;

    private bool isSubscribed = false;

    private void Awake()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        if (hudPauseButton != null)
        {
            hudPauseButton.onClick.AddListener(HandleHudPauseClicked);
        }

        if (resumeButton != null)
        {
            resumeButton.onClick.AddListener(HandleResumeClicked);
        }

        if (restartButton != null)
        {
            restartButton.onClick.AddListener(HandleRestartClicked);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.AddListener(HandleMainMenuClicked);
        }
    }

    private void Start()
    {
        if (gameManager == null)
        {
            gameManager = GameManager.Instance;
        }

        SubscribeToEvents();
    }

    private void OnDestroy()
    {
        UnsubscribeFromEvents();

        if (hudPauseButton != null)
        {
            hudPauseButton.onClick.RemoveListener(HandleHudPauseClicked);
        }

        if (resumeButton != null)
        {
            resumeButton.onClick.RemoveListener(HandleResumeClicked);
        }

        if (restartButton != null)
        {
            restartButton.onClick.RemoveListener(HandleRestartClicked);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.RemoveListener(HandleMainMenuClicked);
        }
    }

    private void SubscribeToEvents()
    {
        if (isSubscribed || gameManager == null)
        {
            return;
        }

        gameManager.OnPauseChanged += HandlePauseChanged;
        isSubscribed = true;
    }

    private void UnsubscribeFromEvents()
    {
        if (!isSubscribed || gameManager == null)
        {
            return;
        }

        gameManager.OnPauseChanged -= HandlePauseChanged;
        isSubscribed = false;
    }

    private void HandlePauseChanged(bool isPaused)
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(isPaused);
        }
    }

    private void HandleHudPauseClicked()
    {
        if (gameManager != null)
        {
            gameManager.PauseGame();
        }
    }

    private void HandleResumeClicked()
    {
        if (gameManager != null)
        {
            gameManager.ResumeGame();
        }
    }

    private void HandleRestartClicked()
    {
        if (gameManager != null)
        {
            gameManager.RestartGame();
        }
    }

    private void HandleMainMenuClicked()
    {
        if (gameManager != null)
        {
            gameManager.LoadMainMenu();
        }
    }
}