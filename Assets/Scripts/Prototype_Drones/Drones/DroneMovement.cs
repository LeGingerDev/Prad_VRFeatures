using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using Sirenix.OdinInspector;

[RequireComponent(typeof(Rigidbody))]
public class DroneMovement : MonoBehaviour
{
    [FoldoutGroup("References")]
    [SerializeField] private Pathfinder3D _pathfinder;

    [FoldoutGroup("References")]
    [SerializeField] private MonoBehaviour _pathModifierComponent;

    private IPathModifier _pathModifier;

    [FoldoutGroup("Movement Settings")]
    [SerializeField] private float _moveSpeed = 10f;

    [FoldoutGroup("Movement Settings")]
    [SerializeField] private float _rotationSpeed = 180f;

    [FoldoutGroup("Movement Settings")]
    [SerializeField] private float _maxTiltAngle = 30f;

    [FoldoutGroup("Movement Settings")]
    [SerializeField] private float _maxForce = 20f;

    [FoldoutGroup("Movement Settings")]
    [SerializeField] private float _waypointReachedDistance = 0.5f;

    [FoldoutGroup("Movement Settings")]
    [SerializeField] private float _stoppingDistance = 0.2f;

    [FoldoutGroup("Path Settings")]
    [SerializeField] private float _pathProgressSpeed = 5f;

    [FoldoutGroup("Visualization")]
    [SerializeField] private bool _drawPath = true;

    [FoldoutGroup("Visualization")]
    [SerializeField] private Color _pathColor = Color.cyan;

    [FoldoutGroup("Visualization")]
    [SerializeField] private bool _drawPreviewPath = true;

    [FoldoutGroup("Visualization")]
    [SerializeField] private Color _previewPathColor = Color.yellow;

    [FoldoutGroup("Events")]
    [SerializeField] private UnityEvent _onMovementStarted;

    [FoldoutGroup("Events")]
    [SerializeField] private UnityEvent _onMovementStopped;

    private Rigidbody _rigidbody;
    private List<Vector3> _currentPath;
    private List<Vector3> _previewPath;
    private int _currentWaypointIndex;
    private bool _isMoving;
    private Vector3 _targetPosition;
    private float _pathProgress;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _rigidbody.useGravity = false;
        _rigidbody.constraints = RigidbodyConstraints.FreezeRotation;

