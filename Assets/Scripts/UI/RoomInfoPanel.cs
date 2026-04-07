using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

// ============================================================
// RoomInfoPanel — Displays details, events, and facilities for a room
// Part of: CampusAR Navigator
// ============================================================
public class RoomInfoPanel : MonoBehaviour
{
    public static RoomInfoPanel Instance { get; private set; }

    [SerializeField] private GameObject panelRoot;
    [SerializeField] private TMP_Text roomNameText;
    [SerializeField] private TMP_Text roomTypeText;
    [SerializeField] private TMP_Text roomIdText;
    [SerializeField] private TMP_Text capacityText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text currentEventLabel;
    
    [SerializeField] private Transform facilitiesContainer;
    [SerializeField] private GameObject facilityChipPrefab;
    
    [SerializeField] private Transform eventsContainer;
    [SerializeField] private GameObject eventRowPrefab;
    
    [SerializeField] private Button closeButton;
    [SerializeField] private Button navigateButton;
    [SerializeField] private Image roomTypeIcon;

    private RoomData currentRoom;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (closeButton != null)
            closeButton.onClick.AddListener(Hide);

        if (navigateButton != null)
        {
            navigateButton.onClick.AddListener(() => {
                var mapController = FindObjectOfType<MapViewController>();
                if (mapController != null && currentRoom != null)
                {
                    // Start navigation logic
                    // MapView automatically handles it via the primary Start button if needed
                    mapController.SelectRoom(currentRoom.roomId);
                }
            });
        }
    }

    private void Start()
    {
        panelRoot.SetActive(false);
    }

    /// <summary>
    /// Populates text elements and reveals the info panel.
    /// </summary>
    public void Show(RoomData room)
    {
        currentRoom = room;
        
        roomNameText.text = room.roomName;
        roomIdText.text = "ID: " + room.roomId;
        roomTypeText.text = room.roomType;
        capacityText.text = "Capacity: " + room.capacity;
        descriptionText.text = room.description;

        var currentEvent = room.GetCurrentEvent();
        if (currentEvent != null)
        {
            currentEventLabel.text = $"<color=green>LIVE:</color> {currentEvent.eventName}";
        }
        else
        {
            currentEventLabel.text = "No events now";
        }

        // Clear existing dynamically generated prefabs
        foreach (Transform child in facilitiesContainer) Destroy(child.gameObject);
        foreach (Transform child in eventsContainer) Destroy(child.gameObject);

        // Populate facilities
        if (room.facilities != null)
        {
            foreach (var fac in room.facilities)
            {
                var chip = Instantiate(facilityChipPrefab, facilitiesContainer);
                chip.GetComponentInChildren<TMP_Text>().text = fac;
            }
        }

        // Populate schedule
        if (room.schedule != null)
        {
            foreach (var evt in room.schedule)
            {
                var row = Instantiate(eventRowPrefab, eventsContainer);
                var texts = row.GetComponentsInChildren<TMP_Text>();
                if (texts.Length >= 2)
                {
                    texts[0].text = $"{evt.startTime} - {evt.endTime}";
                    texts[1].text = evt.eventName;
                }
            }
        }

        panelRoot.SetActive(true);
        StartCoroutine(AnimateIn());
    }

    /// <summary>
    /// Hides the panel immediately.
    /// </summary>
    public void Hide()
    {
        panelRoot.SetActive(false);
    }

    private IEnumerator AnimateIn()
    {
        panelRoot.transform.localScale = Vector3.one * 0.8f;
        float elapsed = 0f;
        while (elapsed < 0.2f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / 0.2f;
            panelRoot.transform.localScale = Vector3.Lerp(Vector3.one * 0.8f, Vector3.one, t);
            yield return null;
        }
        panelRoot.transform.localScale = Vector3.one;
    }
}
