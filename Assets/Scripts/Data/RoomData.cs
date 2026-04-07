using System;
using System.Collections.Generic;
using UnityEngine;

// ============================================================
// RoomData — Represents a single physical room or location
// Part of: CampusAR Navigator
// ============================================================
[Serializable]
public class RoomData
{
    public string roomId;
    public string roomName;
    public string roomType; // "Classroom"|"Lab"|"Office"|"Auditorium"|"Library"|"Cafeteria"|"Restroom"|"Entrance"
    public int capacity;
    public int floorNumber;
    public List<string> facilities = new List<string>();
    public List<EventData> schedule = new List<EventData>();
    public Vector3 mapPosition; // 3D local position relative to building map
    public int waypointNodeId;  // index into WaypointGraph
    public string description;

    /// <summary>
    /// Gets the event that is currently happening in this room, or null if empty.
    /// </summary>
    /// <returns>The active EventData or null.</returns>
    public EventData GetCurrentEvent()
    {
        if (schedule == null) return null;

        foreach (var evt in schedule)
        {
            if (evt.IsHappeningNow())
                return evt;
        }
        return null;
    }
}
