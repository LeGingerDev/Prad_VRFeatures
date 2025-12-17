using UnityEngine;
using System.Collections.Generic;
using Sirenix.OdinInspector;

public class BezierPathModifier : MonoBehaviour, IPathModifier
{
    [FoldoutGroup("Bezier Settings")]
    [SerializeField, Range(1, 50)] private int _pointsPerSegment = 10;

    [FoldoutGroup("Bezier Settings")]
    [SerializeField, Range(0f, 1f)] private float _curveSmoothness = 0.5f;

    [FoldoutGroup("Visualization")]
    [SerializeField] private bool _drawModifiedPath = true;

    [FoldoutGroup("Visualization")]
    [SerializeField] private Color _modifiedPathColor = Color.green;

    [FoldoutGroup("Visualization")]
    [SerializeField] private Color _controlPointColor = Color.yellow;

    [FoldoutGroup("Visualization")]
    [SerializeField] private bool _showControlPoints = true;

    [FoldoutGroup("Visualization")]
    [SerializeField] private float _pathLineWidth = 0.1f;

    private List<Vector3> _lastModifiedPath;

    public List<Vector3> ModifyPath(List<Vector3> originalPath)
    {
        if (originalPath == null || originalPath.Count < 2)
            return originalPath;

        if (originalPath.Count == 2)
        {
            // For just 2 points, create a simple interpolated line
            _lastModifiedPath = InterpolateSegment(originalPath[0], originalPath[1], _pointsPerSegment);
            return _lastModifiedPath;
        }

        List<Vector3> smoothPath = new List<Vector3>();

        // Add first point
        smoothPath.Add(originalPath[0]);

        // Create bezier curves between waypoints
        for (int i = 0; i < originalPath.Count - 1; i++)
        {
            Vector3 p0 = originalPath[i];
            Vector3 p3 = originalPath[i + 1];

            // Calculate control points
            Vector3 p1 = CalculateControlPoint(originalPath, i, true);
            Vector3 p2 = CalculateControlPoint(originalPath, i + 1, false);

            // Generate bezier curve points
            List<Vector3> curvePoints = GenerateBezierCurve(p0, p1, p2, p3, _pointsPerSegment);

            // Add curve points (skip first point to avoid duplicates)
            for (int j = 1; j < curvePoints.Count; j++)
            {
                smoothPath.Add(curvePoints[j]);
            }
        }

        _lastModifiedPath = smoothPath;
        return smoothPath;
    }

    private Vector3 CalculateControlPoint(List<Vector3> waypoints, int index, bool isForward)
    {
        Vector3 current = waypoints[index];

        if (isForward)
        {
            // Control point ahead of current waypoint
            if (index < waypoints.Count - 1)
            {
                Vector3 direction = (waypoints[index + 1] - current).normalized;
                float distance = Vector3.Distance(current, waypoints[index + 1]);
                return current + direction * (distance * _curveSmoothness);
            }
        }
        else
        {
            // Control point behind current waypoint
            if (index > 0)
            {
                Vector3 direction = (current - waypoints[index - 1]).normalized;
                float distance = Vector3.Distance(waypoints[index - 1], current);
                return current - direction * (distance * _curveSmoothness);
            }
        }

        return current;
    }

    private List<Vector3> GenerateBezierCurve(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, int segments)
    {
        List<Vector3> points = new List<Vector3>();

        for (int i = 0; i <= segments; i++)
        {
            float t = i / (float)segments;
            Vector3 point = CalculateBezierPoint(t, p0, p1, p2, p3);
            points.Add(point);
        }

        return points;
    }

    private Vector3 CalculateBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
    {
        float u = 1 - t;
        float tt = t * t;
        float uu = u * u;
        float uuu = uu * u;
        float ttt = tt * t;

        Vector3 point = uuu * p0; // (1-t)^3 * P0
        point += 3 * uu * t * p1; // 3(1-t)^2 * t * P1
        point += 3 * u * tt * p2; // 3(1-t) * t^2 * P2
        point += ttt * p3;         // t^3 * P3

        return point;
    }

    private List<Vector3> InterpolateSegment(Vector3 start, Vector3 end, int segments)
    {
        List<Vector3> points = new List<Vector3>();

        for (int i = 0; i <= segments; i++)
        {
            float t = i / (float)segments;
            points.Add(Vector3.Lerp(start, end, t));
        }

        return points;
    }

    public void DrawGizmos(List<Vector3> modifiedPath)
    {
        if (!_drawModifiedPath || modifiedPath == null || modifiedPath.Count < 2)
            return;

        // Draw the smooth path
        Gizmos.color = _modifiedPathColor;
        for (int i = 0; i < modifiedPath.Count - 1; i++)
        {
            Gizmos.DrawLine(modifiedPath[i], modifiedPath[i + 1]);
            Gizmos.DrawSphere(modifiedPath[i], _pathLineWidth);
        }
        Gizmos.DrawSphere(modifiedPath[modifiedPath.Count - 1], _pathLineWidth);
    }

    private void OnDrawGizmos()
    {
        if (_lastModifiedPath != null && _lastModifiedPath.Count > 0)
        {
            DrawGizmos(_lastModifiedPath);
        }
    }

    public int GetPointsPerSegment()
    {
        return _pointsPerSegment;
    }

    public float GetCurveSmoothness()
    {
        return _curveSmoothness;
    }
}