using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

// ============================================================
// ArrivedPopup — Shows a congratulatory message upon reaching dest
// Part of: CampusAR Navigator
// ============================================================
public class ArrivedPopup : MonoBehaviour
{
    [SerializeField] private GameObject popupRoot;
    [SerializeField] private TMP_Text roomNameText;
    [SerializeField] private TMP_Text roomTypeText;
    [SerializeField] private TMP_Text currentEventText;
    [SerializeField] private Button btnClose;
    [SerializeField] private Button btnViewDetails;
    [SerializeField] private ParticleSystem celebrationParticles;

    private string arrivedRoomId;

    private void Start()
    {
        popupRoot.SetActive(false);

        if (NavigationManager.Instance != null)
        {
            NavigationManager.Instance.OnDestinationReached.AddListener(ShowArrived);
        }

        btnClose.onClick.AddListener(Hide);
        btnViewDetails.onClick.AddListener(() =>
        {
            Hide();
            if (RoomInfoPanel.Instance != null && !string.IsNullOrEmpty(arrivedRoomId))
            {
                var room = CampusDataManager.Instance.GetRoom(arrivedRoomId);
                if (room != null) RoomInfoPanel.Instance.Show(room);
            }
        });
    }

    /// <summary>
    /// Displays the arrived popup with room data.
    /// </summary>
    public void ShowArrived(string roomId)
    {
        arrivedRoomId = roomId;
        var room = CampusDataManager.Instance.GetRoom(roomId);
        if (room == null) return;

        roomNameText.text = room.roomName;
        roomTypeText.text = room.roomType;

        var evt = room.GetCurrentEvent();
        if (evt != null)
            currentEventText.text = "Now: " + evt.eventName;
        else
            currentEventText.text = "Room available";

        if (celebrationParticles != null)
        {
            celebrationParticles.Play();
        }

        popupRoot.SetActive(true);
        StartCoroutine(AnimatePop());
    }

    private void Hide()
    {
        popupRoot.SetActive(false);
    }

    private IEnumerator AnimatePop()
    {
        float elapsed = 0f;
        float duration = 0.3f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            // Overshoot scale
            float scale = Mathf.Sin(t * Mathf.PI * 0.8f) * 1.1f; 
            if (t > 0.8f) scale = Mathf.Lerp(1.1f, 1.0f, (t - 0.8f) / 0.2f);
            
            popupRoot.transform.localScale = Vector3.one * scale;
            yield return null;
        }
        popupRoot.transform.localScale = Vector3.one;
    }
}
