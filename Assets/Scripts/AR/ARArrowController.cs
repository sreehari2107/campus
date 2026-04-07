using System.Collections.Generic;
using UnityEngine;

// ============================================================
// ARArrowController — Spawns and aligns 3D arrows along the path
// Arrows are positioned relative to AR camera for Android compatibility
// Part of: CampusAR Navigator
// ============================================================
public class ARArrowController : MonoBehaviour
{
    public static ARArrowController Instance { get; private set; }

    [SerializeField] private GameObject arrowPrefab;

    [Header("Arrow Settings")]
    public float arrowHeightAboveFloor = 1.5f;
    [SerializeField] private float arrowSpacing = 1.5f;
    [SerializeField] private float arrowScale = 0.5f;
    [SerializeField] private Color arrowColor = new Color(0f, 0.9f, 1f);
    [SerializeField] private bool showArrowsForFullPath = false;

    [Header("AR Settings")]
    [SerializeField] private float firstArrowDistance = 1.5f;
    [SerializeField] private float maxArrowDistance = 8f;

    private List<GameObject> activeArrows = new List<GameObject>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        Debug.Log($"[ARROW] Start. Prefab={arrowPrefab?.name ?? "NULL"}");

        if (NavigationManager.Instance != null)
        {
            NavigationManager.Instance.OnPathCalculated
                .AddListener(DrawPath);
            NavigationManager.Instance.OnWaypointReached
                .AddListener(OnWaypointReached);
            NavigationManager.Instance.OnNavigationCancelled
                .AddListener(ClearArrows);
            NavigationManager.Instance.OnDestinationReached
                .AddListener((s) => ClearArrows());

            // Draw immediately if path already exists
            if (NavigationManager.Instance.currentState ==
                NavigationManager.NavState.Navigating &&
                NavigationManager.Instance.currentPath != null &&
                NavigationManager.Instance.currentPath.Count > 0)
            {
                Debug.Log("[ARROW] Path already exists — drawing on Start");
                DrawPath(NavigationManager.Instance.currentPath);
            }
        }
        else
        {
            Debug.LogError("[ARROW] NavigationManager.Instance is NULL!");
        }

