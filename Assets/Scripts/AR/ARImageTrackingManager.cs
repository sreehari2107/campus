using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using TMPro;

// ============================================================
// ARImageTrackingManager — Handles AR marker detection
// Part of: CampusAR Navigator
// ============================================================
[RequireComponent(typeof(ARTrackedImageManager))]
public class ARImageTrackingManager : MonoBehaviour
{
    private ARTrackedImageManager imageManager;

    [Header("Toast UI (optional)")]
    [SerializeField] private TMP_Text toastText;
    [SerializeField] private GameObject toastPanel;

    // Marker name ? waypoint node ID
    // Names MUST exactly match CampusMarkerLibrary image names
    private Dictionary<string, int> markerToNodeId =
        new Dictionary<string, int>
    {
        { "marker_entrance",      0  }, // Main Entrance
        { "marker_main_corridor", 3  }, // Corridor Centre
        { "marker_seminar_hall",  9  }, // Seminar Hall
        { "marker_canteen",       4  }, // Canteen
        { "marker_stairs",        5  }, // Staircase
        { "marker_lift",          6  }, // Lift
        { "marker_cse_2nd",       13 }, // CSE-B 2nd Year
        { "marker_cse_3rd",       17 }, // 3rd Year CSE-A
        { "marker_michael_lab",   11 }, // Michael Lab
        { "marker_hod_office",    18 }, // HoD Office
    };

    private void Awake()
    {
        imageManager = GetComponent<ARTrackedImageManager>();
    }

    private void OnEnable()
    {
        imageManager.trackedImagesChanged += OnTrackedImagesChanged;
        Debug.Log("[AR] Image tracking manager enabled");
    }

    private void OnDisable()
    {
        imageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    private void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs args)
    {
        // Newly detected markers
        foreach (var img in args.added)
        {
            Debug.Log($"[AR] New marker: '{img.referenceImage.name}'");
            ProcessTrackedImage(img);
        }

        // Already tracked markers (updated each frame)
        foreach (var img in args.updated)
        {
            if (img.trackingState == TrackingState.Tracking)
                ProcessTrackedImage(img);
        }
    }

    private void ProcessTrackedImage(ARTrackedImage trackedImage)
    {
        if (trackedImage.trackingState != TrackingState.Tracking)
            return;

        string markerName = trackedImage.referenceImage.name;

        if (markerToNodeId.TryGetValue(markerName, out int nodeId))
        {
            Debug.Log($"[AR] ? '{markerName}' ? Node {nodeId}");

            if (ARPositionEstimator.Instance != null)
            {
                ARPositionEstimator.Instance.SetPositionFromMarker(
                    trackedImage.transform.position, nodeId);
            }
            else
            {
                Debug.LogError("[AR] ARPositionEstimator.Instance is NULL!");
            }

            // Show toast message
            var node = WaypointGraph.Instance?.GetNode(nodeId);
            string label = node?.label ?? markerName;
            ShowToast($"?? Position: {label}");
        }
        else
        {
            Debug.LogWarning($"[AR] ? No match for '{markerName}'\n" +
                $"Available: {string.Join(", ", markerToNodeId.Keys)}");
        }
    }

    /// <summary>
    /// Shows a temporary toast message on screen.
    /// </summary>
    private void ShowToast(string message)
    {
        Debug.Log($"[Toast] {message}");

        if (toastPanel != null && toastText != null)
        {
            StopAllCoroutines();
            StartCoroutine(ShowToastCoroutine(message));
        }
    }

    private IEnumerator ShowToastCoroutine(string message)
    {
        toastText.text = message;
        toastPanel.SetActive(true);
        yield return new WaitForSeconds(2.5f);
        toastPanel.SetActive(false);
    }
}