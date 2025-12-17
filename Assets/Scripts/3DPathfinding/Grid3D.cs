using UnityEngine;
using System.Collections.Generic;
using Sirenix.OdinInspector;

public class Grid3D : MonoBehaviour
{
    [FoldoutGroup("Grid Settings")]
    [SerializeField] private Vector3 _gridWorldSize = new Vector3(50, 20, 50);

    [FoldoutGroup("Grid Settings")]
    [SerializeField] private float _nodeRadius = 0.5f;

    [FoldoutGroup("Grid Settings")]
    [SerializeField, Tooltip("Radius of the agent (drone) that will navigate the grid")]
    private float _agentRadius = 1f;

    [FoldoutGroup("Grid Settings")]
    [SerializeField, Tooltip("Additional buffer space around the agent for safer navigation")]
    private float _avoidanceBuffer = 0.5f;

    [FoldoutGroup("Grid Settings")]
    [SerializeField] private LayerMask _obstacleLayer;

    [FoldoutGroup("Visualization")]
    [SerializeField] private bool _displayGridGizmos = true;

    [FoldoutGroup("Visualization")]
    [SerializeField] private bool _displayNodes = true;

    [FoldoutGroup("Visualization")]
    [SerializeField] private bool _displayWireframeNodes = false;

    [FoldoutGroup("Visualization")]
    [SerializeField] private Color _walkableColor = new Color(1, 1, 1, 0.3f);

    [FoldoutGroup("Visualization")]
    [SerializeField] private Color _unwalkableColor = new Color(1, 0, 0, 0.3f);

    [FoldoutGroup("Visualization")]
    [SerializeField] private Color _nodeWireframeColor = new Color(0, 1, 0, 0.5f);

    [FoldoutGroup("Visualization")]
    [SerializeField] private bool _showAgentCheckRadius = true;

    [FoldoutGroup("Visualization")]
    [SerializeField] private Color _agentCheckRadiusColor = new Color(1, 0.5f, 0, 0.3f);

    private Node3D[,,] _grid;
    private float _nodeDiameter;
    private int _gridSizeX, _gridSizeY, _gridSizeZ;

    private void Awake()
    {
        CreateGrid();
    }

    public int MaxSize => _gridSizeX * _gridSizeY * _gridSizeZ;

    public float GetAgentRadius()
    {
        return _agentRadius;
    }

    public float GetAvoidanceBuffer()
    {
        return _avoidanceBuffer;
    }

    public float GetTotalCheckRadius()
    {
        return _agentRadius + _avoidanceBuffer;
    }

    private void CreateGrid()
    {
        _nodeDiameter = _nodeRadius * 2;
        _gridSizeX = Mathf.RoundToInt(_gridWorldSize.x / _nodeDiameter);
        _gridSizeY = Mathf.RoundToInt(_gridWorldSize.y / _nodeDiameter);
        _gridSizeZ = Mathf.RoundToInt(_gridWorldSize.z / _nodeDiameter);

        _grid = new Node3D[_gridSizeX, _gridSizeY, _gridSizeZ];
        Vector3 worldBottomLeft = transform.position - Vector3.right * _gridWorldSize.x / 2
                                                      - Vector3.up * _gridWorldSize.y / 2
                                                      - Vector3.forward * _gridWorldSize.z / 2;

        for (int x = 0; x < _gridSizeX; x++)
        {
            for (int y = 0; y < _gridSizeY; y++)
            {
                for (int z = 0; z < _gridSizeZ; z++)
                {
                    Vector3 worldPoint = worldBottomLeft + Vector3.right * (x * _nodeDiameter + _nodeRadius)
                                                          + Vector3.up * (y * _nodeDiameter + _nodeRadius)
                                                          + Vector3.forward * (z * _nodeDiameter + _nodeRadius);

                    // Check if agent (drone) can fit at this position with buffer
                    float checkRadius = _agentRadius + _avoidanceBuffer;
                    bool walkable = !Physics.CheckSphere(worldPoint, checkRadius, _obstacleLayer);
                    _grid[x, y, z] = new Node3D(walkable, worldPoint, x, y, z);
                }
            }
        }
    }

    public Node3D GetNodeFromWorldPoint(Vector3 worldPosition)
    {
        Vector3 localPos = worldPosition - (transform.position - _gridWorldSize / 2);

        float percentX = Mathf.Clamp01(localPos.x / _gridWorldSize.x);
        float percentY = Mathf.Clamp01(localPos.y / _gridWorldSize.y);
        float percentZ = Mathf.Clamp01(localPos.z / _gridWorldSize.z);

        int x = Mathf.Clamp(Mathf.RoundToInt((_gridSizeX - 1) * percentX), 0, _gridSizeX - 1);
        int y = Mathf.Clamp(Mathf.RoundToInt((_gridSizeY - 1) * percentY), 0, _gridSizeY - 1);
        int z = Mathf.Clamp(Mathf.RoundToInt((_gridSizeZ - 1) * percentZ), 0, _gridSizeZ - 1);

        return _grid[x, y, z];
    }

