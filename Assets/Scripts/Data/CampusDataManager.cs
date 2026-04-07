using System.Collections.Generic;
using System.IO;
using UnityEngine;

// ============================================================
// CampusDataManager — Manages loading and providing campus data
// Part of: CampusAR Navigator
// ============================================================
public class CampusDataManager : MonoBehaviour
{
    public static CampusDataManager Instance { get; private set; }

    public CampusData campusData { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadData();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Loads campus data from JSON or falls back to sample generation.
    /// </summary>
    private void LoadData()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "campus_data.json");
        
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            campusData = JsonUtility.FromJson<CampusData>(json);
            Debug.Log("[CampusDataManager] Loaded campus data from JSON.");
        }
        else
        {
            Debug.Log("[CampusDataManager] JSON not found, generating sample campus.");
            GenerateSampleCampus();
        }
    }

    /// <summary>
    /// Retrieves a room by its precise ID.
    /// </summary>
    public RoomData GetRoom(string roomId)
    {
        if (campusData == null || campusData.rooms == null) return null;
        return campusData.rooms.Find(r => r.roomId == roomId);
    }

    /// <summary>
    /// Retrieves all rooms located on a specific floor.
    /// </summary>
    public List<RoomData> GetRoomsOnFloor(int floor)
    {
        if (campusData == null || campusData.rooms == null) return new List<RoomData>();
        return campusData.rooms.FindAll(r => r.floorNumber == floor);
    }

    /// <summary>
    /// Searches rooms by name, type, or facilities containing the query string.
    /// </summary>
    public List<RoomData> SearchRooms(string query)
    {
        if (campusData == null || campusData.rooms == null) return new List<RoomData>();
        if (string.IsNullOrWhiteSpace(query)) return new List<RoomData>();

        query = query.ToLower();
        return campusData.rooms.FindAll(r => 
            (r.roomName != null && r.roomName.ToLower().Contains(query)) ||
            (r.roomType != null && r.roomType.ToLower().Contains(query)) ||
            (r.facilities != null && r.facilities.Exists(f => f.ToLower().Contains(query)))
        );
    }

    /// <summary>
    /// Retrieves the room mapped to a specific waypoint node ID.
    /// </summary>
    public RoomData GetRoomByWaypointId(int nodeId)
    {
        if (campusData == null || campusData.rooms == null) return null;
        return campusData.rooms.Find(r => r.waypointNodeId == nodeId);
    }

    /// <summary>
    /// Generates a realistic sample campus for fallback.
    /// </summary>
    private void GenerateSampleCampus()
    {
        campusData = new CampusData
        {
            buildingName = "Engineering Block A",
            buildingCode = "ENG-A",
            totalFloors = 2,
            amenities = new List<string> { "Wheelchair Access", "WiFi", "Cafeteria" },
            rooms = new List<RoomData>
            {
                // Floor 1 Rooms (Y = 0)
                new RoomData {
                    roomId = "ENTRY", roomName = "Main Entrance", roomType = "Entrance", capacity = 100, floorNumber = 1,
                    description = "Main entrance of the engineering block.",
                    mapPosition = new Vector3(0.5f, 0f, 0.1f), waypointNodeId = 0
                },
                new RoomData {
                    roomId = "CS101", roomName = "CS Lab 1", roomType = "Lab", capacity = 40, floorNumber = 1,
                    description = "First-year computer science laboratory.", facilities = new List<string>{"Computers", "Projector"},
                    mapPosition = new Vector3(0.2f, 0f, 0.4f), waypointNodeId = 3,
                    schedule = new List<EventData> {
                        new EventData { eventName = "Intro to Programming", startTime = "09:00", endTime = "11:00", eventType = "Lecture", organizer = "Dr. Smith" }
                    }
                },
                new RoomData {
                    roomId = "CS102", roomName = "CS Lab 2", roomType = "Lab", capacity = 40, floorNumber = 1,
                    description = "Advanced computer science laboratory.", facilities = new List<string>{"Computers", "Projector"},
                    mapPosition = new Vector3(0.2f, 0f, 0.6f), waypointNodeId = 4,
                    schedule = new List<EventData> {
                        new EventData { eventName = "Data Structures", startTime = "11:30", endTime = "13:30", eventType = "Lecture", organizer = "Prof. Johnson" }
                    }
                },
                new RoomData {
                    roomId = "EC101", roomName = "Electronics Lab", roomType = "Lab", capacity = 30, floorNumber = 1,
                    description = "Basic electronics circuit lab.", facilities = new List<string>{"Oscilloscopes", "Soldering Stations"},
                    mapPosition = new Vector3(0.8f, 0f, 0.4f), waypointNodeId = 7,
                    schedule = new List<EventData> {
                        new EventData { eventName = "Circuit Design", startTime = "14:00", endTime = "16:00", eventType = "Workshop", organizer = "Dr. Lee" }
                    }
                },
                new RoomData {
                    roomId = "HALL1", roomName = "Seminar Hall", roomType = "Auditorium", capacity = 150, floorNumber = 1,
                    description = "Main ground floor seminar hall.", facilities = new List<string>{"Projector", "Microphone", "AC"},
                    mapPosition = new Vector3(0.5f, 0f, 0.8f), waypointNodeId = 5,
                    schedule = new List<EventData> {
                        new EventData { eventName = "Tech Talk", startTime = "16:00", endTime = "18:00", eventType = "Other", organizer = "CS Club" }
                    }
                },
                new RoomData {
                    roomId = "LIB", roomName = "Library", roomType = "Library", capacity = 100, floorNumber = 1,
                    description = "Quiet study area with reference books.", facilities = new List<string>{"WiFi", "Study Desks"},
                    mapPosition = new Vector3(0.8f, 0f, 0.6f), waypointNodeId = 8
                },
                new RoomData {
                    roomId = "CAFE", roomName = "Cafeteria", roomType = "Cafeteria", capacity = 80, floorNumber = 1,
                    description = "Food and beverages area.", facilities = new List<string>{"WiFi", "Food"},
                    mapPosition = new Vector3(0.8f, 0f, 0.2f), waypointNodeId = 9
                },
                new RoomData {
                    roomId = "WC1", roomName = "Restroom F1", roomType = "Restroom", capacity = 10, floorNumber = 1,
                    description = "Ground floor restrooms.",
                    mapPosition = new Vector3(0.2f, 0f, 0.2f), waypointNodeId = 2
                },
                new RoomData {
                    roomId = "STAIR1", roomName = "Staircase to F2", roomType = "Entrance", capacity = 20, floorNumber = 1,
                    description = "Stairs leading up to floor 2.",
                    mapPosition = new Vector3(0.5f, 0f, 0.3f), waypointNodeId = 10
                },
                
                // Floor 2 Rooms (Y = 3)
                new RoomData {
                    roomId = "CS201", roomName = "Advanced CS Lab", roomType = "Lab", capacity = 30, floorNumber = 2,
                    description = "High-performance computing lab.", facilities = new List<string>{"Workstations", "Servers"},
                    mapPosition = new Vector3(0.2f, 3f, 0.4f), waypointNodeId = 14,
                    schedule = new List<EventData> {
                        new EventData { eventName = "AI & ML", startTime = "10:00", endTime = "12:00", eventType = "Lecture", organizer = "Dr. Robot" }
                    }
                },
                new RoomData {
                    roomId = "RL201", roomName = "Research Lab", roomType = "Lab", capacity = 15, floorNumber = 2,
                    description = "Post-graduate research facility.", facilities = new List<string>{"Quiet Zone"},
                    mapPosition = new Vector3(0.2f, 3f, 0.6f), waypointNodeId = 15
                },
                new RoomData {
                    roomId = "FAC201", roomName = "Faculty Office", roomType = "Office", capacity = 10, floorNumber = 2,
                    description = "Professors' cabins.",
                    mapPosition = new Vector3(0.8f, 3f, 0.4f), waypointNodeId = 18
                },
                new RoomData {
                    roomId = "CONF201", roomName = "Conference Room", roomType = "Auditorium", capacity = 30, floorNumber = 2,
                    description = "Meeting room for students and staff.", facilities = new List<string>{"Projector", "Video Conferencing"},
                    mapPosition = new Vector3(0.8f, 3f, 0.6f), waypointNodeId = 19,
                    schedule = new List<EventData> {
                        new EventData { eventName = "Department Meeting", startTime = "13:00", endTime = "14:00", eventType = "Other", organizer = "HOD" }
                    }
                },
                new RoomData {
                    roomId = "WC2", roomName = "Restroom F2", roomType = "Restroom", capacity = 10, floorNumber = 2,
                    description = "First floor restrooms.",
                    mapPosition = new Vector3(0.2f, 3f, 0.2f), waypointNodeId = 13
                },
                new RoomData {
                    roomId = "STAIR2", roomName = "Staircase Landing", roomType = "Entrance", capacity = 20, floorNumber = 2,
                    description = "Stairs connecting from floor 1.",
                    mapPosition = new Vector3(0.5f, 3f, 0.3f), waypointNodeId = 11
                }
            }
        };
    }
}
