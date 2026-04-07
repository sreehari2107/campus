using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

// ============================================================
// MapViewController — Controls the 3D building map and room selection
// Part of: CampusAR Navigator
// ============================================================
public class MapViewController : MonoBehaviour
{
    [Header("3D Map Settings")]
    public GameObject buildingModel;
    [SerializeField] private GameObject roomPinPrefab;
    [SerializeField] private Transform roomPinsContainer;
    [SerializeField] private TMP_Text buildingNameLabel;

    [Header("Interaction Settings")]
    public float rotateSpeed = 0.5f;
    public float zoomSpeed = 0.01f;
    public float minZoom = 0.5f;
    public float maxZoom = 5.0f;

    [Header("Navigation UI")]
    [SerializeField] private Button btnStartNavigation;
    [SerializeField] private TMP_Text selectedRoomLabel;
    [SerializeField] private GameObject loadingIndicator;

    [Header("Dropdown")]
    [SerializeField] private TMP_Dropdown roomDropdown;

    public int currentFloor { get; private set; } = 1;
    private string selectedRoomId = null;
    private List<RoomData> allRooms = new List<RoomData>();

    private void Start()
    {
        btnStartNavigation.interactable = false;

        if (CampusDataManager.Instance != null &&
            CampusDataManager.Instance.campusData != null)
        {
            buildingNameLabel.text =
                CampusDataManager.Instance.campusData.buildingName;

            if (AppStateManager.Instance != null)
                currentFloor = AppStateManager.Instance.selectedFloor;

            PopulateDropdown();
            LoadFloor(currentFloor);
        }

        btnStartNavigation.onClick.AddListener(StartNavigation);
        roomDropdown.onValueChanged.AddListener(OnDropdownChanged);
    }

    /// <summary>
    /// Populates the dropdown with all rooms from campus data.
    /// </summary>
    private void PopulateDropdown()
    {
        roomDropdown.ClearOptions();
        allRooms.Clear();

        var options = new List<string>();
        options.Add("-- Select Destination --");

        // Add all rooms except restrooms and corridors
        foreach (var room in CampusDataManager.Instance.campusData.rooms)
        {
            if (room.roomType == "Restroom" || room.roomType == "Corridor")
                continue;

            allRooms.Add(room);
            string label = room.roomName;

            // Add event indicator if room has current event
            if (room.GetCurrentEvent() != null)
                label += " ??";

            options.Add(label);
        }

        roomDropdown.AddOptions(options);
        roomDropdown.value = 0;
        roomDropdown.RefreshShownValue();
    }

    /// <summary>
    /// Called when user selects a room from the dropdown.
    /// </summary>
    private void OnDropdownChanged(int index)
    {
        if (index == 0)
        {
            selectedRoomId = null;
            selectedRoomLabel.text = "No room selected";
            btnStartNavigation.interactable = false;
            return;
        }

        // index - 1 because first option is placeholder
        RoomData selectedRoom = allRooms[index - 1];
        SelectRoom(selectedRoom.roomId);
    }

    private void Update()
    {
        HandleTouchInteraction();
        HandleRaycastClicks();
    }

