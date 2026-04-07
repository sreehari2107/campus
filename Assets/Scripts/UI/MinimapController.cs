using UnityEngine;
using UnityEngine.UI;

// ============================================================
// MinimapController — Little 2D map overlay in AR space
// Part of: CampusAR Navigator
// ============================================================
public class MinimapController : MonoBehaviour
{
    [SerializeField] private RawImage minimapImage;
    [SerializeField] private RectTransform userDot;
    [SerializeField] private RectTransform destinationDot;
    [SerializeField] private GameObject minimapPanel;
    [SerializeField] private Button btnToggleMinimap;
    [SerializeField] private RectTransform minimapRect;
    [SerializeField] private CanvasGroup canvasGroup;

    private bool isVisible = false;

    private void Start()
    {
        if (btnToggleMinimap != null)
        {
            btnToggleMinimap.onClick.AddListener(ToggleVisibility);
        }

        // Hide initially
        canvasGroup.alpha = 0f;
        minimapPanel.SetActive(false);
    }

    private void Update()
    {
        if (!isVisible || ARPositionEstimator.Instance == null) return;

        // Map current estimated world pos to minimap image
        Vector3 worldPos = ARPositionEstimator.Instance.estimatedWorldPosition;
        
        // Simple scaling: assuming the building is 50x50 meters matching a 0-1 map.
        // Needs adjustment based on actual building scale in graph.
        float buildingWidthMeters = 50f; 
        float buildingDepthMeters = 50f;

        // Map world to 0-1
        Vector2 normalizedPos = new Vector2(
            (worldPos.x + (buildingWidthMeters/2)) / buildingWidthMeters,
            (worldPos.z + (buildingDepthMeters/2)) / buildingDepthMeters
        );

        // Map 0-1 to RectTransform
        userDot.anchorMin = normalizedPos;
        userDot.anchorMax = normalizedPos;
        userDot.anchoredPosition = Vector2.zero;

        // Rotate dot to match camera Y
        if (Camera.main != null)
        {
            float camY = Camera.main.transform.eulerAngles.y;
            userDot.localRotation = Quaternion.Euler(0, 0, -camY);
        }

        // Position destination dot if active
        if (NavigationManager.Instance != null && NavigationManager.Instance.currentState == NavigationManager.NavState.Navigating)
        {
            var endNode = NavigationManager.Instance.currentPath[NavigationManager.Instance.currentPath.Count - 1];
            destinationDot.gameObject.SetActive(true);
            destinationDot.anchorMin = endNode.mapPosition;
            destinationDot.anchorMax = endNode.mapPosition;
            destinationDot.anchoredPosition = Vector2.zero;
        }
        else
        {
            destinationDot.gameObject.SetActive(false);
        }
    }

    private void ToggleVisibility()
    {
        isVisible = !isVisible;
        
        if (isVisible) minimapPanel.SetActive(true);
        
        StopAllCoroutines();
        StartCoroutine(FadeAlpha(isVisible ? 1f : 0f));
    }

    private System.Collections.IEnumerator FadeAlpha(float targetAlpha)
    {
        float startAlpha = canvasGroup.alpha;
        float elapsed = 0f;
        float duration = 0.2f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
        if (!isVisible) minimapPanel.SetActive(false);
    }
}
