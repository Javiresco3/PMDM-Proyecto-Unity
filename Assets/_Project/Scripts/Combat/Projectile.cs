using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    [Header("Estadísticas Base")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float hitDistance = 0.15f;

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
        if (target != null && target.TryGetComponent(out EnemyHealth enemyHealth))
        {
            enemyHealth.TakeDamage(totalDamage);
        }

        Destroy(gameObject);
    }
}