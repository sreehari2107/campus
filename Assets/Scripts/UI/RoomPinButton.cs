using UnityEngine;
using System;

// ============================================================
// RoomPinButton — Interactive 3D sphere marker for MapView
// Part of: CampusAR Navigator
// ============================================================
[RequireComponent(typeof(Collider))]
public class RoomPinButton : MonoBehaviour
{
    public string roomId { get; private set; }

    [SerializeField] private Renderer pinRenderer;
    
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color selectedColor = Color.cyan;
    [SerializeField] private Color occupiedColor = Color.red;

    private Color currentColor;
    private Action<string> onClickCallback;

    /// <summary>
    /// Initializes the 3D pin's properties based on the room data.
    /// </summary>
    public void Initialize(RoomData room, Action<string> onClickCallback)
    {
        this.roomId = room.roomId;
        this.onClickCallback = onClickCallback;

        currentColor = normalColor;
        
        if (room.roomType == "Restroom") currentColor = Color.blue;
        else if (room.roomType == "Staircase" || room.roomType == "Entrance") currentColor = Color.green;
        
        if (room.GetCurrentEvent() != null)
        {
            currentColor = occupiedColor;
        }

        if (pinRenderer != null && pinRenderer.material != null)
        {
            pinRenderer.material.color = currentColor;
            pinRenderer.material.EnableKeyword("_EMISSION");
            pinRenderer.material.SetColor("_EmissionColor", currentColor * 1.5f);
        }
    }

    /// <summary>
    /// Visually highlights the 3D pin when selected.
    /// </summary>
    public void SetSelected(bool selected)
    {
        if (pinRenderer != null && pinRenderer.material != null)
        {
            Color colorToApply = selected ? selectedColor : currentColor;
            pinRenderer.material.color = colorToApply;
            pinRenderer.material.SetColor("_EmissionColor", colorToApply * (selected ? 3f : 1.5f));
            
            transform.localScale = selected ? Vector3.one * 1.5f : Vector3.one;
        }
    }
}
