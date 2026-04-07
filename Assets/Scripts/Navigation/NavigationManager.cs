using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// ============================================================
// NavigationManager — Controls the current active navigation state
// Part of: CampusAR Navigator
// ============================================================
public class NavigationManager : MonoBehaviour
{
    public static NavigationManager Instance { get; private set; }

    public enum NavState { Idle, Navigating, Arrived, Cancelled }
    
    [Header("State")]
    public NavState currentState = NavState.Idle;
    
    [Header("Navigation Data")]
    public string selectedRoomId;
    public int userCurrentNodeId = 0; // default=entrance
    
    public List<WaypointNode> currentPath { get; private set; } = new List<WaypointNode>();
    public int currentPathIndex { get; private set; } = 0;
    
    [Header("Settings")]
    public float waypointReachedRadius = 1.5f;
    public float destinationReachedRadius = 2.0f;

    [Header("Events")]
    public UnityEvent<List<WaypointNode>> OnPathCalculated;
    public UnityEvent<int> OnWaypointReached;
    public UnityEvent<string> OnDestinationReached;
    public UnityEvent OnNavigationCancelled;
    public UnityEvent<string> OnStateChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            OnPathCalculated = new UnityEvent<List<WaypointNode>>();
            OnWaypointReached = new UnityEvent<int>();
            OnDestinationReached = new UnityEvent<string>();
            OnNavigationCancelled = new UnityEvent();
            OnStateChanged = new UnityEvent<string>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
{
    // Restore destination from AppStateManager when AR scene loads
    if (AppStateManager.Instance != null &&
        !string.IsNullOrEmpty(AppStateManager.Instance.selectedRoomId))
    {
        Debug.Log($"[NAV] Restoring destination: " +
            AppStateManager.Instance.selectedRoomId);
        SetDestination(AppStateManager.Instance.selectedRoomId);
    }
    else if (!string.IsNullOrEmpty(selectedRoomId))
    {
        // Already has a destination set — recalculate path
        SetDestination(selectedRoomId);
    }
    else
    {
        // Fallback for testing
        Debug.Log("[NAV] No destination found — defaulting to CAFE");
        SetDestination("CAFE");
    }
}

    /// <summary>
    /// Starts navigation to the specified room.
    /// </summary>
    public void SetDestination(string roomId)
    {
        selectedRoomId = roomId;
        var room = CampusDataManager.Instance.GetRoom(roomId);
        if (room == null) return;

        currentPath = AStarPathfinder.Instance.FindPath(userCurrentNodeId, room.waypointNodeId);
        
        if (currentPath != null && currentPath.Count > 0)
        {
            currentPathIndex = 0;
            SetState(NavState.Navigating);
            OnPathCalculated?.Invoke(currentPath);
            Debug.Log($"[NavigationManager] Destination set to {roomId}");
        }
    }

    /// <summary>
    /// Evaluates user position relative to current path and advances waypoints if reached.
    /// </summary>
    public void UpdateUserPosition(Vector3 worldPos)
    {
        if (currentState != NavState.Navigating || currentPath == null || currentPath.Count == 0) return;

        WaypointNode targetWaypoint = GetNextWaypoint();
        if (targetWaypoint == null) return;
        
        float dist = Vector3.Distance(worldPos, targetWaypoint.worldPosition);
        
        bool isLastWaypoint = currentPathIndex == currentPath.Count - 1;
        float radius = isLastWaypoint ? destinationReachedRadius : waypointReachedRadius;

        if (dist <= radius)
        {
            if (isLastWaypoint)
            {
                SetState(NavState.Arrived);
                OnDestinationReached?.Invoke(selectedRoomId);
            }
            else
            {
                currentPathIndex++;
                userCurrentNodeId = targetWaypoint.id;
                OnWaypointReached?.Invoke(currentPathIndex);
            }
        }
    }

    /// <summary>
    /// Retrieves the waypoint the user is currently headed towards.
    /// </summary>
    public WaypointNode GetNextWaypoint()
    {
        if (currentPathIndex < currentPath.Count)
            return currentPath[currentPathIndex];
        return null;
    }

    /// <summary>
    /// Retrieves the most recently passed waypoint.
    /// </summary>
    public WaypointNode GetCurrentWaypoint()
    {
        if (currentPathIndex > 0 && currentPathIndex - 1 < currentPath.Count)
            return currentPath[currentPathIndex - 1];
        if (currentPath.Count > 0) return currentPath[0];
        return null;
    }

    /// <summary>
    /// Gets straight-line distance to final destination.
    /// </summary>
    public float GetDistanceToDestination()
    {
        if (currentPath.Count == 0 || currentPathIndex >= currentPath.Count) return 0;
        Vector3 pos = currentPath[currentPathIndex].worldPosition; // Rough approximation from next
        return Vector3.Distance(pos, currentPath[currentPath.Count - 1].worldPosition);
    }

    /// <summary>
    /// Gets distance to the immediate next waypoint. Only valid during active nav.
    /// </summary>
    public float GetDistanceToNextWaypoint()
    {
        // Must be calculated via UpdateUserPosition delta usually, but returning 0 logically without user tracker.
        return 0f; 
    }

    /// <summary>
    /// Stops current navigation session.
    /// </summary>
    public void CancelNavigation()
    {
        SetState(NavState.Cancelled);
        currentPath.Clear();
        selectedRoomId = null;
        OnNavigationCancelled?.Invoke();
    }

    /// <summary>
    /// Produces a human-readable instruction based on the path.
    /// </summary>
    public string GetNavigationInstruction()
    {
        if (currentState == NavState.Arrived) return "You have arrived!";
        if (currentState != NavState.Navigating) return "";

        var nextNode = GetNextWaypoint();
        if (nextNode == null) return "";

        if (nextNode.isStaircase)
            return "Take the stairs to floor " + nextNode.floorNumber;
        
        return "Head towards " + nextNode.label;
    }

    private void SetState(NavState newState)
    {
        currentState = newState;
        OnStateChanged?.Invoke(newState.ToString());
    }
}
