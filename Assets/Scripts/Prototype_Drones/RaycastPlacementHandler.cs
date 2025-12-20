using Sirenix.OdinInspector;
using UnityEngine;

public class RaycastPlacementHandler : MonoBehaviour
{
    [FoldoutGroup("References")]
    [SerializeField] private Transform _directionSource;

    [FoldoutGroup("References")]
    [SerializeField] private GameObject _objectToInstantiate;

    [FoldoutGroup("Settings")]
    [SerializeField] private LayerMask _targetLayers;

    [FoldoutGroup("Settings")]
    [SerializeField] private float _raycastDistance = 100f;

    public void TriggerRaycast()
    {
        if (!PerformRaycast(out RaycastHit hit))
            return;

        InstantiateAtHit(hit);
    }

    private bool PerformRaycast(out RaycastHit hit)
    {
        Vector3 origin = _directionSource.position;
        Vector3 direction = _directionSource.forward;

        return Physics.Raycast(origin, direction, out hit, _raycastDistance, _targetLayers);
    }

    private void InstantiateAtHit(RaycastHit hit)
    {
        Quaternion rotation = Quaternion.LookRotation(hit.normal);
        Instantiate(_objectToInstantiate, hit.point, rotation);
    }
}
