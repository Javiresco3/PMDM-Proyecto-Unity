using System;
using UnityEngine;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance { get; private set; }

    [System.Serializable]
    public class TowerBlueprint
    {
        [SerializeField] private string towerName = "Esbirro Básico";
        [SerializeField] private Tower towerPrefab;
        [SerializeField] private int cost = 50;

        public string TowerName => towerName;
        public Tower TowerPrefab => towerPrefab;
        public int Cost => cost;
    }

    [Header("Catálogo de Torres")]
    [SerializeField] private TowerBlueprint[] availableTowers;
    [SerializeField] private Transform towersContainer;

    private int selectedTowerIndex = 0;

    public event Action<Tower, TowerSlot> OnTowerBuilt;
    public event Action<int> OnSelectedTowerChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (availableTowers != null && availableTowers.Length > 0)
        {
            SelectTowerByIndex(0);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public TowerBlueprint SelectedTower
    {
        get
        {
            if (availableTowers == null || selectedTowerIndex < 0 || selectedTowerIndex >= availableTowers.Length)
            {
                return null;
            }

            return availableTowers[selectedTowerIndex];
        }
    }

    public bool CanBuild
    {
        get
        {
            TowerBlueprint current = SelectedTower;
            return current != null && current.TowerPrefab != null;
        }
    }

    public TowerBlueprint[] AvailableTowers => availableTowers;
    public int SelectedTowerIndex => selectedTowerIndex;

    public bool HasEnoughGold()
    {
        if (!CanBuild || EconomyManager.Instance == null)
        {
            return false;
        }

        return EconomyManager.Instance.CanAfford(SelectedTower.Cost);
    }

    public void SelectTowerByIndex(int index)
    {
        if (availableTowers == null || index < 0 || index >= availableTowers.Length)
        {
            return;
        }

        selectedTowerIndex = index;

        if (TowerSelectionManager.Instance != null)
        {
            TowerSelectionManager.Instance.DeselectTower();
        }

        OnSelectedTowerChanged?.Invoke(selectedTowerIndex);
    }

    public bool BuildTowerOn(TowerSlot slot)
    {
        if (slot == null || slot.IsOccupied || !CanBuild || EconomyManager.Instance == null)
        {
            return false;
        }

        TowerBlueprint current = SelectedTower;
        if (!EconomyManager.Instance.SpendGold(current.Cost))
        {
            return false;
        }

        Tower newTower = Instantiate(current.TowerPrefab, slot.GetBuildPosition(), Quaternion.identity, towersContainer);
        newTower.InitializeCost(current.Cost);
        slot.SetOccupied(newTower);
        OnTowerBuilt?.Invoke(newTower, slot);

        return true;
    }

    public bool BuildTowerAtPosition(Vector3 buildPosition)
    {
        if (!CanBuild || EconomyManager.Instance == null)
        {
            return false;
        }

        TowerBlueprint current = SelectedTower;
        if (!EconomyManager.Instance.SpendGold(current.Cost))
        {
            return false;
        }

        Tower newTower = Instantiate(current.TowerPrefab, buildPosition, Quaternion.identity, towersContainer);
        newTower.InitializeCost(current.Cost);
        OnTowerBuilt?.Invoke(newTower, null);

        return true;
    }
}