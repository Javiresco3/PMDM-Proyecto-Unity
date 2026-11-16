using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TowerSelectorUI : MonoBehaviour
{
    [System.Serializable]
    public class TowerButtonSlot
    {
        [SerializeField] private Button button;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private TMP_Text labelText;

        public Button Button => button;
        public Image BackgroundImage => backgroundImage;
        public TMP_Text LabelText => labelText;
    }

    [Header("Botones de Selección (Orden igual a BuildManager)")]
    [SerializeField] private TowerButtonSlot[] buttonSlots;

    [Header("Colores de Estado")]
    [SerializeField] private Color selectedColor = new Color(0.35f, 0.75f, 0.35f, 1f);
    [SerializeField] private Color normalColor = new Color(0.18f, 0.16f, 0.24f, 0.95f);

    [Header("Referencias")]
    [SerializeField] private BuildManager buildManager;

    private bool isSubscribed = false;

    private void Awake()
    {
        if (buttonSlots == null)
        {
            return;
        }

        for (int i = 0; i < buttonSlots.Length; i++)
        {
            TowerButtonSlot slot = buttonSlots[i];
            if (slot != null && slot.Button != null)
            {
                int capturedIndex = i;
                slot.Button.onClick.AddListener(() => HandleButtonClicked(capturedIndex));
            }
        }
    }

    private void Start()
    {
        if (buildManager == null)
        {
            buildManager = BuildManager.Instance;
        }

        SubscribeToEvents();
        RefreshLabels();

        if (buildManager != null)
        {
            UpdateSelectionVisuals(buildManager.SelectedTowerIndex);
        }
    }

    private void OnDestroy()
    {
        UnsubscribeFromEvents();

        if (buttonSlots != null)
        {
            for (int i = 0; i < buttonSlots.Length; i++)
            {
                TowerButtonSlot slot = buttonSlots[i];
                if (slot != null && slot.Button != null)
                {
                    slot.Button.onClick.RemoveAllListeners();
                }
            }
        }
    }

    private void SubscribeToEvents()
    {
        if (isSubscribed || buildManager == null)
        {
            return;
        }

        buildManager.OnSelectedTowerChanged += UpdateSelectionVisuals;
        isSubscribed = true;
    }

    private void UnsubscribeFromEvents()
    {
        if (!isSubscribed || buildManager == null)
        {
            return;
        }

        buildManager.OnSelectedTowerChanged -= UpdateSelectionVisuals;
        isSubscribed = false;
    }

    private void HandleButtonClicked(int index)
    {
        if (buildManager != null)
        {
            buildManager.SelectTowerByIndex(index);
        }
    }

    private void RefreshLabels()
    {
        if (buildManager == null || buildManager.AvailableTowers == null || buttonSlots == null)
        {
            return;
        }

        BuildManager.TowerBlueprint[] towers = buildManager.AvailableTowers;
        int count = Mathf.Min(buttonSlots.Length, towers.Length);

        for (int i = 0; i < count; i++)
        {
            TowerButtonSlot slot = buttonSlots[i];
            BuildManager.TowerBlueprint blueprint = towers[i];

            if (slot != null && slot.LabelText != null && blueprint != null)
            {
                slot.LabelText.text = $"{blueprint.TowerName}\n({blueprint.Cost} oro)";
            }
        }
    }

    private void UpdateSelectionVisuals(int selectedIndex)
    {
        if (buttonSlots == null)
        {
            return;
        }

        for (int i = 0; i < buttonSlots.Length; i++)
        {
            TowerButtonSlot slot = buttonSlots[i];
            if (slot != null && slot.BackgroundImage != null)
            {
                slot.BackgroundImage.color = (i == selectedIndex) ? selectedColor : normalColor;
            }
        }
    }
}