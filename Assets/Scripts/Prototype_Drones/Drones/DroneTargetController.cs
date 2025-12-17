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
        // Check if combat controller is already targeting this handler
        if (_combatController.IsTargetingHandler(target))
        {
            Debug.Log($"Already targeting {target.gameObject.name}, ignoring duplicate target request");
            return;
        }

        // Only move if drone is idle (not moving and not in combat)
        if (!_isMoving && !_isInCombat)
        {
            // Release the previous position marker if we had one
            if (_currentPositionMarker != null)
            {
                _currentPositionMarker.Release();
                _currentPositionMarker = null;
            }

            Vector3 targetPosition = target.GetRandomPosition(gameObject, out PositionMarker reservedMarker);
            _currentPositionMarker = reservedMarker;

            _droneMovement.RequestPath(targetPosition);
            Debug.Log($"Drone moving to target: {target.gameObject.name}");
        }
        else
        {
            Debug.Log($"Drone is busy - Moving: {_isMoving}, In Combat: {_isInCombat}");
        }
    }

    public void OnMovementStarted()
    {
        _isMoving = true;
    }

    public void OnMovementStopped()
    {
        _isMoving = false;
    }

    public void OnCombatStarted()
    {
        _isInCombat = true;
    }

    public void OnCombatEnded()
    {
        _isInCombat = false;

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
        Debug.Log($"Is Moving: {_isMoving}, Is In Combat: {_isInCombat}");
    }
}