using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Obi;

public class RopeGameManager : MonoBehaviour
{
    public UnityEvent<ObiRope, Vector3> OnRopeCut;
    public UnityEvent OnAllRopesCut;

    public List<RopeCutNotifier> allRopes = new List<RopeCutNotifier>();

    void Awake()
    {
        allRopes.AddRange(FindObjectsByType<RopeCutNotifier>(FindObjectsInactive.Include, FindObjectsSortMode.None));
        foreach (var ropeNotifier in allRopes)
        {
            ropeNotifier.OnRopeCut.AddListener(position => HandleRopeCut(ropeNotifier, position));
        }
    }

    private void HandleRopeCut(RopeCutNotifier ropeNotifier, Vector3 cutPosition)
    {
        ObiRope rope = ropeNotifier.GetComponent<ObiRope>();
        OnRopeCut?.Invoke(rope, cutPosition);
        allRopes.Remove(ropeNotifier);

        if (allRopes.Count == 0)
        {
            OnAllRopesCut?.Invoke();
        }
    }
}
