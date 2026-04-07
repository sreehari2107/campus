using System.Collections.Generic;
using UnityEngine;

// ============================================================
// AStarPathfinder — Computes the shortest path using A*
// Part of: CampusAR Navigator
// ============================================================
public class AStarPathfinder : MonoBehaviour
{
    public static AStarPathfinder Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    /// <summary>
    /// Finds the shortest path between a starting room and destination room.
    /// </summary>
    public List<WaypointNode> FindPathFromRoom(string startRoomId, string endRoomId)
    {
        if (CampusDataManager.Instance == null) return null;
        
        var startRoom = CampusDataManager.Instance.GetRoom(startRoomId);
        var endRoom = CampusDataManager.Instance.GetRoom(endRoomId);
        
        if (startRoom == null || endRoom == null) return null;
        
        return FindPath(startRoom.waypointNodeId, endRoom.waypointNodeId);
    }

    /// <summary>
    /// Finds the shortest sequence of nodes from start to end using A*.
    /// </summary>
    public List<WaypointNode> FindPath(int startNodeId, int endNodeId)
    {
        var startNode = WaypointGraph.Instance.GetNode(startNodeId);
        var endNode = WaypointGraph.Instance.GetNode(endNodeId);

        if (startNode == null || endNode == null) return null;

        List<int> openSet = new List<int> { startNodeId };
        Dictionary<int, int> cameFrom = new Dictionary<int, int>();
        Dictionary<int, float> gScore = new Dictionary<int, float> { { startNodeId, 0 } };
        Dictionary<int, float> fScore = new Dictionary<int, float> { { startNodeId, Heuristic(startNode, endNode) } };

        while (openSet.Count > 0)
        {
            int currentId = GetLowestFScore(openSet, fScore);
            
            if (currentId == endNodeId)
            {
                var path = ReconstructPath(cameFrom, currentId);
                LogPathDetails(path);
                return path;
            }

            openSet.Remove(currentId);
            var currentNode = WaypointGraph.Instance.GetNode(currentId);

            foreach (var neighborId in currentNode.connectedNodeIds)
            {
                var neighbor = WaypointGraph.Instance.GetNode(neighborId);
                float tentativeG = gScore[currentId] + Vector3.Distance(currentNode.worldPosition, neighbor.worldPosition);

                if (!gScore.ContainsKey(neighborId) || tentativeG < gScore[neighborId])
                {
                    cameFrom[neighborId] = currentId;
                    gScore[neighborId] = tentativeG;
                    fScore[neighborId] = tentativeG + Heuristic(neighbor, endNode);
                    
                    if (!openSet.Contains(neighborId))
                    {
                        openSet.Add(neighborId);
                    }
                }
            }
        }

        Debug.LogWarning($"[AStarPathfinder] No path found between {startNodeId} and {endNodeId}");
        return null;
    }

    private float Heuristic(WaypointNode a, WaypointNode b)
    {
        return Vector3.Distance(a.worldPosition, b.worldPosition);
    }

    private int GetLowestFScore(List<int> openSet, Dictionary<int, float> fScore)
    {
        int bestId = openSet[0];
        float bestScore = float.MaxValue;
        
        foreach (int id in openSet)
        {
            if (fScore.ContainsKey(id) && fScore[id] < bestScore)
            {
                bestScore = fScore[id];
                bestId = id;
            }
        }
        return bestId;
    }

    private List<WaypointNode> ReconstructPath(Dictionary<int, int> cameFrom, int current)
    {
        List<WaypointNode> path = new List<WaypointNode>();
        path.Add(WaypointGraph.Instance.GetNode(current));
        
        while (cameFrom.ContainsKey(current))
        {
            current = cameFrom[current];
            path.Add(WaypointGraph.Instance.GetNode(current));
        }
        
        path.Reverse();
        return path;
    }

    private void LogPathDetails(List<WaypointNode> path)
    {
        float totalDist = 0;
        for (int i = 0; i < path.Count - 1; i++)
        {
            totalDist += Vector3.Distance(path[i].worldPosition, path[i+1].worldPosition);
        }
        Debug.Log($"[AStarPathfinder] Path found! Nodes: {path.Count}, Est Distance: {totalDist.ToString("F1")}m");
    }
}
