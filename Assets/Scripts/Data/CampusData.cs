using System;
using System.Collections.Generic;

// ============================================================
// CampusData — Represents the entire building and its rooms
// Part of: CampusAR Navigator
// ============================================================
[Serializable]
public class CampusData
{
    public string buildingName;
    public string buildingCode;
    public int totalFloors;
    public List<RoomData> rooms = new List<RoomData>();
    public List<string> amenities = new List<string>();
}
