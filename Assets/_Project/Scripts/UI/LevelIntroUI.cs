using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelIntroUI : MonoBehaviour
{
    [Header("Panel y Controles")]
    [SerializeField] private GameObject introPanel;
    [SerializeField] private Button startButton;

    [Header("Textos de la Interfaz")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text storyText;
    [SerializeField] private TMP_Text mechanicsText;

    [Header("Contenido Configurable por Nivel")]
    [SerializeField] private string levelTitle = "Nivel 1: Sendero del Valle de Resc";
    [SerializeField, TextArea(2, 5)] private string storyContent = "Tras siglos de letargo, tu despertar ha sacudido el Valle de Resc. Las milicias humanas marchan hacia el santuario para destruir el Monolito Arcano antes de que recuperes tu antiguo poder.";
    [SerializeField, TextArea(3, 8)] private string mechanicsContent = "• Forja Rúnica (Teclas Q-W-E-R): Completa la secuencia superior derecha para generar recursos extra.\n• Invocación (Barra inferior + Clic en hierba): Despliega esbirros en casillas verdes.\n• Gestión (Clic sobre esbirro): Consulta su alcance, mejóralo o véndelo.";

    [Header("Referencias")]
    [SerializeField] private GameManager gameManager;

    private void Awake()
    {
        if (startButton != null)
        {
            startButton.onClick.AddListener(HandleStartClicked);
        }

        ApplyContent();
        ShowIntro();
    }

    private void Start()
    {
        if (gameManager == null)
        {
            gameManager = GameManager.Instance;
        }

        if (gameManager != null)
        {
            gameManager.BeginIntro();
        }
        else
        {
            Time.timeScale = 0f;
        }
    }

    private void OnDestroy()
    {
        if (startButton != null)
        {
            startButton.onClick.RemoveListener(HandleStartClicked);
        }
    }

    private void ApplyContent()
    {
        if (titleText != null && !string.IsNullOrEmpty(levelTitle))
        {
            titleText.text = levelTitle;
        }

        if (storyText != null && !string.IsNullOrEmpty(storyContent))
        {
            storyText.text = storyContent;
        }

        if (mechanicsText != null && !string.IsNullOrEmpty(mechanicsContent))
        {
            mechanicsText.text = mechanicsContent;
        }
    }

    private void ShowIntro()
    {
        if (introPanel != null)
        {
            introPanel.SetActive(true);
        }
    }

    private void HandleStartClicked()
    {
        if (introPanel != null)
        {
            introPanel.SetActive(false);
        }

        if (gameManager != null)
        {
            gameManager.EndIntro();
        }
        else
        {
            Time.timeScale = 1f;
        }
    }
}