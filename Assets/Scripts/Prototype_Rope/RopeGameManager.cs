using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Obi;
using LGD.Core;
using LGD.Core.Events;

public class RopeGameManager : BaseBehaviour
{
    public UnityEvent<ObiRope, Vector3> OnRopeCut;
    public UnityEvent OnAllRopesCut;
    public UnityEvent<GameInfoData> OnStateChanged;
    public List<RopeCutNotifier> allRopes = new List<RopeCutNotifier>();

    public float gameDuration = 180f;
    public int scoreWorthPerRope = 50;
    public int totalRopesCut = 0;
    void Awake()
    {
        OnStateChanged?.Invoke(new GameInfoData
        {
            score = 0,
            totalScoreAquirable = allRopes.Count * scoreWorthPerRope
        });

    }

    public void Initialise()
    {
        allRopes = new List<RopeCutNotifier>(FindObjectsByType<RopeCutNotifier>(FindObjectsInactive.Include, FindObjectsSortMode.None));
        foreach (var ropeNotifier in allRopes)
        {
            ropeNotifier.OnRopeCut.AddListener(position => HandleRopeCut(ropeNotifier, position));
        }
        totalRopesCut = 0;
    }

    private void HandleRopeCut(RopeCutNotifier ropeNotifier, Vector3 cutPosition)
    {
        ObiRope rope = ropeNotifier.GetComponent<ObiRope>();
        OnRopeCut?.Invoke(rope, cutPosition);
        allRopes.Remove(ropeNotifier);
        totalRopesCut++;
        OnStateChanged?.Invoke(GetCurrentGameInfo());
        if (allRopes.Count == 0)
        {
            OnAllRopesCut?.Invoke();
            Publish(MinigameEventIds.ON_MINIGAME_ENDED, GameModes.ObiRopes);
        }
    }

    public GameInfoData GetCurrentGameInfo()
    {
        return new GameInfoData
        {
            score = totalRopesCut * scoreWorthPerRope,
            totalScoreAquirable = allRopes.Count * scoreWorthPerRope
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
        allRopes.Clear();
    }
}
