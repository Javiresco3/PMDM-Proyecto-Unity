using System.Collections;
using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
public class EnemyHitFlash : MonoBehaviour
{
    [Header("Configuración de Parpadeo")]
    [SerializeField] private SpriteRenderer targetRenderer;
    [SerializeField] private Color flashColor = new Color(1f, 0.35f, 0.35f, 1f);
    [SerializeField] private float flashDuration = 0.08f;

    private EnemyHealth enemyHealth;
    private Color originalColor = Color.white;
    private WaitForSeconds flashWait;
    private Coroutine flashCoroutine;
    private int lastKnownHealth;
    private bool isSubscribed = false;

    private void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();

        if (targetRenderer == null)
        {
            targetRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (targetRenderer != null)
        {
            originalColor = targetRenderer.color;
        }

        flashWait = new WaitForSeconds(Mathf.Max(0.01f, flashDuration));
    }

    private void Start()
    {
        if (enemyHealth != null)
        {
            lastKnownHealth = enemyHealth.MaxHealth;
            enemyHealth.OnHealthChanged += HandleHealthChanged;
            isSubscribed = true;
        }
    }

    private void OnDestroy()
    {
        if (isSubscribed && enemyHealth != null)
        {
            enemyHealth.OnHealthChanged -= HandleHealthChanged;
            isSubscribed = false;
        }
    }

    private void HandleHealthChanged(int currentHealth, int maxHealth)
    {
        if (currentHealth < lastKnownHealth && currentHealth > 0 && targetRenderer != null)
        {
            if (flashCoroutine != null)
            {
                StopCoroutine(flashCoroutine);
            }

            flashCoroutine = StartCoroutine(FlashRoutine());
        }

        lastKnownHealth = currentHealth;
    }

    private IEnumerator FlashRoutine()
    {
        targetRenderer.color = flashColor;
        yield return flashWait;

        if (targetRenderer != null)
        {
            targetRenderer.color = originalColor;
        }

        flashCoroutine = null;
    }
}