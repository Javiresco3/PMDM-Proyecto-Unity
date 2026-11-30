using System;
using UnityEngine;

public class TowerSelectionManager : MonoBehaviour
{
    public static TowerSelectionManager Instance { get; private set; }

    [Header("Referencias Visuales")]
    [SerializeField] private TowerRangeIndicator rangeIndicator;

    private Tower selectedTower;

    public event Action<Tower> OnTowerSelected;
    public event Action<Tower> OnTowerUpgraded;
    public event Action OnTowerDeselected;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public Tower SelectedTower => selectedTower;
    public bool HasSelection => selectedTower != null;

    public void SelectTower(Tower tower)
    {
        if (tower == null)
        {
            DeselectTower();
            return;
        }

        selectedTower = tower;

        if (rangeIndicator != null)
        {
            rangeIndicator.ShowRange(selectedTower.transform.position, selectedTower.AttackRange);
        }

        OnTowerSelected?.Invoke(selectedTower);
    }

    public void DeselectTower()
    {
        if (selectedTower == null)
        {
            if (rangeIndicator != null)
            {
                rangeIndicator.Hide();
            }

            return;
        }

        selectedTower = null;

        if (rangeIndicator != null)
        {
            rangeIndicator.Hide();
        }

        OnTowerDeselected?.Invoke();
    }

    public bool UpgradeSelectedTower()
    {
        if (selectedTower == null)
        {
            return false;
        }

        if (!selectedTower.TryUpgrade())
        {
            return false;
        }

        if (rangeIndicator != null)
        {
            rangeIndicator.ShowRange(selectedTower.transform.position, selectedTower.AttackRange);
        }

        OnTowerUpgraded?.Invoke(selectedTower);
        return true;
    }

    public void SellSelectedTower()
    {
        if (selectedTower == null)
        {
            return;
        }

        int refund = selectedTower.GetSellValue();
        Tower towerToDestroy = selectedTower;

        DeselectTower();

        if (EconomyManager.Instance != null)
        {
            EconomyManager.Instance.AddGold(refund);
        }

        Destroy(towerToDestroy.gameObject);
    }
}