    private void HandleTouchInteraction()
    {
        if (buildingModel == null) return;

        if (Input.GetMouseButton(0) && Input.touchCount == 0)
        {
            float rotX = Input.GetAxis("Mouse X") * rotateSpeed * 50f;
            buildingModel.transform.Rotate(
                Vector3.up, -rotX, Space.World);
        }

        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Moved)
            {
                buildingModel.transform.Rotate(
                    Vector3.up,
                    -touch.deltaPosition.x * rotateSpeed,
                    Space.World);
            }
        }
        else if (Input.touchCount == 2)
        {
            Touch t1 = Input.GetTouch(0);
            Touch t2 = Input.GetTouch(1);

            if (t1.phase == TouchPhase.Moved ||
                t2.phase == TouchPhase.Moved)
            {
                Vector2 t1Prev = t1.position - t1.deltaPosition;
                Vector2 t2Prev = t2.position - t2.deltaPosition;

                float prevMag = (t1Prev - t2Prev).magnitude;
                float currMag = (t1.position - t2.position).magnitude;
                float diff = currMag - prevMag;

                Vector3 scale = buildingModel.transform.localScale;
                scale += Vector3.one * (diff * zoomSpeed);
                scale.x = Mathf.Clamp(scale.x, minZoom, maxZoom);
                scale.y = Mathf.Clamp(scale.y, minZoom, maxZoom);
                scale.z = Mathf.Clamp(scale.z, minZoom, maxZoom);
                buildingModel.transform.localScale = scale;
            }
        }
    }

    private void HandleRaycastClicks()
    {
        bool clicked = false;
        Vector3 clickPos = Vector3.zero;

        if (Input.GetMouseButtonDown(0) && Input.touchCount == 0)
        {
            clicked = true;
            clickPos = Input.mousePosition;
        }
        else if (Input.touchCount == 1 &&
                 Input.GetTouch(0).phase == TouchPhase.Began)
        {
            clicked = true;
            clickPos = Input.GetTouch(0).position;
        }

        if (!clicked) return;

        // Ignore UI clicks
        if (UnityEngine.EventSystems.EventSystem.current != null)
        {
            if (Input.touchCount > 0)
            {
                if (UnityEngine.EventSystems.EventSystem.current
                    .IsPointerOverGameObject(
                        Input.GetTouch(0).fingerId)) return;
            }
            else
            {
                if (UnityEngine.EventSystems.EventSystem.current
                    .IsPointerOverGameObject()) return;
            }
        }

        Ray ray = Camera.main.ScreenPointToRay(clickPos);

        // Use RaycastAll to detect pins even behind building mesh
        RaycastHit[] hits = Physics.RaycastAll(ray, 1000f);
        System.Array.Sort(hits, (a, b) =>
            a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            RoomPinButton pin =
                hit.collider.GetComponent<RoomPinButton>();
            if (pin != null)
            {
                Debug.Log($"[MapView] Pin tapped: {pin.roomId}");
                SelectRoom(pin.roomId);

                // Sync dropdown to tapped pin
                SyncDropdownToRoom(pin.roomId);
                return;
            }
        }
    }

    /// <summary>
    /// Syncs the dropdown selection to match a tapped room pin.
    /// </summary>
    private void SyncDropdownToRoom(string roomId)
    {
        for (int i = 0; i < allRooms.Count; i++)
        {
            if (allRooms[i].roomId == roomId)
            {
                roomDropdown.value = i + 1; // +1 for placeholder
                roomDropdown.RefreshShownValue();
                return;
            }
        }
    }

    public void LoadFloor(int floor)
    {
        currentFloor = floor;

        if (AppStateManager.Instance != null)
            AppStateManager.Instance.SetSelectedFloor(floor);

        foreach (Transform child in roomPinsContainer)
            Destroy(child.gameObject);

        var roomsOnFloor =
            CampusDataManager.Instance.GetRoomsOnFloor(floor);

        foreach (var room in roomsOnFloor)
        {
            if (room.roomType == "Corridor") continue;

            GameObject pinObj =
                Instantiate(roomPinPrefab, roomPinsContainer);
            pinObj.transform.localPosition = room.mapPosition;

            RoomPinButton pin =
                pinObj.GetComponent<RoomPinButton>();
            pin.Initialize(room, SelectRoom);

            if (room.roomId == selectedRoomId)
                pin.SetSelected(true);
        }
    }

    public void SelectRoom(string roomId)
    {
        selectedRoomId = roomId;
        var room = CampusDataManager.Instance.GetRoom(roomId);

        if (room != null)
        {
            selectedRoomLabel.text = "? " + room.roomName;
            btnStartNavigation.interactable = true;

            RoomPinButton[] pins =
                roomPinsContainer.GetComponentsInChildren<RoomPinButton>();
            foreach (var pin in pins)
                pin.SetSelected(pin.roomId == roomId);

            if (RoomInfoPanel.Instance != null)
                RoomInfoPanel.Instance.Show(room);
        }
    }

    private void StartNavigation()
    {
        if (string.IsNullOrEmpty(selectedRoomId)) return;

        if (NavigationManager.Instance != null)
            NavigationManager.Instance.SetDestination(selectedRoomId);

        if (AppStateManager.Instance != null)
            AppStateManager.Instance.SetSelectedRoom(selectedRoomId);

        SceneLoader.LoadSceneWithTransition("ARNavigation");
        if (loadingIndicator != null)
            loadingIndicator.SetActive(true);
    }
}