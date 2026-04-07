#if UNITY_EDITOR
using UnityEngine;

// ============================================================
// DebugWalker — Simulates walking in the editor without a phone
// Part of: CampusAR Navigator
// ============================================================
public class DebugWalker : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 1.5f;
    [SerializeField] private bool autoWalk = false;
    [SerializeField] private KeyCode nextWaypointKey = KeyCode.Space;
    [SerializeField] private KeyCode toggleAutoWalkKey = KeyCode.A;

    private void Update()
    {
        if (Input.GetKeyDown(toggleAutoWalkKey))
        {
            autoWalk = !autoWalk;
        }

        if (NavigationManager.Instance == null || NavigationManager.Instance.currentState != NavigationManager.NavState.Navigating) 
            return;

        var nextWp = NavigationManager.Instance.GetNextWaypoint();
        if (nextWp == null) return;

        if (Input.GetKeyDown(nextWaypointKey))
        {
            // Instantly jump slightly before the next waypoint
            ARPositionEstimator.Instance.SetPositionFromMarker(nextWp.worldPosition, nextWp.id);
            NavigationManager.Instance.UpdateUserPosition(nextWp.worldPosition);
        }

        if (autoWalk && ARPositionEstimator.Instance != null && Camera.main != null)
        {
            Vector3 currentLogicalPos = ARPositionEstimator.Instance.estimatedWorldPosition;
            Vector3 targetLogicalPos = nextWp.worldPosition;
            
            // Move camera towards target
            Vector3 dir = (targetLogicalPos - currentLogicalPos).normalized;
            Camera.main.transform.position += dir * walkSpeed * Time.deltaTime;
        }
    }

    private void OnGUI()
    {
        if (NavigationManager.Instance == null) return;

        GUI.Box(new Rect(10, 10, 300, 100), "Debug Walker");

        if (ARPositionEstimator.Instance != null)
        {
            GUI.Label(new Rect(20, 30, 280, 20), "Pos: " + ARPositionEstimator.Instance.estimatedWorldPosition);
        }

        GUI.Label(new Rect(20, 50, 280, 20), $"Node: {NavigationManager.Instance.userCurrentNodeId}");
        
        int stepInfoX = NavigationManager.Instance.currentPathIndex;
        int stepInfoY = NavigationManager.Instance.currentPath.Count;
        GUI.Label(new Rect(20, 70, 280, 20), $"Path: Step {stepInfoX} of {stepInfoY}");

        GUI.Label(new Rect(10, Screen.height - 30, 400, 20), "Press SPACE to jump waypoint, A to toggle auto-walk");
    }
}
#endif
