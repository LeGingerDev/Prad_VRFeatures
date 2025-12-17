using UnityEngine;
using Sirenix.OdinInspector;

public class PlayerTargetter : MonoBehaviour
{
    [FoldoutGroup("Settings")]
    [SerializeField] private bool _useMouseRaycast = false;

    [FoldoutGroup("Settings")]
    [SerializeField, ShowIf("_useMouseRaycast")] private Camera _camera;

    [FoldoutGroup("Settings")]
    [SerializeField, HideIf("_useMouseRaycast")] private Transform _raycastOrigin;

    [FoldoutGroup("Settings")]
    [SerializeField] private float _raycastDistance = 100f;

    [FoldoutGroup("Settings")]
    [SerializeField] private LayerMask _targetLayer;

    [FoldoutGroup("Visualization")]
    [SerializeField] private bool _drawRaycast = true;

    [FoldoutGroup("Visualization")]
    [SerializeField] private Color _raycastColor = Color.green;

    [FoldoutGroup("Visualization")]
    [SerializeField] private Color _hitColor = Color.red;

    private RaycastHit _lastHit;
    private bool _didHit;
    private ITargettableDisplay _currentHoveredTarget;
    private IInteractable _currentInteractable;

    private void Update()
    {
        // Continuous hover checking
        CheckHover();

        if (Input.GetMouseButtonDown(0))
        {
            InteractWithTarget();
        }
    }

    private void CheckHover()
    {
        Ray ray = GetRay();
        if (ray.direction == Vector3.zero) return;

        if (Physics.Raycast(ray, out RaycastHit hit, _raycastDistance, _targetLayer))
        {
            _lastHit = hit;
            _didHit = true;

            // Check for hover display
            ITargettableDisplay targetDisplay = hit.collider.GetComponent<ITargettableDisplay>();

            // Handle hover state changes
            if (targetDisplay != _currentHoveredTarget)
            {
                ExitCurrentHover();
                EnterNewHover(targetDisplay);
            }

            // Track interactable separately
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();
            _currentInteractable = interactable;
        }
        else
        {
            _didHit = false;
            ExitCurrentHover();
            _currentInteractable = null;
        }
    }

    private void InteractWithTarget()
    {
        if (_currentInteractable != null)
        {
            _currentInteractable.OnInteract();
        }
    }

    private void EnterNewHover(ITargettableDisplay newTarget)
    {
        if (newTarget == null) return;

        _currentHoveredTarget = newTarget;
        _currentHoveredTarget.OnHoverEnter();
    }

    private void ExitCurrentHover()
    {
        if (_currentHoveredTarget != null)
        {
            _currentHoveredTarget.OnHoverExit();
            _currentHoveredTarget = null;
        }
    }

    private Ray GetRay()
    {
        if (_useMouseRaycast)
        {
            if (_camera == null)
            {
                Debug.LogWarning("Camera is not set for mouse raycast mode!");
                return new Ray();
            }
            return _camera.ScreenPointToRay(Input.mousePosition);
        }
        else
        {
            if (_raycastOrigin == null)
            {
                Debug.LogWarning("Raycast Origin is not set!");
                return new Ray();
            }
            return new Ray(_raycastOrigin.position, _raycastOrigin.forward);
        }
    }

    [FoldoutGroup("Testing")]
    [Button("Force Raycast")]
    private void TestRaycast()
    {
        CheckHover();
    }

    private void OnDrawGizmos()
    {
        if (!_drawRaycast) return;

        Ray ray = GetRay();
        if (ray.direction == Vector3.zero) return;

        if (_didHit)
        {
            Gizmos.color = _hitColor;
            Gizmos.DrawLine(ray.origin, _lastHit.point);
            Gizmos.DrawSphere(_lastHit.point, 0.2f);
        }
        else
        {
            Gizmos.color = _raycastColor;
            Gizmos.DrawRay(ray.origin, ray.direction * _raycastDistance);
        }
    }

    private void OnDisable()
    {
        ExitCurrentHover();
        _currentInteractable = null;
    }
}

public interface ITargettableDisplay
{
    void OnHoverEnter();
    void OnHoverExit();
}