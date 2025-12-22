using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;

[RequireComponent(typeof(DroneMovement))]
[RequireComponent(typeof(Rigidbody))]
public class DroneCombatController : MonoBehaviour
{
    [FoldoutGroup("Detection Settings")]
    [SerializeField] private float _detectionRange = 10f;

    [FoldoutGroup("Detection Settings")]
    [SerializeField] private LayerMask _targetLayer;

    [FoldoutGroup("Combat Settings")]
    [SerializeField] private float _rotationSpeed = 180f;

    [FoldoutGroup("Combat Settings")]
    [SerializeField] private float _fireRate = 1f;

    [FoldoutGroup("Combat Settings")]
    [SerializeField] private float _damagePerShot = 10f;

    [FoldoutGroup("Combat Settings")]
    [SerializeField] private float _lockOnThreshold = 5f;

    [FoldoutGroup("References")]
    [SerializeField] private Transform _turret;

    [FoldoutGroup("References")]
    [SerializeField] private float _turretRotationSpeed = 180f;

    [FoldoutGroup("Events")]
    [SerializeField] private UnityEvent _onTargetLocked;

    [FoldoutGroup("Events")]
    [SerializeField] private UnityEvent _onFire;

    [FoldoutGroup("Events")]
    [SerializeField] private UnityEvent _onCombatStarted;

    [FoldoutGroup("Events")]
    [SerializeField] private UnityEvent _onCombatEnded;

    [FoldoutGroup("Visualization")]
    [SerializeField] private bool _drawDetectionRange = true;

    [FoldoutGroup("Visualization")]
    [SerializeField] private Color _detectionColor = Color.red;

    private DroneMovement _droneMovement;
    private Rigidbody _rigidbody;
    private Target _currentTarget;
    private TargetHandler _currentTargetHandler;
    private bool _isEngaged;
    private Coroutine _combatCoroutine;

    private void Awake()
    {
        _droneMovement = GetComponent<DroneMovement>();
        _rigidbody = GetComponent<Rigidbody>();
    }

    public bool IsTargetingHandler(TargetHandler handler)
    {
        return _currentTargetHandler == handler && _isEngaged;
    }

    // New method to engage a specific assigned target
    public void EngageAssignedTarget(TargetHandler targetHandler)
    {
        if (targetHandler == null)
        {
            Debug.LogWarning("Cannot engage null target handler");
            return;
        }

        Target target = targetHandler.GetComponent<Target>();

        if (target == null)
        {
            Debug.LogWarning($"No Target component found on {targetHandler.gameObject.name}");
            return;
        }

        if (target.IsDead())
        {
            Debug.LogWarning($"Assigned target {target.gameObject.name} is already dead");
            return;
        }

        LockOnTarget(target);
    }

