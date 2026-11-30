using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TowerActionUI : MonoBehaviour
{
    [Header("Panel Principal")]
    [SerializeField] private GameObject inspectorPanel;

    [Header("Textos Informativos")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text statsText;
    [SerializeField] private TMP_Text upgradeButtonText;
    [SerializeField] private TMP_Text sellButtonText;

    [Header("Botones de Acción")]
    [SerializeField] private Button upgradeButton;
    [SerializeField] private Button sellButton;
    [SerializeField] private Button closeButton;

    [Header("Referencias")]
    [SerializeField] private TowerSelectionManager selectionManager;
    [SerializeField] private EconomyManager economyManager;

    private Tower inspectedTower;
    private bool isSubscribed = false;

    private void Awake()
    {
        if (inspectorPanel != null)
        {
            inspectorPanel.SetActive(false);
        }

        if (upgradeButton != null)
        {
            upgradeButton.onClick.AddListener(HandleUpgradeClicked);
        }

        if (sellButton != null)
        {
            sellButton.onClick.AddListener(HandleSellClicked);
        }

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(HandleCloseClicked);
        }
    }

    private void Start()
    {
        if (selectionManager == null)
        {
            selectionManager = TowerSelectionManager.Instance;
        }

        if (economyManager == null)
        {
            economyManager = EconomyManager.Instance;
        }

        SubscribeToEvents();
    }

    private void OnDestroy()
    {
        UnsubscribeFromEvents();

        if (upgradeButton != null)
        {
            upgradeButton.onClick.RemoveListener(HandleUpgradeClicked);
        }

        if (sellButton != null)
        {
            sellButton.onClick.RemoveListener(HandleSellClicked);
        }

        if (closeButton != null)
        {
            closeButton.onClick.RemoveListener(HandleCloseClicked);
        }
    }

    private void SubscribeToEvents()
    {
        if (isSubscribed)
        {
            return;
        }

        if (selectionManager != null)
        {
            selectionManager.OnTowerSelected += HandleTowerSelected;
            selectionManager.OnTowerUpgraded += HandleTowerUpgraded;
            selectionManager.OnTowerDeselected += HandleTowerDeselected;
        }

        if (economyManager != null)
        {
            economyManager.OnGoldChanged += HandleGoldChanged;
        }

        isSubscribed = true;
    }

    private void UnsubscribeFromEvents()
    {
        if (!isSubscribed)
        {
            return;
        }

        if (selectionManager != null)
        {
            selectionManager.OnTowerSelected -= HandleTowerSelected;
            selectionManager.OnTowerUpgraded -= HandleTowerUpgraded;
            selectionManager.OnTowerDeselected -= HandleTowerDeselected;
        }

        if (economyManager != null)
        {
            economyManager.OnGoldChanged -= HandleGoldChanged;
        }

        isSubscribed = false;
    }

    private void HandleTowerSelected(Tower tower)
    {
        inspectedTower = tower;

        if (inspectorPanel != null)
        {
            inspectorPanel.SetActive(inspectedTower != null);
        }

        RefreshUI();
    }

    private void HandleTowerUpgraded(Tower tower)
    {
        inspectedTower = tower;
        RefreshUI();
    }

    private void HandleTowerDeselected()
    {
        inspectedTower = null;

        if (inspectorPanel != null)
        {
            inspectorPanel.SetActive(false);
        }
    }

    private void HandleGoldChanged(int currentGold)
    {
        if (inspectedTower != null)
        {
            RefreshUpgradeButton(currentGold);
        }
    }

    private void RefreshUI()
    {
        if (inspectedTower == null)
        {
            return;
        }

        if (titleText != null)
        {
            titleText.text = $"{inspectedTower.TowerDisplayName} (Nvl. {inspectedTower.CurrentLevel}/{inspectedTower.MaxLevel})";
        }

        if (statsText != null)
        {
            statsText.text = $"Alcance: {inspectedTower.AttackRange:F1}  |  Cadencia: {inspectedTower.FireRate:F2}/s  |  Daño extra: +{inspectedTower.BonusDamage}";
        }

        if (sellButtonText != null)
        {
            sellButtonText.text = $"Vender (+{inspectedTower.GetSellValue()})";
        }

        int currentGold = economyManager != null ? economyManager.CurrentGold : 0;
        RefreshUpgradeButton(currentGold);
    }

    private void RefreshUpgradeButton(int currentGold)
    {
        if (inspectedTower == null)
        {
            return;
        }

        if (inspectedTower.IsMaxLevel)
        {
            if (upgradeButtonText != null)
            {
                upgradeButtonText.text = "Nivel Máx.";
            }

            if (upgradeButton != null)
            {
                upgradeButton.interactable = false;
            }
        }
        else
        {
            int upgradeCost = inspectedTower.GetUpgradeCost();

            if (upgradeButtonText != null)
            {
                upgradeButtonText.text = $"Mejorar ({upgradeCost})";
            }

            if (upgradeButton != null)
            {
                upgradeButton.interactable = currentGold >= upgradeCost;
            }
        }
    }

    private void HandleUpgradeClicked()
    {
        if (selectionManager != null)
        {
            selectionManager.UpgradeSelectedTower();
        }
    }

    private void HandleSellClicked()
    {
        if (selectionManager != null)
        {
            selectionManager.SellSelectedTower();
        }
    }

    private void HandleCloseClicked()
    {
        if (selectionManager != null)
        {
            selectionManager.DeselectTower();
        }
    }
}