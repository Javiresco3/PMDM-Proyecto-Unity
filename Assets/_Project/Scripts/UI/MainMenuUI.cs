using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [Header("Configuración de Escena")]
    [SerializeField] private string firstLevelSceneName = "Level_01";

    [Header("Botones Principales")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button controlsButton;
    [SerializeField] private Button quitButton;

    [Header("Panel de Controles (Opcional)")]
    [SerializeField] private GameObject controlsPanel;
    [SerializeField] private Button closeControlsButton;

    private void Awake()
    {
        Time.timeScale = 1f;

        if (controlsPanel != null)
        {
            controlsPanel.SetActive(false);
        }

        if (playButton != null)
        {
            playButton.onClick.AddListener(HandlePlayClicked);
        }

        if (controlsButton != null)
        {
            controlsButton.onClick.AddListener(HandleOpenControlsClicked);
        }

        if (closeControlsButton != null)
        {
            closeControlsButton.onClick.AddListener(HandleCloseControlsClicked);
        }

        if (quitButton != null)
        {
            quitButton.onClick.AddListener(HandleQuitClicked);
        }
    }

    private void OnDestroy()
    {
        if (playButton != null)
        {
            playButton.onClick.RemoveListener(HandlePlayClicked);
        }

        if (controlsButton != null)
        {
            controlsButton.onClick.RemoveListener(HandleOpenControlsClicked);
        }

        if (closeControlsButton != null)
        {
            closeControlsButton.onClick.RemoveListener(HandleCloseControlsClicked);
        }

        if (quitButton != null)
        {
            quitButton.onClick.RemoveListener(HandleQuitClicked);
        }
    }

    private void HandlePlayClicked()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(firstLevelSceneName);
    }

    private void HandleOpenControlsClicked()
    {
        if (controlsPanel != null)
        {
            controlsPanel.SetActive(true);
        }
    }

    private void HandleCloseControlsClicked()
    {
        if (controlsPanel != null)
        {
            controlsPanel.SetActive(false);
        }
    }

    private void HandleQuitClicked()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}