using System.Collections.Generic;
using UnityEngine;

// ============================================================
// WaypointGraph — CSE Department Block navigation network
// All worldPositions = meters relative to Main Entrance (0,0,0)
// Z+ = forward into building | X+ = right | Y = height
// Part of: CampusAR Navigator
// ============================================================
public class WaypointGraph : MonoBehaviour
{
    public static WaypointGraph Instance { get; private set; }
    [SerializeField] private List<WaypointNode> nodes = new List<WaypointNode>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildSampleGraph();
            Debug.Log($"[WaypointGraph] Built {nodes.Count} nodes");
        }
        else Destroy(gameObject);
    }

    public WaypointNode GetNode(int id) =>
        nodes.Find(n => n.id == id);

    public WaypointNode GetClosestNodeToWorldPos(Vector3 pos)
    {
        WaypointNode closest = null;
        float minDst = float.MaxValue;
        foreach (var n in nodes)
        {
            float d = Vector3.Distance(n.worldPosition, pos);
            if (d < minDst) { minDst = d; closest = n; }
        }
        return closest;
    }

    public WaypointNode GetClosestNodeOnFloor(Vector2 mapPos, int floor)
    {
        WaypointNode closest = null;
        float minDst = float.MaxValue;
        foreach (var n in nodes)
        {
            if (n.floorNumber != floor) continue;
            float d = Vector2.Distance(n.mapPosition, mapPos);
            if (d < minDst) { minDst = d; closest = n; }
        }
        return closest;
    }

    public List<WaypointNode> GetNodesOnFloor(int floor) =>
        nodes.FindAll(n => n.floorNumber == floor);

    private void BuildSampleGraph()
    {
        nodes.Clear();

        // FLOOR 1 — all positions relative to entrance at (0,0,0)
        Add(0,  0f,  0f,  0f,  0.50f, 0.05f, "Main Entrance",        1, false);
        Add(1,  0f,  0f,  5f,  0.50f, 0.15f, "Corridor Start",       1, false);
        Add(2,  3f,  0f,  8f,  0.60f, 0.25f, "Corridor East",        1, false);
        Add(3,  0f,  0f, 12f,  0.50f, 0.35f, "Corridor Centre",      1, false);
        Add(4,  4f,  0f, 12f,  0.65f, 0.35f, "Canteen",              1, false);
        Add(5, -2f,  0f,  8f,  0.40f, 0.25f, "Staircase",            1, true);
        Add(6,  2f,  0f,  8f,  0.55f, 0.25f, "Lift",                 1, false);
        Add(7, -5f,  0f, 15f,  0.35f, 0.42f, "Corridor West",        1, false);
        Add(8, -8f,  0f, 20f,  0.25f, 0.55f, "Corridor West Junc",   1, false);
        Add(9, -8f,  0f, 25f,  0.25f, 0.65f, "Seminar Hall",         1, false);
        Add(10,-15f, 0f, 25f,  0.12f, 0.65f, "Corridor Far West",    1, false);
        Add(11,-20f, 0f, 28f,  0.05f, 0.72f, "Michael Lab",          1, false);
        Add(12,-18f, 0f, 28f,  0.08f, 0.72f, "Faraday Lab",          1, false);
        Add(13,-12f, 0f, 22f,  0.17f, 0.58f, "CSE-B 2nd Year",       1, false);
        Add(14, -7f, 0f, 18f,  0.30f, 0.48f, "CSE-A 2nd Year",       1, false);
        Add(15,  5f, 0f, 15f,  0.65f, 0.42f, "Lecture Room",         1, false);
        Add(16, -2f, 0f, 15f,  0.42f, 0.42f, "Club Common Room",     1, false);
        Add(17,-10f, 0f, 20f,  0.22f, 0.55f, "3rd Year CSE-A",       1, false);
        Add(18,  8f, 0f, 20f,  0.72f, 0.55f, "HoD Office",           1, false);
        Add(19,  6f, 0f, 12f,  0.68f, 0.35f, "Staff Room",           1, false);
        Add(20,-14f, 0f, 22f,  0.14f, 0.58f, "Men's Washroom",       1, false);
        Add(21,-13f, 0f, 22f,  0.16f, 0.58f, "Ladies Washroom",      1, false);
        Add(22,-10f, 0f, 18f,  0.22f, 0.50f, "Boosed Room",          1, false);
        Add(23, -1f, 0f, 15f,  0.44f, 0.42f, "2nd Year CSE",         1, false);
        Add(24, -6f, 0f, 18f,  0.32f, 0.48f, "3rd Year CSE",         1, false);

        // FLOOR 2
        Add(25, -2f, 3f,  8f,  0.40f, 0.25f, "Staircase F2",        2, true);
        Add(26,  0f, 3f, 12f,  0.50f, 0.35f, "Floor 2 Corridor",    2, false);

        // FLOOR 1 CONNECTIONS
        C(0,1); C(1,2); C(1,3); C(1,5); C(1,6);
        C(2,3); C(2,18); C(2,19);
        C(3,4); C(3,7); C(3,15); C(3,16); C(3,23);
        C(7,8); C(7,14); C(7,24);
        C(8,9); C(8,10); C(8,13); C(8,17); C(8,22);
        C(10,11); C(10,12); C(10,20); C(10,21);
        C(5,25); // stairs F1->F2

        // FLOOR 2 CONNECTIONS
        C(25,26);

        Debug.Log($"[WaypointGraph] Total nodes: {nodes.Count}");
    }

    private void Add(int id, float x, float y, float z,
        float mx, float my, string label, int floor, bool stair)
    {
        var n = new WaypointNode(id,
            new Vector3(x, y, z),
            new Vector2(mx, my),
            label, floor);
        n.isStaircase = stair;
        nodes.Add(n);
    }

    private void C(int a, int b)
    {
        var na = GetNode(a);
        var nb = GetNode(b);
        if (na == null || nb == null)
        {
            Debug.LogWarning($"[WaypointGraph] Missing node: {a} or {b}");
            return;
        }
        if (!na.connectedNodeIds.Contains(b)) na.connectedNodeIds.Add(b);
        if (!nb.connectedNodeIds.Contains(a)) nb.connectedNodeIds.Add(a);
    }

    private void OnDrawGizmos()
    {
        if (nodes == null) return;
        foreach (var node in nodes)
        {
            Gizmos.color = node.isStaircase ? Color.yellow : Color.cyan;
            Gizmos.DrawSphere(node.worldPosition, 0.3f);
            foreach (var conn in node.connectedNodeIds)
            {
                var t = GetNode(conn);
                if (t != null && conn > node.id)
                {
                    Gizmos.color = Color.white;
                    Gizmos.DrawLine(node.worldPosition, t.worldPosition);
                }
            }
        }
    }
}