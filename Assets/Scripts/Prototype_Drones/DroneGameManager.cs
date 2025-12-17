using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DroneGameManager : MonoBehaviour
{
    public UnityEvent<Target> OnTargetDestroyed;
    public UnityEvent OnAllTargetsDestroyed;

    public List<Target> allTargets = new List<Target>();

    void Awake()
    {
        allTargets.AddRange(FindObjectsByType<Target>(FindObjectsInactive.Include, FindObjectsSortMode.None));
        foreach (var target in allTargets)
        {
            target.OnDeath += () => HandleTargetDestroyed(target);
        }
    }

    private void HandleTargetDestroyed(Target target)
    {
        OnTargetDestroyed?.Invoke(target);
        allTargets.Remove(target);

        if (allTargets.Count == 0)
        {
            OnAllTargetsDestroyed?.Invoke();
        }
    }
}