    // Keep this for manual/testing purposes
    private void SearchForTarget()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, _detectionRange, _targetLayer);

        Target closestTarget = null;
        float closestDistance = float.MaxValue;

        foreach (Collider hitCollider in hitColliders)
        {
            Target target = hitCollider.GetComponent<Target>();

            if (target != null && !target.IsDead())
            {
                float distance = Vector3.Distance(transform.position, hitCollider.transform.position);

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestTarget = target;
                }
            }
        }

        if (closestTarget != null)
        {
            LockOnTarget(closestTarget);
        }
        else
        {
            Debug.Log("No targets found in range");
        }
    }

    private void LockOnTarget(Target target)
    {
        _currentTarget = target;
        _currentTargetHandler = target.GetComponent<TargetHandler>();
        _isEngaged = true;

        Debug.Log($"Locked onto target: {target.gameObject.name}");
        _onTargetLocked?.Invoke();
        _onCombatStarted?.Invoke();

        if (_combatCoroutine != null)
            StopCoroutine(_combatCoroutine);

        _combatCoroutine = StartCoroutine(EngageTarget());
    }

    private IEnumerator EngageTarget()
    {
        while (_isEngaged && _currentTarget != null && !_currentTarget.IsDead())
        {
            // Rotate to face target on Y axis only
            yield return StartCoroutine(RotateTowardsTarget());

            // Rotate turret to face target on X axis
            if (_turret != null)
            {
                RotateTurretTowardsTarget();
            }

            // Fire at target
            FireAtTarget();

            // Wait for fire rate
            yield return new WaitForSeconds(1f / _fireRate);
        }

        // Target is dead or lost
        _isEngaged = false;

        if (_currentTargetHandler != null)
        {
            _currentTargetHandler.OnDroneDisengaged();
            _currentTargetHandler = null;
        }

        _currentTarget = null;

        Debug.Log("Combat engagement ended");
        _onCombatEnded?.Invoke();
    }

    private IEnumerator RotateTowardsTarget()
    {
        if (_currentTarget == null)
            yield break;

        Vector3 directionToTarget = _currentTarget.transform.position - transform.position;
        directionToTarget.y = 0; // Lock Y axis

        if (directionToTarget.magnitude < 0.01f)
            yield break;

        Quaternion lookRotation = Quaternion.LookRotation(directionToTarget);
        // Flatten rotation - only keep Y rotation, set X and Z to 0
        Quaternion targetRotation = Quaternion.Euler(0f, lookRotation.eulerAngles.y, 0f);

        while (Quaternion.Angle(transform.rotation, targetRotation) > _lockOnThreshold)
        {
            Quaternion newRotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                _rotationSpeed * Time.fixedDeltaTime
            );

            _rigidbody.MoveRotation(newRotation);

            // Recalculate in case target moved
            if (_currentTarget != null)
            {
                directionToTarget = _currentTarget.transform.position - transform.position;
                directionToTarget.y = 0;
                lookRotation = Quaternion.LookRotation(directionToTarget);
                targetRotation = Quaternion.Euler(0f, lookRotation.eulerAngles.y, 0f);
            }

            yield return new WaitForFixedUpdate();
        }
    }

    private void RotateTurretTowardsTarget()
    {
        if (_currentTarget == null || _turret == null)
            return;

        // Calculate direction to target
        Vector3 directionToTarget = _currentTarget.transform.position - _turret.position;

        // Calculate the angle on the X axis (pitch)
        float horizontalDistance = new Vector3(directionToTarget.x, 0f, directionToTarget.z).magnitude;
        float targetXAngle = Mathf.Atan2(directionToTarget.y, horizontalDistance) * Mathf.Rad2Deg;

        // Get current rotation
        Vector3 currentEuler = _turret.localEulerAngles;

        // Smoothly rotate towards target angle on X axis
        float newXAngle = Mathf.MoveTowardsAngle(currentEuler.x, targetXAngle, _turretRotationSpeed * Time.deltaTime);

        // Apply rotation (keep Y and Z unchanged)
        _turret.localEulerAngles = new Vector3(newXAngle, currentEuler.y, currentEuler.z);
    }

    private void FireAtTarget()
    {
        if (_currentTarget == null || _currentTarget.IsDead())
            return;

        Debug.Log($"Firing at {_currentTarget.gameObject.name}");

        _currentTarget.TakeDamage(_damagePerShot);
        _onFire?.Invoke();
    }

    [FoldoutGroup("Testing")]
    [Button("Force Search For Target")]
    public void ForceSearch()
    {
        SearchForTarget();
    }

    [FoldoutGroup("Testing")]
    [Button("Disengage")]
    public void Disengage()
    {
        if (_combatCoroutine != null)
            StopCoroutine(_combatCoroutine);

        _isEngaged = false;

        if (_currentTargetHandler != null)
        {
            _currentTargetHandler.OnDroneDisengaged();
            _currentTargetHandler = null;
        }

        _currentTarget = null;
        Debug.Log("Disengaged from combat");
        _onCombatEnded?.Invoke();
    }

    private void OnDrawGizmosSelected()
    {
        if (_drawDetectionRange)
        {
            Gizmos.color = _detectionColor;
            Gizmos.DrawWireSphere(transform.position, _detectionRange);
        }

        // Draw line to current target
        if (_currentTarget != null && _isEngaged)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, _currentTarget.transform.position);
        }
    }
}