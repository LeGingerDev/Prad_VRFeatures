using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using LGD.Core;
using System.Linq;

public class TargetHandler : BaseBehaviour, IInteractable
{
    [FoldoutGroup("Target Points")]
    [SerializeField] private List<PositionMarker> _targetPoints = new List<PositionMarker>();

    [FoldoutGroup("Target Points")]
    [SerializeField, ReadOnly] private int _dronesCurrentlyTargeting = 0;

    [FoldoutGroup("Events")]
    [SerializeField] private UnityEvent<TargetHandler> _onTargetSet;

    void Awake()
    {
        _targetPoints = GetComponentsInChildren<PositionMarker>(true).ToList();
    }

    public void OnInteract()
    {
        TriggerTargetSet();
    }

    public void TriggerTargetSet()
    {
        _dronesCurrentlyTargeting++;
        Debug.Log($"Target set on {gameObject.name} (Total drones targeting: {_dronesCurrentlyTargeting})");

        Publish(TargetEventIds.ON_TARGETTED, this);
        _onTargetSet?.Invoke(this);
    }

    public void OnDroneDisengaged()
    {
        _dronesCurrentlyTargeting--;
        if (_dronesCurrentlyTargeting < 0)
            _dronesCurrentlyTargeting = 0;

        Debug.Log($"Drone disengaged from {gameObject.name} (Total drones targeting: {_dronesCurrentlyTargeting})");
    }

    public Vector3 GetRandomPosition(GameObject drone, out PositionMarker reservedMarker)
    {
        reservedMarker = null;

        if (_targetPoints == null || _targetPoints.Count == 0)
        {
            Debug.LogWarning($"No target points defined on {gameObject.name}, returning object position");
            return transform.position;
        }

        // Try to find an available position
        List<PositionMarker> availableMarkers = new List<PositionMarker>();
        foreach (PositionMarker marker in _targetPoints)
        {
            if (marker != null && !marker.IsOccupied())
            {
                availableMarkers.Add(marker);
            }
        }

        if (availableMarkers.Count == 0)
        {
            Debug.LogWarning($"All positions on {gameObject.name} are occupied! Returning object position");
            return transform.position;
        }

        // Get random available marker and reserve it
        int randomIndex = Random.Range(0, availableMarkers.Count);
        PositionMarker selectedMarker = availableMarkers[randomIndex];
        selectedMarker.Reserve(drone);
        reservedMarker = selectedMarker;

        return selectedMarker.transform.position;
    }

    public Vector3 GetPositionAtIndex(int index, GameObject drone, out PositionMarker reservedMarker)
    {
        reservedMarker = null;

        if (_targetPoints == null || _targetPoints.Count == 0)
        {
            Debug.LogWarning($"No target points defined on {gameObject.name}, returning object position");
            return transform.position;
        }

        if (index < 0 || index >= _targetPoints.Count)
        {
            Debug.LogWarning($"Index {index} out of range for target points, using random position instead");
            return GetRandomPosition(drone, out reservedMarker);
        }

        PositionMarker marker = _targetPoints[index];
        if (marker.IsOccupied())
        {
            Debug.LogWarning($"Position at index {index} is occupied, finding alternative");
            return GetRandomPosition(drone, out reservedMarker);
        }

        marker.Reserve(drone);
        reservedMarker = marker;
        return marker.transform.position;
    }

    public List<PositionMarker> GetAllTargetPoints()
    {
        return _targetPoints;
    }

    public void ReleaseAllPositions()
    {
        if (_targetPoints == null)
            return;

        foreach (PositionMarker marker in _targetPoints)
        {
            if (marker != null && marker.IsOccupied())
            {
                marker.Release();
            }
        }
    }

    public int GetTargetPointCount()
    {
        return _targetPoints != null ? _targetPoints.Count : 0;
    }

    [FoldoutGroup("Testing")]
    [Button("Trigger Target Set")]
    private void TestTriggerTargetSet()
    {
        TriggerTargetSet();
    }

    [FoldoutGroup("Testing")]
    [Button("Show Random Position")]
    private void TestRandomPosition()
    {
        Vector3 pos = GetRandomPosition(gameObject, out PositionMarker marker);
        Debug.Log($"Random position: {pos}, Marker: {(marker != null ? marker.name : "null")}");
    }

    [FoldoutGroup("Testing")]
    [Button("Release All Positions")]
    private void TestReleaseAll()
    {
        ReleaseAllPositions();
    }

    private void OnDrawGizmosSelected()
    {
        if (_targetPoints == null || _targetPoints.Count == 0)
            return;

        Gizmos.color = Color.cyan;

        foreach (PositionMarker marker in _targetPoints)
        {
            if (marker != null)
            {
                Gizmos.DrawLine(transform.position, marker.transform.position);
            }
        }
    }
}