        // Keep checking every second until arrows appear
        InvokeRepeating("CheckAndDraw", 1f, 1f);
    }

    /// <summary>
    /// Periodically checks if arrows should be drawn.
    /// Stops once arrows are active.
    /// </summary>
    private void CheckAndDraw()
    {
        if (activeArrows.Count > 0)
        {
            CancelInvoke("CheckAndDraw");
            return;
        }

        if (NavigationManager.Instance?.currentState ==
            NavigationManager.NavState.Navigating &&
            NavigationManager.Instance.currentPath?.Count > 0)
        {
            Debug.Log("[ARROW] CheckAndDraw: drawing path");
            DrawPath(NavigationManager.Instance.currentPath);
            CancelInvoke("CheckAndDraw");
        }
    }

    private void OnDestroy()
    {
        if (NavigationManager.Instance != null)
        {
            NavigationManager.Instance.OnPathCalculated
                .RemoveListener(DrawPath);
            NavigationManager.Instance.OnWaypointReached
                .RemoveListener(OnWaypointReached);
            NavigationManager.Instance.OnNavigationCancelled
                .RemoveListener(ClearArrows);
        }
    }

    /// <summary>
    /// Draws arrows along the navigation path.
    /// Uses camera-relative positioning so arrows appear
    /// correctly in AR space on Android.
    /// </summary>
    public void DrawPath(List<WaypointNode> path)
    {
        ClearArrows();

        if (path == null || path.Count < 2)
        {
            Debug.LogWarning("[ARROW] Path null or too short to draw");
            return;
        }

        if (arrowPrefab == null)
        {
            Debug.LogError("[ARROW] arrowPrefab is NULL! Assign in Inspector.");
            return;
        }

        Transform cam = Camera.main?.transform;
        if (cam == null)
        {
            Debug.LogError("[ARROW] No Main Camera found!");
            return;
        }

        int startIndex = NavigationManager.Instance.currentPathIndex;
        int endIndex = showArrowsForFullPath
            ? path.Count - 1
            : Mathf.Min(startIndex + 3, path.Count - 1);

        Debug.Log($"[ARROW] Drawing segments {startIndex} to {endIndex}. " +
            $"Camera pos: {cam.position}");

        // Starting position = in front of camera at ground level
        Vector3 spawnOrigin = cam.position;
        spawnOrigin.y = arrowHeightAboveFloor;

        for (int i = startIndex; i < endIndex; i++)
        {
            Vector3 nodeFrom = path[i].worldPosition;
            Vector3 nodeTo   = path[i + 1].worldPosition;

            // Get the AR-space direction for this path segment
            Vector3 arDirection = GetARSpaceDirection(nodeFrom, nodeTo, cam);

            float segmentLength = Vector3.Distance(nodeFrom, nodeTo);
            int numArrows = Mathf.Max(1,
                Mathf.FloorToInt(segmentLength / arrowSpacing));

            for (int j = 0; j < numArrows; j++)
            {
                float dist = firstArrowDistance + (j * arrowSpacing);

                // Don't place arrows too far away (would go off screen)
                if (dist > maxArrowDistance) break;

                Vector3 pos = spawnOrigin + arDirection * dist;
                pos.y = arrowHeightAboveFloor;

                Quaternion rot = Quaternion.LookRotation(arDirection);
                GameObject arrow = Instantiate(
                    arrowPrefab, pos, rot, transform);
                arrow.transform.localScale = Vector3.one * arrowScale;
                ApplyGlowMaterial(arrow);
                activeArrows.Add(arrow);

                Debug.Log($"[ARROW] Arrow {j} at {pos}");
            }

            // Move origin forward for next segment
            spawnOrigin += arDirection *
                (firstArrowDistance + (numArrows * arrowSpacing));
        }

        Debug.Log($"[ARROW] Total arrows spawned: {activeArrows.Count}");
    }

    /// <summary>
    /// Converts a waypoint-space direction into AR world-space direction
    /// using the camera's current orientation as reference.
    /// 
    /// This is the key fix for Android:
    /// Waypoint positions use a local coordinate system (entrance = 0,0,0)
    /// AR world positions depend on where the phone was when session started.
    /// We use the camera's forward/right as basis vectors to convert.
    /// </summary>
    private Vector3 GetARSpaceDirection(
        Vector3 fromNode, Vector3 toNode, Transform cam)
    {
        // Direction in waypoint coordinate space
        Vector3 waypointDir = (toNode - fromNode);
        waypointDir.y = 0f;
        waypointDir.Normalize();

        // Camera basis vectors (horizontal only, ignore pitch/roll)
        Vector3 camForward = cam.forward;
        camForward.y = 0f;
        camForward.Normalize();

        Vector3 camRight = cam.right;
        camRight.y = 0f;
        camRight.Normalize();

        // Project waypoint direction onto camera basis
        // waypointDir.z = how much "forward" relative to entrance
        // waypointDir.x = how much "right"  relative to entrance
        Vector3 arSpaceDir =
            (camForward * waypointDir.z) +
            (camRight   * waypointDir.x);

        arSpaceDir.y = 0f;

        if (arSpaceDir.magnitude < 0.001f)
        {
            // Fallback: use camera forward if direction is zero
            Debug.LogWarning("[ARROW] Direction near zero — using camera forward");
            arSpaceDir = camForward;
        }

        return arSpaceDir.normalized;
    }

    private void OnWaypointReached(int waypointIndex)
    {
        if (NavigationManager.Instance != null)
            DrawPath(NavigationManager.Instance.currentPath);
    }

    /// <summary>
    /// Destroys all active arrow GameObjects.
    /// </summary>
    public void ClearArrows()
    {
        foreach (var arrow in activeArrows)
            if (arrow != null) Destroy(arrow);
        activeArrows.Clear();
    }

    /// <summary>
    /// Applies the GlowPulse shader color to the arrow.
    /// </summary>
    private void ApplyGlowMaterial(GameObject arrow)
    {
        var r = arrow.GetComponentInChildren<Renderer>();
        if (r != null && r.material != null)
            r.material.SetColor("_GlowColor", arrowColor);
    }
}