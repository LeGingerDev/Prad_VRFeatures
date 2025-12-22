using UnityEngine;
using UnityEngine.Events;
using Obi;
using Sirenix.OdinInspector;

public class RopeGameManager : BaseMinigameManager<RopeCutNotifier>
{
    [FoldoutGroup("Rope Events")]
    [SerializeField] private UnityEvent<ObiRope, Vector3> _onRopeCut;

    protected override GameModes GetGameMode()
    {
        return GameModes.ObiRopes;
    }

    protected override void SubscribeToObjectives()
    {
        foreach (RopeCutNotifier ropeNotifier in _activeObjectives)
        {
            ropeNotifier.OnRopeCut.AddListener(position => HandleRopeCut(ropeNotifier, position));
        }
    }

    protected override void UnsubscribeFromObjectives()
    {
        foreach (RopeCutNotifier ropeNotifier in _activeObjectives)
        {
            ropeNotifier.OnRopeCut.RemoveAllListeners();
        }
    }

    private void HandleRopeCut(RopeCutNotifier ropeNotifier, Vector3 cutPosition)
    {
        ObiRope rope = ropeNotifier.GetComponent<ObiRope>();
        _onRopeCut?.Invoke(rope, cutPosition);
        HandleObjectiveCompleted(ropeNotifier);
    }
}