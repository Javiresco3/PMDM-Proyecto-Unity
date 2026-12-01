using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    [Header("Estadísticas Base")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float hitDistance = 0.15f;

    [Header("Efectos Visuales")]
    [SerializeField] private GameObject hitEffectPrefab;

    private Rigidbody2D rb;
    private Transform target;
    private int totalDamage;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        totalDamage = damage;
    }

    private void FixedUpdate()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector2 currentPos = rb.position;
        Vector2 targetPos = target.position;
        Vector2 nextPos = Vector2.MoveTowards(currentPos, targetPos, speed * Time.fixedDeltaTime);
        rb.MovePosition(nextPos);

        if (Vector2.Distance(nextPos, targetPos) <= hitDistance)
        {
            HitTarget();
        }
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    public void AddBonusDamage(int bonusDamage)
    {
        totalDamage = Mathf.Max(1, damage + bonusDamage);
    }

    private void HitTarget()
    {
        if (target != null)
        {
            if (hitEffectPrefab != null)
            {
                Vector3 effectPos = new Vector3(target.position.x, target.position.y, 0f);
                GameObject effectInstance = Instantiate(hitEffectPrefab, effectPos, Quaternion.identity);

                if (effectInstance.TryGetComponent(out TimedEffect timedEffect))
                {
                    timedEffect.SetFollowTarget(target);
                }
            }

            if (target.TryGetComponent(out EnemyHealth enemyHealth))
            {
                enemyHealth.TakeDamage(totalDamage);
            }
        }

        Destroy(gameObject);
    }
}