using UnityEngine;

public class GameFeelManager : MonoBehaviour
{
    [Header("Prefabs de Feedback")]
    [SerializeField] private GameObject summonEffectPrefab;
    [SerializeField] private FloatingText floatingTextPrefab;

    [Header("Colores y Escala de Textos Flotantes")]
    [SerializeField] private Color runeRewardColor = new Color(1f, 0.84f, 0f, 1f);
    [SerializeField] private Color enemyRewardColor = new Color(1f, 0.88f, 0.35f, 1f);
    [SerializeField] private Color upgradeColor = new Color(0.3f, 0.95f, 0.45f, 1f);
    [SerializeField] private float enemyTextScale = 0.8f;

    [Header("Referencias")]
    [SerializeField] private BuildManager buildManager;
    [SerializeField] private TowerSelectionManager towerSelectionManager;
    [SerializeField] private RuneForgeManager runeForgeManager;
    [SerializeField] private BaseHealth monolithBase;

    private bool isSubscribed = false;

    private void Start()
    {
        if (buildManager == null)
        {
            buildManager = BuildManager.Instance;
        }

        if (towerSelectionManager == null)
        {
            towerSelectionManager = TowerSelectionManager.Instance;
        }

        if (runeForgeManager == null)
        {
            runeForgeManager = RuneForgeManager.Instance;
        }

        if (monolithBase == null)
        {
            monolithBase = BaseHealth.Instance;
        }

        SubscribeToEvents();
    }

    private void OnDestroy()
    {
        UnsubscribeFromEvents();
    }

    private void SubscribeToEvents()
    {
        if (isSubscribed)
        {
            return;
        }

        if (buildManager != null)
        {
            buildManager.OnTowerBuilt += HandleTowerBuilt;
        }

        if (towerSelectionManager != null)
        {
            towerSelectionManager.OnTowerUpgraded += HandleTowerUpgraded;
        }

        if (runeForgeManager != null)
        {
            runeForgeManager.OnSequenceCompleted += HandleRuneSequenceCompleted;
        }

        EnemyHealth.OnAnyEnemyKilled += HandleEnemyKilled;
        isSubscribed = true;
    }

    private void UnsubscribeFromEvents()
    {
        if (!isSubscribed)
        {
            return;
        }

        if (buildManager != null)
        {
            buildManager.OnTowerBuilt -= HandleTowerBuilt;
        }

        if (towerSelectionManager != null)
        {
            towerSelectionManager.OnTowerUpgraded -= HandleTowerUpgraded;
        }

        if (runeForgeManager != null)
        {
            runeForgeManager.OnSequenceCompleted -= HandleRuneSequenceCompleted;
        }

        EnemyHealth.OnAnyEnemyKilled -= HandleEnemyKilled;
        isSubscribed = false;
    }

    private void HandleTowerBuilt(Tower builtTower, TowerSlot slot)
    {
        if (builtTower != null && summonEffectPrefab != null)
        {
            Vector3 spawnPos = new Vector3(builtTower.transform.position.x, builtTower.transform.position.y, 0f);
            Instantiate(summonEffectPrefab, spawnPos, Quaternion.identity);
        }
    }

    private void HandleTowerUpgraded(Tower upgradedTower)
    {
        if (upgradedTower != null)
        {
            Vector3 textPos = upgradedTower.transform.position + new Vector3(0f, 0.55f, 0f);
            SpawnFloatingText($"¡Nivel {upgradedTower.CurrentLevel}!", textPos, upgradeColor, 1f);
        }
    }

    private void HandleRuneSequenceCompleted(int rewardAmount)
    {
        if (monolithBase != null)
        {
            Vector3 textPos = monolithBase.transform.position + new Vector3(0f, 0.85f, 0f);
            SpawnFloatingText($"+{rewardAmount} Recursos", textPos, runeRewardColor, 1f);
        }
    }

    private void HandleEnemyKilled(Vector3 deathPosition, int rewardAmount)
    {
        Vector3 textPos = deathPosition + new Vector3(0f, 0.55f, 0f);
        SpawnFloatingText($"+{rewardAmount}", textPos, enemyRewardColor, enemyTextScale);
    }

    private void SpawnFloatingText(string message, Vector3 worldPosition, Color color, float scale)
    {
        if (floatingTextPrefab == null)
        {
            return;
        }

        Vector3 cleanPos = new Vector3(worldPosition.x, worldPosition.y, 0f);
        FloatingText instance = Instantiate(floatingTextPrefab, cleanPos, Quaternion.identity);
        instance.transform.localScale = Vector3.one * scale;
        instance.Initialize(message, color);
    }
}