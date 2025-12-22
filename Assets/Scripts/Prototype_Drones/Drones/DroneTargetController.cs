using UnityEngine;
using Sirenix.OdinInspector;
using LGD.Core;
using LGD.Core.Events;

[RequireComponent(typeof(DroneMovement))]
[RequireComponent(typeof(DroneCombatController))]
public class DroneTargetController : BaseBehaviour
{
    [FoldoutGroup("References")]
    [SerializeField] private DroneMovement _droneMovement;

    [FoldoutGroup("References")]
    [SerializeField] private DroneCombatController _combatController;

    private bool _isMoving;
    private bool _isInCombat;
    private PositionMarker _currentPositionMarker;
    private TargetHandler _assignedTargetHandler; // Store the assigned target

    private void Awake()
    {
        if (_droneMovement == null)
            _droneMovement = GetComponent<DroneMovement>();

        if (_combatController == null)
            _combatController = GetComponent<DroneCombatController>();
    }

    [Topic(TargetEventIds.ON_TARGETTED)]
    public void OnTargetFocused(object sender, TargetHandler target)
    {
        Debug.Log($"[{gameObject.name}] Received target event. Moving: {_isMoving}, Combat: {_isInCombat}");

        // Check if combat controller is already targeting this handler
        if (_combatController.IsTargetingHandler(target))
        {
            Debug.Log($"[{gameObject.name}] Already targeting this target, ignoring");
            return;
        }

        // Only move if drone is idle (not moving and not in combat)
        if (!_isMoving && !_isInCombat)
        {
            // Store the assigned target handler
            _assignedTargetHandler = target;

            // Release the previous position marker if we had one
            if (_currentPositionMarker != null)
            {
                _currentPositionMarker.Release();
                _currentPositionMarker = null;
            }

            Vector3 targetPosition = target.GetRandomPosition(gameObject, out PositionMarker reservedMarker);
            _currentPositionMarker = reservedMarker;

            _droneMovement.RequestPath(targetPosition);
            Debug.Log($"[{gameObject.name}] ✓ ASSIGNED to attack {target.gameObject.name}");
        }
        else
        {
            Debug.Log($"[{gameObject.name}] ✗ BUSY, ignoring target");
        }
    }
    public void OnMovementStarted()
    {
        _isMoving = true;
    }

    public void OnMovementStopped()
    {
        _isMoving = false;

        // Tell combat controller to engage the assigned target
        if (_assignedTargetHandler != null)
        {
            _combatController.EngageAssignedTarget(_assignedTargetHandler);
        }
    }

    public void OnCombatStarted()
    {
        _isInCombat = true;
    }

    public void OnCombatEnded()
    {
        _isInCombat = false;

        // Clear the assigned target when combat ends
        _assignedTargetHandler = null;

        // Release position marker when combat ends
        if (_currentPositionMarker != null)
        {
            _currentPositionMarker.Release();
            _currentPositionMarker = null;
        }
    }

    [FoldoutGroup("Testing")]
    [Button("Check Status")]
    private void CheckStatus()
    {
        Debug.Log($"Is Moving: {_isMoving}, Is In Combat: {_isInCombat}, Assigned Target: {(_assignedTargetHandler != null ? _assignedTargetHandler.gameObject.name : "None")}");
    }
}