        if (_pathModifierComponent != null)
        {
            _pathModifier = _pathModifierComponent as IPathModifier;
            if (_pathModifier == null)
            {
                Debug.LogWarning("Path Modifier Component does not implement IPathModifier interface!");
            }
        }
    }

    [FoldoutGroup("Testing")]
    [Button("Move To Target", ButtonSizes.Large)]
    public void MoveToTarget([SerializeField] Transform target)
    {
        if (target == null)
        {
            Debug.LogWarning("Target is null!");
            return;
        }

        RequestPath(target.position);
    }

    public void MoveToTarget(Vector3 targetPosition)
    {
        RequestPath(targetPosition);
    }

    [FoldoutGroup("Testing")]
    [Button("Preview Path To Target", ButtonSizes.Large)]
    public void PreviewPathToTarget([SerializeField] Transform target)
    {
        if (target == null)
        {
            Debug.LogWarning("Target is null!");
            return;
        }

        PreviewPath(target.position);
    }

    [FoldoutGroup("Testing")]
    [Button("Clear Preview")]
    public void ClearPreview()
    {
        _previewPath = null;
        Debug.Log("Preview cleared");
    }

    public void RequestPath(Vector3 targetPosition)
    {
        _targetPosition = targetPosition;

        List<Vector3> path = _pathfinder.FindPath(transform.position, targetPosition);

        if (path.Count > 0)
        {
            // Apply path modifier if available
            if (_pathModifier != null)
            {
                path = _pathModifier.ModifyPath(path);
                Debug.Log($"Path modified! New path has {path.Count} waypoints");
            }

            _currentPath = path;
            _currentWaypointIndex = 0;
            _pathProgress = 0f;
            _isMoving = true;

            Debug.Log($"Path found with {path.Count} waypoints");

            _onMovementStarted?.Invoke();
        }
        else
        {
            Debug.LogWarning("No path found!");
            _isMoving = false;
        }
    }

    public void PreviewPath(Vector3 targetPosition)
    {
        List<Vector3> path = _pathfinder.FindPath(transform.position, targetPosition);

        if (path.Count > 0)
        {
            // Apply path modifier if available
            if (_pathModifier != null)
            {
                path = _pathModifier.ModifyPath(path);
            }

            _previewPath = path;
            Debug.Log($"Preview path generated with {path.Count} waypoints");
        }
        else
        {
            Debug.LogWarning("No preview path found!");
            _previewPath = null;
        }
    }

    private void FixedUpdate()
    {
        if (_isMoving && _currentPath != null && _currentPath.Count > 0)
        {
            FollowPath();
        }
    }

    private void FollowPath()
    {
        if (_currentWaypointIndex >= _currentPath.Count)
        {
            StopMovement();
            return;
        }

        Vector3 currentWaypoint = _currentPath[_currentWaypointIndex];
        float distanceToWaypoint = Vector3.Distance(transform.position, currentWaypoint);

        // Check if we've reached the current waypoint
        if (distanceToWaypoint < _waypointReachedDistance)
        {
            _currentWaypointIndex++;

            // Check if we've reached the final destination
            if (_currentWaypointIndex >= _currentPath.Count)
            {
                float distanceToFinal = Vector3.Distance(transform.position, _targetPosition);
                if (distanceToFinal < _stoppingDistance)
                {
                    StopMovement();
                    return;
                }
            }
            return;
        }

        // Calculate desired velocity toward waypoint
        Vector3 directionToWaypoint = (currentWaypoint - transform.position).normalized;
        Vector3 desiredVelocity = directionToWaypoint * _moveSpeed;

        // Calculate steering force
        Vector3 steeringForce = desiredVelocity - _rigidbody.linearVelocity;
        steeringForce = Vector3.ClampMagnitude(steeringForce, _maxForce);

        // Apply force
        _rigidbody.AddForce(steeringForce);

        // Rotate to face movement direction (Y axis) and tilt based on velocity (X axis)
        if (_rigidbody.linearVelocity.magnitude > 0.1f)
        {
            // Calculate Y rotation (horizontal direction)
            Vector3 horizontalVelocity = new Vector3(_rigidbody.linearVelocity.x, 0f, _rigidbody.linearVelocity.z);
            
            if (horizontalVelocity.magnitude > 0.1f)
            {
                Quaternion targetYRotation = Quaternion.LookRotation(horizontalVelocity.normalized);
                float targetYAngle = targetYRotation.eulerAngles.y;
                
                // Calculate X rotation (tilt) based on velocity magnitude
                float velocityPercent = Mathf.Clamp01(_rigidbody.linearVelocity.magnitude / _moveSpeed);
                float targetXAngle = -velocityPercent * _maxTiltAngle; // Negative for forward tilt
                
                // Create target rotation with Y rotation and X tilt
                Quaternion targetRotation = Quaternion.Euler(targetXAngle, targetYAngle, 0f);
                
                // Smoothly rotate towards target
                Quaternion newRotation = Quaternion.RotateTowards(
                    transform.rotation, 
                    targetRotation, 
                    _rotationSpeed * Time.fixedDeltaTime
                );
                
                _rigidbody.MoveRotation(newRotation);
            }
        }
    }

    private void StopMovement()
    {
        _isMoving = false;
        _rigidbody.linearVelocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
        Debug.Log("Drone reached destination!");

        _onMovementStopped?.Invoke();
    }

    [FoldoutGroup("Testing")]
    [Button("Stop Movement")]
    public void ForceStop()
    {
        StopMovement();
        _currentPath = null;
    }

    private void OnDrawGizmos()
    {
        // Draw active path
        if (_drawPath && _currentPath != null && _currentPath.Count > 0)
        {
            Gizmos.color = _pathColor;

            // Draw lines between waypoints
            for (int i = 0; i < _currentPath.Count - 1; i++)
            {
                Gizmos.DrawLine(_currentPath[i], _currentPath[i + 1]);
            }

            // Draw spheres at waypoints
            foreach (Vector3 waypoint in _currentPath)
            {
                Gizmos.DrawSphere(waypoint, 0.3f);
            }

            // Highlight current waypoint
            if (_currentWaypointIndex < _currentPath.Count)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawSphere(_currentPath[_currentWaypointIndex], 0.5f);
            }

            // Draw line to current target waypoint
            if (_isMoving && _currentWaypointIndex < _currentPath.Count)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(transform.position, _currentPath[_currentWaypointIndex]);
            }
        }

        // Draw preview path
        if (_drawPreviewPath && _previewPath != null && _previewPath.Count > 0)
        {
            Gizmos.color = _previewPathColor;

            // Draw lines between waypoints
            for (int i = 0; i < _previewPath.Count - 1; i++)
            {
                Gizmos.DrawLine(_previewPath[i], _previewPath[i + 1]);
            }

            // Draw spheres at waypoints (slightly smaller for preview)
            foreach (Vector3 waypoint in _previewPath)
            {
                Gizmos.DrawSphere(waypoint, 0.25f);
            }

            // Draw starting point
            Gizmos.color = Color.white;
            Gizmos.DrawSphere(_previewPath[0], 0.4f);

            // Draw end point
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(_previewPath[_previewPath.Count - 1], 0.4f);
        }
    }
}