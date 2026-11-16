using UnityEngine;
using UnityEngine.EventSystems;

public class FreeBuildController : MonoBehaviour
{
    [Header("Ajuste a Cuadrícula (Grid Snap)")]
    [SerializeField] private bool snapToGrid = true;
    [SerializeField] private float cellSize = 1f;
    [SerializeField] private Vector2 gridOffset = Vector2.zero;

    [Header("Capas de Colisión")]
    [SerializeField] private LayerMask blockedLayers;

    [Header("Radio de Ocupación de la Torre")]
    [SerializeField] private float placementRadius = 0.4f;

    [Header("Previsualización Visual")]
    [SerializeField] private SpriteRenderer placementIndicator;
    [SerializeField] private Color validPlacementColor = new Color(0.2f, 1f, 0.2f, 0.45f);
    [SerializeField] private Color invalidPlacementColor = new Color(1f, 0.2f, 0.2f, 0.45f);

    [Header("Referencias")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private BuildManager buildManager;

    private ContactFilter2D blockedFilter;
    private readonly Collider2D[] overlapResults = new Collider2D[1];

    private void Awake()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        ConfigureFilter();
    }

    private void OnValidate()
    {
        ConfigureFilter();
    }

    private void ConfigureFilter()
    {
        blockedFilter = new ContactFilter2D();
        blockedFilter.SetLayerMask(blockedLayers);
        blockedFilter.useTriggers = true;
    }

    private void Start()
    {
        if (buildManager == null)
        {
            buildManager = BuildManager.Instance;
        }
    }

    private void Update()
    {
        if (mainCamera == null || buildManager == null)
        {
            return;
        }

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            SetIndicatorVisible(false);
            return;
        }

        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            SetIndicatorVisible(false);
            return;
        }

        Vector3 mouseScreenPos = Input.mousePosition;
        mouseScreenPos.z = Mathf.Abs(mainCamera.transform.position.z);
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(mouseScreenPos);
        worldPos.z = 0f;

        Vector3 targetPos = snapToGrid ? SnapToGrid(worldPos) : worldPos;

        bool isPositionValid = IsPlacementValid(targetPos);
        bool canAfford = buildManager.HasEnoughGold();
        bool canBuildHere = isPositionValid && canAfford;

        UpdateIndicator(targetPos, canBuildHere);

        if (Input.GetMouseButtonDown(0) && canBuildHere)
        {
            buildManager.BuildTowerAtPosition(targetPos);
        }
    }

    private Vector3 SnapToGrid(Vector3 rawWorldPos)
    {
        if (cellSize <= 0f)
        {
            return rawWorldPos;
        }

        float snappedX = Mathf.Round((rawWorldPos.x - gridOffset.x) / cellSize) * cellSize + gridOffset.x;
        float snappedY = Mathf.Round((rawWorldPos.y - gridOffset.y) / cellSize) * cellSize + gridOffset.y;

        return new Vector3(snappedX, snappedY, 0f);
    }

    private bool IsPlacementValid(Vector2 position)
    {
        int hits = Physics2D.OverlapCircle(position, placementRadius, blockedFilter, overlapResults);
        return hits == 0;
    }

    private void UpdateIndicator(Vector3 position, bool isValid)
    {
        if (placementIndicator == null)
        {
            return;
        }

        if (!placementIndicator.gameObject.activeSelf)
        {
            placementIndicator.gameObject.SetActive(true);
        }

        placementIndicator.transform.position = position;
        placementIndicator.color = isValid ? validPlacementColor : invalidPlacementColor;
    }

    private void SetIndicatorVisible(bool visible)
    {
        if (placementIndicator != null && placementIndicator.gameObject.activeSelf != visible)
        {
            placementIndicator.gameObject.SetActive(visible);
        }
    }
}