using System;
using System.Collections.Generic;
using UnityEngine;

// ============================================================
// WaypointNode — Represents a physical point in the navigation graph
// Part of: CampusAR Navigator
// ============================================================
[Serializable]
public class WaypointNode
{
    public int id;
    public Vector3 worldPosition; // Real-world meters, origin = entrance
    public Vector2 mapPosition;   // Normalized 0-1 on floor plan
    public string label;          // "Entrance", "Corridor A", etc.
    public int floorNumber;
    public List<int> connectedNodeIds = new List<int>();
    public bool isStaircase;

    /// <summary>
    /// Initializes a new instance of the WaypointNode class.
    /// </summary>
    public WaypointNode(int id, Vector3 pos, Vector2 mapPos, string label, int floor)
    {
        this.id = id;
        this.worldPosition = pos;
        this.mapPosition = mapPos;
        this.label = label;
        this.floorNumber = floor;
    }
}
