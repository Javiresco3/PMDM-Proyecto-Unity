using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class TowerRangeIndicator : MonoBehaviour
{
    [Header("Configuración Visual del Círculo")]
    [SerializeField] private int segments = 48;
    [SerializeField] private float lineWidth = 0.06f;
    [SerializeField] private Color rangeColor = new Color(0.25f, 0.85f, 1f, 0.8f);
    [SerializeField] private string sortingLayerName = "Gameplay";
    [SerializeField] private int sortingOrder = 5;

    private LineRenderer lineRenderer;
    private Vector3[] circlePoints;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();

        int safeSegments = Mathf.Max(12, segments);
        circlePoints = new Vector3[safeSegments];

        lineRenderer.useWorldSpace = true;
        lineRenderer.loop = true;
        lineRenderer.positionCount = safeSegments;
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        lineRenderer.startColor = rangeColor;
        lineRenderer.endColor = rangeColor;
        lineRenderer.sortingLayerName = sortingLayerName;
        lineRenderer.sortingOrder = sortingOrder;
        lineRenderer.enabled = false;
    }

    public void ShowRange(Vector3 centerPosition, float radius)
    {
        if (lineRenderer == null || circlePoints == null)
        {
            return;
        }

        int count = circlePoints.Length;
        float angleStep = (Mathf.PI * 2f) / count;

        for (int i = 0; i < count; i++)
        {
            float angle = i * angleStep;
            float x = centerPosition.x + Mathf.Cos(angle) * radius;
            float y = centerPosition.y + Mathf.Sin(angle) * radius;
            circlePoints[i] = new Vector3(x, y, 0f);
        }

        lineRenderer.SetPositions(circlePoints);
        lineRenderer.enabled = true;
    }

    public void Hide()
    {
        if (lineRenderer != null && lineRenderer.enabled)
        {
            lineRenderer.enabled = false;
        }
    }
}