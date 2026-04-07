using UnityEngine;
using UnityEngine.UI;
using TMPro;

// ============================================================
// FloorSwitcher — Manages changing floors in the 3D MapView
// Part of: CampusAR Navigator
// ============================================================
public class FloorSwitcher : MonoBehaviour
{
    [SerializeField] private Button btnFloorUp;
    [SerializeField] private Button btnFloorDown;
    [SerializeField] private TMP_Text floorLabel;
    [SerializeField] private MapViewController mapController;

    private int maxFloors = 1;

    private void Start()
    {
        if (CampusDataManager.Instance != null && CampusDataManager.Instance.campusData != null)
        {
            maxFloors = CampusDataManager.Instance.campusData.totalFloors;
        }

        UpdateUI();

        btnFloorUp.onClick.AddListener(() => ChangeFloor(1));
        btnFloorDown.onClick.AddListener(() => ChangeFloor(-1));
    }

    /// <summary>
    /// Switches the active floor, telling MapController to reload the 3D spheres.
    /// </summary>
    private void ChangeFloor(int delta)
    {
        if (mapController == null) return;
        
        int newFloor = mapController.currentFloor + delta;
        if (newFloor < 1 || newFloor > maxFloors) return;

        mapController.LoadFloor(newFloor);
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (mapController == null) return;
        
        int currentFloor = mapController.currentFloor;
        floorLabel.text = "Floor " + currentFloor;
        btnFloorUp.interactable = (currentFloor < maxFloors);
        btnFloorDown.interactable = (currentFloor > 1);
    }
}
