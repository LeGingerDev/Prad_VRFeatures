using System.Collections.Generic;
using LGD.Core;
using LGD.Core.Events;
using UnityEngine;
using UnityEngine.Events;

public class DroneGameManager : BaseBehaviour
{
    public UnityEvent<Target> OnTargetDestroyed;
    public UnityEvent OnAllTargetsDestroyed;
    public UnityEvent<GameInfoData> OnStateChanged;
    public List<Target> allTargets = new List<Target>();

    public float gameDuration = 180f;
    public int scoreWorthPerTarget = 50;

    public int numberDestroyedTargets = 0;

    void Awake()
    {
        OnStateChanged?.Invoke(new GameInfoData
        {
            score = 0,
            totalScoreAquirable = allTargets.Count * 100
        });
    }

    public void Initialise()
    {
        allTargets = new List<Target>(FindObjectsByType<Target>(FindObjectsInactive.Include, FindObjectsSortMode.None));
        foreach (var target in allTargets)
        {
            target.OnDeath += () => HandleTargetDestroyed(target);
        }
        numberDestroyedTargets = 0;
    }

    private void HandleTargetDestroyed(Target target)
    {
        OnTargetDestroyed?.Invoke(target);
        allTargets.Remove(target);
        numberDestroyedTargets++;
        OnStateChanged?.Invoke(new GameInfoData
        {
            score = numberDestroyedTargets * scoreWorthPerTarget,
            totalScoreAquirable = allTargets.Count * scoreWorthPerTarget
        });
        if (allTargets.Count == 0)
        {
            Publish(MinigameEventIds.ON_MINIGAME_ENDED, GameModes.Drones);
            OnAllTargetsDestroyed?.Invoke();
        }
    }

    public GameInfoData GetCurrentGameInfo()
    {
        return new GameInfoData
        {
            score = numberDestroyedTargets * scoreWorthPerTarget,
            totalScoreAquirable = allTargets.Count * scoreWorthPerTarget
        };
    }

    [Topic(MinigameEventIds.ON_MINIGAME_STARTED)]
    public void OnMinigameStarted(object sender, GameModes mode)
    {
        if (mode != GameModes.Drones)
            return;

        Initialise();
        Publish(MinigameEventIds.ON_MINIGAME_SCORE_UPDATED, GetCurrentGameInfo());
    }

    [Topic(MinigameEventIds.ON_MINIGAME_ENDED)]
    public void OnMinigameEnded(object sender, GameModes mode)
    {
        if (mode != GameModes.Drones)
            return;
        allTargets.Clear();
    }
}
public class GameInfoData
{
    public int score;
    public int totalScoreAquirable;

}
