using UnityEngine;

public class Tower : MonoBehaviour
{
    [Header("Identidad y Economía")]
    [SerializeField] private string towerDisplayName = "Esbirro Básico";
    [SerializeField] private int baseCost = 50;
    [SerializeField, Range(0.1f, 1f)] private float sellRefundRatio = 0.7f;

    [Header("Combate Base")]
    [SerializeField] private float attackRange = 2.6f;
    [SerializeField] private float fireRate = 1.0f;
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private LayerMask enemyLayer;

    [Header("Sistema de Mejoras")]
    [SerializeField] private int maxLevel = 3;
    [SerializeField] private int upgradeBaseCost = 45;
    [SerializeField] private float upgradeCostMultiplier = 1.5f;
    [SerializeField] private float rangeBonusPerLevel = 0.35f;
    [SerializeField] private float fireRateBonusPerLevel = 0.25f;
    [SerializeField] private int damageBonusPerLevel = 1;

    [Header("Visual y Animación")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private bool spriteFacesRight = true;
    [SerializeField] private Animator animator;
    [SerializeField] private string attackTriggerName = "Attack";

    private ContactFilter2D enemyFilter;
    private readonly Collider2D[] hitBuffer = new Collider2D[16];
    private Transform currentTarget;
    private float fireCooldown = 0f;
    private int currentLevel = 1;
    private int bonusDamage = 0;
    private int totalInvestedGold = 0;
    private int attackTriggerHash;

    private void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        attackTriggerHash = Animator.StringToHash(attackTriggerName);
        totalInvestedGold = baseCost;
        ConfigureFilter();
    }

    private void OnValidate()
    {
        ConfigureFilter();
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            return;
        }

        if (fireCooldown > 0f)
        {
            fireCooldown -= Time.deltaTime;
        }

        UpdateTarget();

        if (currentTarget != null)
        {
            FaceTarget(currentTarget.position);

            if (fireCooldown <= 0f)
            {
                Shoot();
                fireCooldown = fireRate > 0f ? (1f / fireRate) : 1f;
            }
        }
    }

    public string TowerDisplayName => towerDisplayName;
    public int CurrentLevel => currentLevel;
    public int MaxLevel => maxLevel;
    public bool IsMaxLevel => currentLevel >= maxLevel;
    public float AttackRange => attackRange;
    public float FireRate => fireRate;
    public int BonusDamage => bonusDamage;

    public void InitializeCost(int purchaseCost)
    {
        baseCost = purchaseCost;
        totalInvestedGold = purchaseCost;
    }

    public int GetUpgradeCost()
    {
        if (IsMaxLevel)
        {
            return 0;
        }

        float scaledCost = upgradeBaseCost * Mathf.Pow(upgradeCostMultiplier, currentLevel - 1);
        return Mathf.RoundToInt(scaledCost);
    }

    public int GetSellValue()
    {
        return Mathf.Max(1, Mathf.RoundToInt(totalInvestedGold * sellRefundRatio));
    }

    public bool TryUpgrade()
    {
        if (IsMaxLevel || EconomyManager.Instance == null)
        {
            return false;
        }

        int cost = GetUpgradeCost();
        if (!EconomyManager.Instance.SpendGold(cost))
        {
            return false;
        }

        currentLevel++;
        totalInvestedGold += cost;
        attackRange += rangeBonusPerLevel;
        fireRate += fireRateBonusPerLevel;
        bonusDamage += damageBonusPerLevel;

        return true;
    }

    private void ConfigureFilter()
    {
        enemyFilter = new ContactFilter2D();
        enemyFilter.SetLayerMask(enemyLayer);
        enemyFilter.useTriggers = true;
    }

    private void UpdateTarget()
    {
        if (currentTarget != null)
        {
            float distance = Vector2.Distance(transform.position, currentTarget.position);
            if (distance <= attackRange && currentTarget.gameObject.activeInHierarchy)
            {
                return;
            }

            currentTarget = null;
        }

        int hits = Physics2D.OverlapCircle(transform.position, attackRange, enemyFilter, hitBuffer);
        float shortestDistance = Mathf.Infinity;
        Transform nearestEnemy = null;

        for (int i = 0; i < hits; i++)
        {
            Collider2D col = hitBuffer[i];
            if (col == null)
            {
                continue;
            }

            float dist = Vector2.Distance(transform.position, col.transform.position);
            if (dist < shortestDistance)
            {
                shortestDistance = dist;
                nearestEnemy = col.transform;
            }
        }

        currentTarget = nearestEnemy;
    }

    private void FaceTarget(Vector3 targetPosition)
    {
        if (spriteRenderer == null)
        {
            return;
        }

        float deltaX = targetPosition.x - transform.position.x;

        // Evita parpadeos si el enemigo está justo en la misma vertical
        if (Mathf.Abs(deltaX) < 0.05f)
        {
            return;
        }

        bool targetIsToTheLeft = deltaX < 0f;
        spriteRenderer.flipX = spriteFacesRight ? targetIsToTheLeft : !targetIsToTheLeft;
    }

    private void Shoot()
    {
        if (projectilePrefab == null || currentTarget == null)
        {
            return;
        }

        if (animator != null && animator.runtimeAnimatorController != null)
        {
            animator.SetTrigger(attackTriggerHash);
        }

        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
        Projectile projectile = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
        projectile.SetTarget(currentTarget);
        projectile.AddBonusDamage(bonusDamage);
    }
}