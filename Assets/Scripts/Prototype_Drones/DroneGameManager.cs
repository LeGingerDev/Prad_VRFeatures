using UnityEngine;
using UnityEngine.Events;
using Sirenix.OdinInspector;

public class DroneGameManager : BaseMinigameManager<Target>
{
    [FoldoutGroup("Drone Events")]
    [SerializeField] private UnityEvent<Target> _onTargetDestroyed;

    protected override GameModes GetGameMode()
    {
        return GameModes.Drones;
    }

    protected override void SubscribeToObjectives()
    {
        foreach (Target target in _activeObjectives)
        {
            target.OnDeath += () => HandleTargetDestroyed(target);
        }
    }

    protected override void UnsubscribeFromObjectives()
    {
        foreach (Target target in _activeObjectives)
        {
            target.OnDeath -= () => HandleTargetDestroyed(target);
        }
    }

    private void HandleTargetDestroyed(Target target)
    {
        HandleObjectiveCompleted(target);
    }

    protected override void OnObjectiveCompletedSpecific(Target target)
    {
        _onTargetDestroyed?.Invoke(target);
    }
}

public class GameInfoData
{
    public int completedCount;
    public int totalCount;
}