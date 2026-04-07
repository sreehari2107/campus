using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.Events;

// ============================================================
// ARFloorDetector — Tracks AR planes and updates floor height
// Part of: CampusAR Navigator
// ============================================================
[RequireComponent(typeof(ARPlaneManager))]
public class ARFloorDetector : MonoBehaviour
{
    private ARPlaneManager planeManager;
    private float currentFloorY = 0f;
    private bool floorDetected = false;

    public UnityEvent<float> OnFloorDetected = new UnityEvent<float>();

    private void Awake()
    {
        planeManager = GetComponent<ARPlaneManager>();
    }

    private void Update()
    {
        if (planeManager == null || planeManager.trackables.count == 0) return;

        float lowestY = float.MaxValue;
        float maxArea = 0f;
        ARPlane largestPlane = null;

        // Find the most prominent horizontal plane (likely the floor)
        foreach (var plane in planeManager.trackables)
        {
            if (plane.alignment == UnityEngine.XR.ARSubsystems.PlaneAlignment.HorizontalUp)
            {
                float area = plane.size.x * plane.size.y;
                if (area > maxArea)
                {
                    maxArea = area;
                    largestPlane = plane;
                }
            }
        }

        if (largestPlane != null)
        {
            currentFloorY = largestPlane.center.y;
            
            if (!floorDetected)
            {
                floorDetected = true;
                OnFloorDetected?.Invoke(currentFloorY);
                Debug.Log($"[ARFloorDetector] Floor detected at Y: {currentFloorY}");
            }

            SnapArrowsToFloor();
        }
    }

    /// <summary>
    /// Checks if a valid floor height has been captured by AR planes.
    /// </summary>
    public bool TryGetFloorHeight(out float height)
    {
        height = currentFloorY;
        return floorDetected;
    }

    /// <summary>
    /// Adjusts ARArrowController's floating height based on the physical floor plane.
    /// </summary>
    public void SnapArrowsToFloor()
    {
        if (ARArrowController.Instance != null && floorDetected)
        {
            ARArrowController.Instance.arrowHeightAboveFloor = currentFloorY + 0.3f;
        }
    }
}
