using UnityEngine;
using Sirenix.OdinInspector;

public class PositionMarker : MonoBehaviour
{
    [FoldoutGroup("Status")]
    [SerializeField, ReadOnly] private bool _isOccupied;

    [FoldoutGroup("Status")]
    [SerializeField, ReadOnly] private GameObject _occupyingDrone;

    [FoldoutGroup("Visualization")]
    [SerializeField] private bool _drawGizmo = true;

    [FoldoutGroup("Visualization")]
    [SerializeField] private Color _availableColor = Color.green;

    [FoldoutGroup("Visualization")]
    [SerializeField] private Color _occupiedColor = Color.red;

    [FoldoutGroup("Visualization")]
    [SerializeField] private float _gizmoRadius = 0.5f;

    public bool Reserve(GameObject drone)
    {
        if (_isOccupied)
        {
            Debug.LogWarning($"Position {gameObject.name} is already occupied by {_occupyingDrone.name}");
            return false;
        }

        _isOccupied = true;
        _occupyingDrone = drone;
        Debug.Log($"Position {gameObject.name} reserved by {drone.name}");
        return true;
    }

    public void Release()
    {
        if (!_isOccupied)
        {
            Debug.LogWarning($"Position {gameObject.name} was not occupied");
            return;
        }

        Debug.Log($"Position {gameObject.name} released by {_occupyingDrone.name}");
        _occupyingDrone = null;
        _isOccupied = false;
    }

    public bool IsOccupied()
    {
        return _isOccupied;
    }

    public GameObject GetOccupyingDrone()
    {
        return _occupyingDrone;
    }

    [FoldoutGroup("Testing")]
    [Button("Force Release")]
    private void ForceRelease()
    {
        Release();
    }

    private void OnDrawGizmos()
    {
        if (!_drawGizmo)
            return;

        Gizmos.color = _isOccupied ? _occupiedColor : _availableColor;
        Gizmos.DrawWireSphere(transform.position, _gizmoRadius);

        if (_isOccupied)
        {
            Gizmos.DrawSphere(transform.position, _gizmoRadius * 0.3f);
        }
    }
}