    public List<Node3D> GetNeighbors(Node3D node)
    {
        List<Node3D> neighbors = new List<Node3D>();

        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                for (int z = -1; z <= 1; z++)
                {
                    if (x == 0 && y == 0 && z == 0)
                        continue;

                    int checkX = node.GridX + x;
                    int checkY = node.GridY + y;
                    int checkZ = node.GridZ + z;

                    if (checkX >= 0 && checkX < _gridSizeX &&
                        checkY >= 0 && checkY < _gridSizeY &&
                        checkZ >= 0 && checkZ < _gridSizeZ)
                    {
                        neighbors.Add(_grid[checkX, checkY, checkZ]);
                    }
                }
            }
        }

        return neighbors;
    }

    [Button("Rebuild Grid")]
    private void RebuildGrid()
    {
        CreateGrid();
    }

    [Button("Set Agent Radius From Drone")]
    public void SetAgentRadiusFromDrone(GameObject drone)
    {
        if (drone == null)
        {
            Debug.LogWarning("Drone object is null!");
            return;
        }

        Collider collider = drone.GetComponent<Collider>();
        if (collider == null)
        {
            Debug.LogWarning("Drone has no collider!");
            return;
        }

        // Calculate the maximum extent of the collider
        Bounds bounds = collider.bounds;
        float maxExtent = Mathf.Max(bounds.extents.x, bounds.extents.y, bounds.extents.z);

        _agentRadius = maxExtent;
        Debug.Log($"Agent radius set to {_agentRadius} based on drone collider");

        // Rebuild grid with new agent radius
        CreateGrid();
    }

    private void OnDrawGizmos()
    {
        // Draw grid bounds
        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(transform.position, _gridWorldSize);

        // Draw agent check radius at grid center for reference
        if (_showAgentCheckRadius)
        {
            Gizmos.color = _agentCheckRadiusColor;
            float checkRadius = _agentRadius + _avoidanceBuffer;
            Gizmos.DrawWireSphere(transform.position, checkRadius);

            // Draw inner agent radius
            Gizmos.color = new Color(1, 1, 0, 0.5f);
            Gizmos.DrawWireSphere(transform.position, _agentRadius);
        }

        if (_grid != null && _displayGridGizmos)
        {
            if (_displayNodes)
            {
                // Draw individual nodes as cubes
                foreach (Node3D node in _grid)
                {
                    Gizmos.color = node.Walkable ? _walkableColor : _unwalkableColor;

                    if (_displayWireframeNodes)
                    {
                        // Draw wireframe cube
                        DrawWireCube(node.WorldPosition, Vector3.one * (_nodeDiameter - 0.05f), _nodeWireframeColor);
                    }
                    else
                    {
                        // Draw solid cube representing the node
                        Gizmos.DrawCube(node.WorldPosition, Vector3.one * (_nodeDiameter - 0.05f));
                    }
                }
            }
        }
    }

    private void DrawWireCube(Vector3 center, Vector3 size, Color color)
    {
        Vector3 halfSize = size / 2f;

        // Define the 8 corners of the cube
        Vector3[] corners = new Vector3[8];
        corners[0] = center + new Vector3(-halfSize.x, -halfSize.y, -halfSize.z);
        corners[1] = center + new Vector3(halfSize.x, -halfSize.y, -halfSize.z);
        corners[2] = center + new Vector3(halfSize.x, -halfSize.y, halfSize.z);
        corners[3] = center + new Vector3(-halfSize.x, -halfSize.y, halfSize.z);
        corners[4] = center + new Vector3(-halfSize.x, halfSize.y, -halfSize.z);
        corners[5] = center + new Vector3(halfSize.x, halfSize.y, -halfSize.z);
        corners[6] = center + new Vector3(halfSize.x, halfSize.y, halfSize.z);
        corners[7] = center + new Vector3(-halfSize.x, halfSize.y, halfSize.z);

        Gizmos.color = color;

        // Draw bottom face
        Gizmos.DrawLine(corners[0], corners[1]);
        Gizmos.DrawLine(corners[1], corners[2]);
        Gizmos.DrawLine(corners[2], corners[3]);
        Gizmos.DrawLine(corners[3], corners[0]);

        // Draw top face
        Gizmos.DrawLine(corners[4], corners[5]);
        Gizmos.DrawLine(corners[5], corners[6]);
        Gizmos.DrawLine(corners[6], corners[7]);
        Gizmos.DrawLine(corners[7], corners[4]);

        // Draw vertical edges
        Gizmos.DrawLine(corners[0], corners[4]);
        Gizmos.DrawLine(corners[1], corners[5]);
        Gizmos.DrawLine(corners[2], corners[6]);
        Gizmos.DrawLine(corners[3], corners[7]);
    }
}

public class Node3D
{
    public bool Walkable;
    public Vector3 WorldPosition;
    public int GridX;
    public int GridY;
    public int GridZ;

    public int GCost;
    public int HCost;
    public Node3D Parent;

    public Node3D(bool walkable, Vector3 worldPos, int gridX, int gridY, int gridZ)
    {
        Walkable = walkable;
        WorldPosition = worldPos;
        GridX = gridX;
        GridY = gridY;
        GridZ = gridZ;
    }

    public int FCost => GCost + HCost;
}