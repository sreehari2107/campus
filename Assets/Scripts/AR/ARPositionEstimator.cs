using UnityEngine;

// ============================================================
// ARPositionEstimator — Keeps track of the user's estimated position
// Part of: CampusAR Navigator
// ============================================================
public class ARPositionEstimator : MonoBehaviour
{
    public static ARPositionEstimator Instance { get; private set; }
    public Vector3 estimatedWorldPosition { get; private set; }
    public bool hasPosition { get; private set; }
    public int lastKnownNodeId { get; private set; }

#if UNITY_EDITOR
    [Header("Editor Simulation")]
    [SerializeField] private bool simulatePositionInEditor = true;
    [SerializeField] private int simulatedStartNodeId = 0;
    [SerializeField] private bool autoWalkAlongPath = false;
#endif

    private Camera mainCamera;
    private Vector3 positionOffset = Vector3.zero;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        mainCamera = Camera.main;
    }

    private void Start()
    {
#if UNITY_EDITOR
        if (simulatePositionInEditor && WaypointGraph.Instance != null)
        {
            var startNode = WaypointGraph.Instance.GetNode(simulatedStartNodeId);
            if (startNode != null)
                SetPositionFromMarker(Vector3.zero, simulatedStartNodeId);
        }
#endif
        // Fallback: if no marker scanned after 4 seconds
        // assume user is at entrance (node 0)
        Invoke("FallbackToEntrance", 4f);
    }

    /// <summary>
    /// If no marker has been scanned after 4 seconds, assume entrance.
    /// </summary>
    private void FallbackToEntrance()
    {
        if (!hasPosition)
        {
            Debug.Log("[POS] No marker scanned — falling back to entrance (node 0)");
            SetPositionFromMarker(Vector3.zero, 0);
        }
        else
        {
            Debug.Log("[POS] Marker already scanned — skipping fallback");
        }
    }

    private void Update()
    {
        if (hasPosition && mainCamera != null)
            UpdateFromARCamera(mainCamera.transform);
    }

    /// <summary>
    /// Calibrates the user's world position using a scanned AR marker.
    /// Also recalculates navigation path and redraws arrows.
    /// </summary>
    public void SetPositionFromMarker(Vector3 markerPos, int nodeId)
    {
        estimatedWorldPosition = markerPos;
        hasPosition = true;
        lastKnownNodeId = nodeId;

        if (NavigationManager.Instance != null)
        {
            NavigationManager.Instance.userCurrentNodeId = nodeId;

            // Find destination
            string dest = null;

            if (!string.IsNullOrEmpty(
                NavigationManager.Instance.selectedRoomId))
                dest = NavigationManager.Instance.selectedRoomId;
            else if (AppStateManager.Instance != null &&
                     !string.IsNullOrEmpty(
                         AppStateManager.Instance.selectedRoomId))
                dest = AppStateManager.Instance.selectedRoomId;
            else
                dest = "CAFE"; // final fallback

            // Recalculate path from new position
            NavigationManager.Instance.SetDestination(dest);

            Debug.Log($"[POS] Position set. Node:{nodeId} Dest:{dest}");

            // Redraw arrows 0.3s later (after path is calculated)
            Invoke("RedrawArrows", 0.3f);
        }
    }

    /// <summary>
    /// Forces ARArrowController to redraw arrows on current path.
    /// </summary>
    private void RedrawArrows()
    {
        if (ARArrowController.Instance == null)
        {
            Debug.LogWarning("[POS] ARArrowController.Instance is null");
            return;
        }

        var path = NavigationManager.Instance?.currentPath;
        if (path != null && path.Count > 0)
        {
            ARArrowController.Instance.DrawPath(path);
            Debug.Log($"[POS] Redrawn arrows. Path nodes: {path.Count}");
        }
        else
        {
            Debug.LogWarning("[POS] Path empty — cannot redraw arrows");
        }
    }

    /// <summary>
    /// Updates the estimated position using device AR tracking.
    /// </summary>
    public void UpdateFromARCamera(Transform arCameraTransform)
    {
#if UNITY_EDITOR
        if (simulatePositionInEditor) return;
#endif
        estimatedWorldPosition = arCameraTransform.position + positionOffset;
    }

    /// <summary>
    /// Returns the currently estimated real-world map position.
    /// </summary>
    public Vector3 GetEstimatedPosition()
    {
        return estimatedWorldPosition;
    }
}