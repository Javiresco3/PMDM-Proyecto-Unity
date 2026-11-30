using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class FreeBuildController : MonoBehaviour
{
    [Header("Ajuste a Cuadrícula (Grid Snap)")]
    [SerializeField] private bool snapToGrid = true;
    [SerializeField] private float cellSize = 1f;
    [SerializeField] private Vector2 gridOffset = Vector2.zero;

    [Header("Capas de Colisión")]
    [SerializeField] private LayerMask blockedLayers;
    [SerializeField] private LayerMask towersLayer;

    [Header("Radio de Ocupación de la Torre")]
    [SerializeField] private float placementRadius = 0.4f;

    [Header("Previsualización Visual")]
    [SerializeField] private SpriteRenderer placementIndicator;
    [SerializeField] private Color validPlacementColor = new Color(0.2f, 1f, 0.2f, 0.45f);
    [SerializeField] private Color invalidPlacementColor = new Color(1f, 0.2f, 0.2f, 0.45f);

    [Header("Referencias")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private BuildManager buildManager;
    [SerializeField] private TowerSelectionManager towerSelectionManager;

    private ContactFilter2D blockedFilter;
    private ContactFilter2D towersFilter;
    private readonly Collider2D[] overlapResults = new Collider2D[1];

    private void Awake()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        ConfigureFilters();
    }

    private void OnValidate()
    {
        ConfigureFilters();
    }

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
    }

    private void Update()
    {
        if (mainCamera == null || buildManager == null)
        {
            return;
        }

        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            SetIndicatorVisible(false);
            return;
        }

        Mouse mouse = Mouse.current;
        if (mouse == null)
        {
            return;
        }

        // Clic derecho deselecciona cualquier torre inspeccionada
        if (mouse.rightButton.wasPressedThisFrame && towerSelectionManager != null && towerSelectionManager.HasSelection)
        {
            towerSelectionManager.DeselectTower();
            return;
        }

        // Si el cursor está sobre la UI, ocultamos el indicador y no procesamos clics de tablero
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            SetIndicatorVisible(false);
            return;
        }

        Vector2 mouseScreenPos = mouse.position.ReadValue();
        float cameraDistance = Mathf.Abs(mainCamera.transform.position.z);
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(new Vector3(mouseScreenPos.x, mouseScreenPos.y, cameraDistance));
        worldPos.z = 0f;

        Vector3 targetPos = snapToGrid ? SnapToGrid(worldPos) : worldPos;

        bool isInspectingTower = towerSelectionManager != null && towerSelectionManager.HasSelection;
        bool isPositionValid = IsPlacementValid(targetPos);
        bool canAfford = buildManager.HasEnoughGold();
        bool canBuildHere = isPositionValid && canAfford;

        // Ocultamos la cuadrícula de construcción mientras se inspecciona una torre colocada
        if (isInspectingTower)
        {
            SetIndicatorVisible(false);
        }
        else
        {
            UpdateIndicator(targetPos, canBuildHere);
        }

        if (mouse.leftButton.wasPressedThisFrame)
        {
            HandleLeftClick(targetPos, canBuildHere);
        }
    }

    private void ConfigureFilters()
    {
        blockedFilter = new ContactFilter2D();
        blockedFilter.SetLayerMask(blockedLayers);
        blockedFilter.useTriggers = true;

        towersFilter = new ContactFilter2D();
        towersFilter.SetLayerMask(towersLayer);
        towersFilter.useTriggers = true;
    }

    private void HandleLeftClick(Vector3 targetPos, bool canBuildHere)
    {
        // 1. Comprobar si hemos hecho clic sobre una torre ya colocada
        Tower clickedTower = GetTowerAtPosition(targetPos);
        if (clickedTower != null && towerSelectionManager != null)
        {
            towerSelectionManager.SelectTower(clickedTower);
            return;
        }

        // 2. Si había una torre seleccionada y clicamos fuera, cerramos su panel primero
        if (towerSelectionManager != null && towerSelectionManager.HasSelection)
        {
            towerSelectionManager.DeselectTower();
            return;
        }

        // 3. Si no había selección previa y la casilla es válida, construimos
        if (canBuildHere)
        {
            buildManager.BuildTowerAtPosition(targetPos);
        }
    }

    private Tower GetTowerAtPosition(Vector2 position)
    {
        int hits = Physics2D.OverlapCircle(position, placementRadius, towersFilter, overlapResults);
        if (hits > 0 && overlapResults[0] != null && overlapResults[0].TryGetComponent(out Tower tower))
        {
            return tower;
        }

        return null;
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