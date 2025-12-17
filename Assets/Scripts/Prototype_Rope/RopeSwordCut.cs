using UnityEngine;
using Obi;
using System.Collections.Generic;

public class RopeSwordCut : MonoBehaviour
{
    [SerializeField] private Transform _bladeStart; // Handle end
    [SerializeField] private Transform _bladeEnd;   // Tip
    [SerializeField] private int _bladeSampleCount = 5; // How many points to check along blade
    [SerializeField] private float _cutDistanceThreshold = 0.1f;
    [SerializeField] private float _minVelocityToCut = 1f;
    [SerializeField] private LayerMask _ropeLayerMask; // Only cut ropes on these layers

    private List<Vector3> _previousBladePositions = new List<Vector3>();
    private List<Vector3> _currentBladePositions = new List<Vector3>();
    private bool _cutQueued;

    private void Awake()
    {
        InitializeBladePositions();
    }

    private void InitializeBladePositions()
    {
        for (int i = 0; i < _bladeSampleCount; i++)
        {
            _previousBladePositions.Add(Vector3.zero);
            _currentBladePositions.Add(Vector3.zero);
        }

        UpdateBladePositions(_previousBladePositions);
    }

    private void LateUpdate()
    {
        UpdateBladePositions(_currentBladePositions);
        CheckForCuts();

        // Copy current to previous for next frame
        for (int i = 0; i < _bladeSampleCount; i++)
        {
            _previousBladePositions[i] = _currentBladePositions[i];
        }
    }

    private void UpdateBladePositions(List<Vector3> positions)
    {
        for (int i = 0; i < _bladeSampleCount; i++)
        {
            float t = i / (float)(_bladeSampleCount - 1);
            positions[i] = Vector3.Lerp(_bladeStart.position, _bladeEnd.position, t);
        }
    }

    private void CheckForCuts()
    {
        // Calculate average velocity across blade
        float totalVelocity = 0f;
        for (int i = 0; i < _bladeSampleCount; i++)
        {
            totalVelocity += (_currentBladePositions[i] - _previousBladePositions[i]).magnitude;
        }
        float avgVelocity = (totalVelocity / _bladeSampleCount) / Time.deltaTime;

        if (avgVelocity >= _minVelocityToCut)
        {
            PerformCutCheck();
        }
    }

    private void PerformCutCheck()
    {
        // Find all ObiRope components in the scene
        ObiRope[] allRopes = FindObjectsOfType<ObiRope>();

        foreach (ObiRope rope in allRopes)
        {
            // Check layer mask
            if ((_ropeLayerMask.value & (1 << rope.gameObject.layer)) == 0)
                continue;

            CheckRopeForCut(rope);
        }
    }

    private void CheckRopeForCut(ObiRope rope)
    {
        bool ropeCut = false;

        for (int i = 0; i < rope.elements.Count; ++i)
        {
            Vector3 ropePoint1 = rope.solver.transform.TransformPoint(rope.solver.positions[rope.elements[i].particle1]);
            Vector3 ropePoint2 = rope.solver.transform.TransformPoint(rope.solver.positions[rope.elements[i].particle2]);

            // Check each segment of the blade against this rope element
            for (int j = 0; j < _bladeSampleCount - 1; j++)
            {
                Vector3 bladeSegmentStart = _previousBladePositions[j];
                Vector3 bladeSegmentEnd = _currentBladePositions[j];

                if (LineSegmentIntersection3D(bladeSegmentStart, bladeSegmentEnd, ropePoint1, ropePoint2, out float distance))
                {
                    if (distance <= _cutDistanceThreshold)
                    {
                        ropeCut = true;
                        rope.Tear(rope.elements[i]);
                        break; // Don't cut the same element multiple times
                    }
                }
            }

            if (ropeCut) break; // Move to next rope after cutting this one
        }

        if (ropeCut)
        {
            rope.RebuildConstraintsFromElements();
        }
    }

    private bool LineSegmentIntersection3D(Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, out float distance)
    {
        Vector3 d1 = p2 - p1;
        Vector3 d2 = p4 - p3;
        Vector3 r = p1 - p3;

        float a = Vector3.Dot(d1, d1);
        float e = Vector3.Dot(d2, d2);
        float f = Vector3.Dot(d2, r);

        float b = Vector3.Dot(d1, d2);
        float c = Vector3.Dot(d1, r);
        float denom = a * e - b * b;

        if (Mathf.Approximately(denom, 0f))
        {
            distance = float.MaxValue;
            return false;
        }

        float s = Mathf.Clamp01((b * f - c * e) / denom);
        float t = Mathf.Clamp01((a * f - b * c) / denom);

        Vector3 closestPoint1 = p1 + s * d1;
        Vector3 closestPoint2 = p3 + t * d2;

        distance = Vector3.Distance(closestPoint1, closestPoint2);
        return true;
    }

    // Optional: Visualize the blade segments in editor
    private void OnDrawGizmos()
    {
        if (_bladeStart == null || _bladeEnd == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawLine(_bladeStart.position, _bladeEnd.position);

        // Draw sample points
        for (int i = 0; i < _bladeSampleCount; i++)
        {
            float t = i / (float)(_bladeSampleCount - 1);
            Vector3 point = Vector3.Lerp(_bladeStart.position, _bladeEnd.position, t);
            Gizmos.DrawWireSphere(point, 0.02f);
        }
    }
}