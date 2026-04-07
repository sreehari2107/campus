using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

// ============================================================
// HUDController — AR Navigation HUD with destination change
// Part of: CampusAR Navigator
// ============================================================
public class HUDController : MonoBehaviour
{
    [Header("HUD Labels")]
    [SerializeField] private TMP_Text destinationLabel;
    [SerializeField] private TMP_Text distanceLabel;
    [SerializeField] private TMP_Text instructionLabel;
    [SerializeField] private TMP_Text floorLabel;

    [Header("Buttons")]
    [SerializeField] private Button btnCancel;
    [SerializeField] private Button btnShowInfo;
    [SerializeField] private Button btnChangeDestination;

    [Header("Warnings and Progress")]
    [SerializeField] private GameObject positionWarning;
    [SerializeField] private Slider progressBar;

    [Header("Change Destination Panel")]
    [SerializeField] private GameObject changeDestPanel;
    [SerializeField] private TMP_Dropdown changeDestDropdown;
    [SerializeField] private Button btnConfirmChange;
    [SerializeField] private Button btnCancelChange;

    [Header("Arrived Panel")]
    [SerializeField] private GameObject arrivedPanel;
    [SerializeField] private TMP_Text arrivedRoomName;
    [SerializeField] private Button btnBackToMap;

    private List<RoomData> allRooms = new List<RoomData>();
    private string newSelectedRoomId = null;

    private void Start()
    {
        // Subscribe to navigation events
        if (NavigationManager.Instance != null)
        {
            NavigationManager.Instance.OnDestinationReached
                .AddListener(OnArrived);
            NavigationManager.Instance.OnNavigationCancelled
                .AddListener(OnCancelled);

            // Show current destination
            if (!string.IsNullOrEmpty(
                NavigationManager.Instance.selectedRoomId))
            {
                var room = CampusDataManager.Instance.GetRoom(
                    NavigationManager.Instance.selectedRoomId);
                if (room != null)
                    destinationLabel.text = "To: " + room.roomName;
            }
        }

        // Wire Cancel button
        btnCancel.onClick.AddListener(() =>
        {
            if (NavigationManager.Instance != null)
                NavigationManager.Instance.CancelNavigation();
            SceneLoader.LoadSceneWithTransition("MapView");
        });

        // Wire Show Info button
        btnShowInfo.onClick.AddListener(() =>
        {
            if (RoomInfoPanel.Instance != null &&
                NavigationManager.Instance != null)
            {
                var room = CampusDataManager.Instance.GetRoom(
                    NavigationManager.Instance.selectedRoomId);
                if (room != null)
                    RoomInfoPanel.Instance.Show(room);
            }
        });

        // Wire Change Destination button
        btnChangeDestination.onClick.AddListener(
            ShowChangeDestinationPanel);

        // Wire Confirm Change button
        btnConfirmChange.onClick.AddListener(ConfirmDestinationChange);

        // Wire Cancel Change button
        btnCancelChange.onClick.AddListener(HideChangeDestinationPanel);

        // Wire Back to Map button
        if (btnBackToMap != null)
            btnBackToMap.onClick.AddListener(() =>
                SceneLoader.LoadSceneWithTransition("MapView"));

        // Setup
        positionWarning.SetActive(true);
        changeDestPanel.SetActive(false);
        if (arrivedPanel != null) arrivedPanel.SetActive(false);

        PopulateChangeDropdown();
    }

    /// <summary>
    /// Fills the change-destination dropdown with all navigable rooms.
    /// </summary>
    private void PopulateChangeDropdown()
    {
        if (changeDestDropdown == null ||
            CampusDataManager.Instance == null) return;

        changeDestDropdown.ClearOptions();
        allRooms.Clear();

        var options = new List<string>();
        options.Add("-- Select New Destination --");

        foreach (var room in CampusDataManager.Instance.campusData.rooms)
        {
            if (room.roomType == "Restroom" ||
                room.roomType == "Corridor") continue;

            // Skip current destination
            if (room.roomId ==
                NavigationManager.Instance?.selectedRoomId) continue;

            allRooms.Add(room);
            options.Add(room.roomName);
        }

        changeDestDropdown.AddOptions(options);
        changeDestDropdown.value = 0;
        changeDestDropdown.RefreshShownValue();

        changeDestDropdown.onValueChanged.AddListener(idx =>
        {
            newSelectedRoomId = idx > 0
                ? allRooms[idx - 1].roomId
                : null;
        });
    }

    /// <summary>
    /// Shows the change destination panel.
    /// </summary>
    private void ShowChangeDestinationPanel()
    {
        changeDestPanel.SetActive(true);
        PopulateChangeDropdown();
    }

    /// <summary>
    /// Hides the change destination panel.
    /// </summary>
    private void HideChangeDestinationPanel()
    {
        changeDestPanel.SetActive(false);
        newSelectedRoomId = null;
    }

    /// <summary>
    /// Confirms the new destination and restarts navigation.
    /// </summary>
    private void ConfirmDestinationChange()
    {
        if (string.IsNullOrEmpty(newSelectedRoomId))
        {
            Debug.Log("[HUD] No new destination selected");
            return;
        }

        var room = CampusDataManager.Instance.GetRoom(newSelectedRoomId);
        if (room == null) return;

        // Update navigation
        NavigationManager.Instance.SetDestination(newSelectedRoomId);
        destinationLabel.text = "To: " + room.roomName;

        Debug.Log($"[HUD] Destination changed to: {room.roomName}");

        HideChangeDestinationPanel();
    }

    private void Update()
    {
        // Hide position warning once AR position is established
        if (ARPositionEstimator.Instance != null &&
            ARPositionEstimator.Instance.hasPosition)
        {
            positionWarning.SetActive(false);
        }

        // Update HUD labels during navigation
        if (NavigationManager.Instance != null &&
            NavigationManager.Instance.currentState ==
            NavigationManager.NavState.Navigating)
        {
            float dist =
                NavigationManager.Instance.GetDistanceToDestination();
            distanceLabel.text = dist.ToString("F1") + " m";

            instructionLabel.text =
                NavigationManager.Instance.GetNavigationInstruction();

            int currentIdx =
                NavigationManager.Instance.currentPathIndex;
            int total =
                NavigationManager.Instance.currentPath.Count;
            progressBar.value = total > 1
                ? (float)currentIdx / (total - 1)
                : 0f;

            var currWaypoint =
                NavigationManager.Instance.GetCurrentWaypoint();
            if (currWaypoint != null)
                floorLabel.text = "Floor " + currWaypoint.floorNumber;
        }
    }

    private void OnArrived(string roomId)
    {
        instructionLabel.text = "You have arrived!";
        progressBar.value = 1f;
        distanceLabel.text = "0 m";

        if (arrivedPanel != null)
        {
            arrivedPanel.SetActive(true);
            var room = CampusDataManager.Instance.GetRoom(roomId);
            if (arrivedRoomName != null && room != null)
                arrivedRoomName.text = "Arrived at:\n" + room.roomName;
        }
    }

    private void OnCancelled() { }
}