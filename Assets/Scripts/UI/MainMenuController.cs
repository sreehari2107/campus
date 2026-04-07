using UnityEngine;
using UnityEngine.UI;
using TMPro;

// ============================================================
// MainMenuController — Handles main menu interactions
// Part of: CampusAR Navigator
// ============================================================
public class MainMenuController : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Button btnOpenMap;
    [SerializeField] private Button btnAbout;
    [SerializeField] private GameObject aboutPanel;
    [SerializeField] private Button btnCloseAbout;
    [SerializeField] private TMP_Text txtTitle;
    [SerializeField] private TMP_Text txtVersion;

    private Vector3 initialTitlePos;

    private void Start()
    {
        if (btnOpenMap != null)
            btnOpenMap.onClick.AddListener(() => SceneLoader.LoadSceneWithTransition("MapView"));

        if (btnAbout != null)
            btnAbout.onClick.AddListener(() => ToggleAboutPanel(true));

        if (btnCloseAbout != null)
            btnCloseAbout.onClick.AddListener(() => ToggleAboutPanel(false));

        if (aboutPanel != null)
            aboutPanel.SetActive(false);

        if (txtVersion != null)
            txtVersion.text = "Version " + Application.version;

        if (txtTitle != null)
            initialTitlePos = txtTitle.transform.localPosition;
    }

    private void Update()
    {
        // Animate title text with subtle floating effect
        if (txtTitle != null)
        {
            float newY = initialTitlePos.y + Mathf.Sin(Time.time * 2f) * 10f;
            txtTitle.transform.localPosition = new Vector3(initialTitlePos.x, newY, initialTitlePos.z);
        }
    }

    /// <summary>
    /// Toggles the visibility of the About panel.
    /// </summary>
    private void ToggleAboutPanel(bool isVisible)
    {
        if (aboutPanel != null)
            aboutPanel.SetActive(isVisible);
    }
}
