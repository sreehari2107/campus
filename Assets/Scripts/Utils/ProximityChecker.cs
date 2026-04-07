using UnityEngine;

// ============================================================
// ProximityChecker — Periodically checks distance to waypoints
// Part of: CampusAR Navigator
// ============================================================
public class ProximityChecker : MonoBehaviour
{
    [SerializeField] private float checkInterval = 0.3f;
    private float timer = 0f;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= checkInterval)
        {
            timer = 0f;

            if (ARPositionEstimator.Instance != null && ARPositionEstimator.Instance.hasPosition)
            {
                if (NavigationManager.Instance != null)
                {
                    NavigationManager.Instance.UpdateUserPosition(ARPositionEstimator.Instance.estimatedWorldPosition);
                }
            }
        }
    }
}
