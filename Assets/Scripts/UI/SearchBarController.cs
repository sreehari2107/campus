using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

// ============================================================
// SearchBarController — Handles live search of rooms
// Part of: CampusAR Navigator
// ============================================================
public class SearchBarController : MonoBehaviour
{
    [SerializeField] private TMP_InputField searchInput;
    [SerializeField] private Transform searchResultsContainer;
    [SerializeField] private GameObject searchResultItemPrefab;
    [SerializeField] private GameObject searchPanel;
    [SerializeField] private MapViewController mapController;

    private Coroutine debounceCoroutine;

    private void Start()
    {
        searchPanel.SetActive(false);
        searchInput.onValueChanged.AddListener(OnSearchInputChanged);
    }

    private void OnSearchInputChanged(string text)
    {
        if (debounceCoroutine != null)
        {
            StopCoroutine(debounceCoroutine);
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            searchPanel.SetActive(false);
            ClearResults();
        }
        else
        {
            debounceCoroutine = StartCoroutine(DebounceSearch(text));
        }
    }

    private IEnumerator DebounceSearch(string query)
    {
        yield return new WaitForSeconds(0.3f);
        PerformSearch(query);
    }

    private void PerformSearch(string query)
    {
        ClearResults();
        searchPanel.SetActive(true);

        if (CampusDataManager.Instance == null) return;

        List<RoomData> results = CampusDataManager.Instance.SearchRooms(query);

        if (results == null || results.Count == 0)
        {
            GameObject emptyItem = Instantiate(searchResultItemPrefab, searchResultsContainer);
            emptyItem.GetComponentInChildren<TMP_Text>().text = "No results found.";
            emptyItem.GetComponent<Button>().interactable = false;
        }
        else
        {
            foreach (var room in results)
            {
                GameObject itemObj = Instantiate(searchResultItemPrefab, searchResultsContainer);
                var texts = itemObj.GetComponentsInChildren<TMP_Text>();
                if (texts.Length > 0) texts[0].text = room.roomName;

                Button btn = itemObj.GetComponent<Button>();
                string roomId = room.roomId;
                int floor = room.floorNumber;

                btn.onClick.AddListener(() =>
                {
                    if (mapController != null)
                    {
                        ClearAndHide();
                        mapController.LoadFloor(floor);
                        mapController.SelectRoom(roomId);
                    }
                });
            }
        }
    }

    private void ClearResults()
    {
        foreach (Transform child in searchResultsContainer)
        {
            Destroy(child.gameObject);
        }
    }

    private void ClearAndHide()
    {
        searchInput.text = "";
        searchPanel.SetActive(false);
        ClearResults();
    }
}
