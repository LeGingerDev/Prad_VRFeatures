using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class Pathfinder3D : MonoBehaviour
{
    [SerializeField] private Grid3D _grid;

    private void Awake()
    {
        if (_grid == null)
            _grid = GetComponent<Grid3D>();
    }

    public List<Vector3> FindPath(Vector3 startPos, Vector3 targetPos)
    {
        Node3D startNode = _grid.GetNodeFromWorldPoint(startPos);
        Node3D targetNode = _grid.GetNodeFromWorldPoint(targetPos);

        List<Node3D> openSet = new List<Node3D>();
        HashSet<Node3D> closedSet = new HashSet<Node3D>();
        openSet.Add(startNode);

        while (openSet.Count > 0)
        {
            Node3D currentNode = openSet[0];
            for (int i = 1; i < openSet.Count; i++)
            {
                if (openSet[i].FCost < currentNode.FCost ||
                    openSet[i].FCost == currentNode.FCost && openSet[i].HCost < currentNode.HCost)
                {
                    currentNode = openSet[i];
                }
            }

            openSet.Remove(currentNode);
            closedSet.Add(currentNode);

            if (currentNode == targetNode)
            {
                return RetracePath(startNode, targetNode);
            }

            foreach (Node3D neighbor in _grid.GetNeighbors(currentNode))
            {
                if (!neighbor.Walkable || closedSet.Contains(neighbor))
                    continue;

                int newMovementCostToNeighbor = currentNode.GCost + GetDistance(currentNode, neighbor);
                if (newMovementCostToNeighbor < neighbor.GCost || !openSet.Contains(neighbor))
                {
                    neighbor.GCost = newMovementCostToNeighbor;
                    neighbor.HCost = GetDistance(neighbor, targetNode);
                    neighbor.Parent = currentNode;

                    if (!openSet.Contains(neighbor))
                        openSet.Add(neighbor);
                }
            }
        }

        return new List<Vector3>(); // No path found
    }

    private List<Vector3> RetracePath(Node3D startNode, Node3D endNode)
    {
        List<Node3D> path = new List<Node3D>();
        Node3D currentNode = endNode;

        while (currentNode != startNode)
        {
            path.Add(currentNode);
            currentNode = currentNode.Parent;
        }

        path.Reverse();

        List<Vector3> waypoints = new List<Vector3>();
        foreach (Node3D node in path)
        {
            waypoints.Add(node.WorldPosition);
        }

        return SimplifyPath(waypoints);
    }

    private List<Vector3> SimplifyPath(List<Vector3> path)
    {
        if (path.Count <= 2)
            return path;

        List<Vector3> simplified = new List<Vector3> { path[0] };
        Vector3 previousDirection = (path[1] - path[0]).normalized;

        for (int i = 1; i < path.Count - 1; i++)
        {
            Vector3 currentDirection = (path[i + 1] - path[i]).normalized;

            // If direction changed significantly, add this waypoint
            if (Vector3.Angle(previousDirection, currentDirection) > 10f)
            {
                simplified.Add(path[i]);
                previousDirection = currentDirection;
            }
        }

        simplified.Add(path[path.Count - 1]); // Always add the final point
        return simplified;
    }

    private int GetDistance(Node3D nodeA, Node3D nodeB)
    {
        int dstX = Mathf.Abs(nodeA.GridX - nodeB.GridX);
        int dstY = Mathf.Abs(nodeA.GridY - nodeB.GridY);
        int dstZ = Mathf.Abs(nodeA.GridZ - nodeB.GridZ);

        // 3D distance calculation
        if (dstX > dstY)
        {
            if (dstX > dstZ)
                return 14 * dstY + 14 * dstZ + 10 * (dstX - Mathf.Max(dstY, dstZ));
            else
                return 14 * dstY + 14 * dstX + 10 * (dstZ - Mathf.Max(dstY, dstX));
        }
        else
        {
            if (dstY > dstZ)
                return 14 * dstX + 14 * dstZ + 10 * (dstY - Mathf.Max(dstX, dstZ));
            else
                return 14 * dstX + 14 * dstY + 10 * (dstZ - Mathf.Max(dstX, dstY));
        }
    }

    public Grid3D GetGrid()
    {
        return _grid;
    }
}