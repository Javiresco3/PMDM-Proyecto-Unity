using UnityEngine;

public class TimedEffect : MonoBehaviour
{
    [Header("Duración y Posición")]
    [SerializeField] private float lifetime = 0.35f;
    [SerializeField] private Vector3 followOffset = new Vector3(0f, 0.45f, 0f);

    private Transform followTarget;

    private void Start()
    {
        Destroy(gameObject, Mathf.Max(0.05f, lifetime));
    }

    private void Update()
    {
        if (followTarget != null)
        {
            UpdatePosition();
        }
    }

    public void SetFollowTarget(Transform target)
    {
        followTarget = target;

        if (followTarget != null)
        {
            UpdatePosition();
        }
    }

    private void UpdatePosition()
    {
        Vector3 targetPos = followTarget.position + followOffset;
        transform.position = new Vector3(targetPos.x, targetPos.y, 0f);
    }
}