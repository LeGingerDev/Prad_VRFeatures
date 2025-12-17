using UnityEngine;
using UnityEngine.Events;
using Obi;
using System.Collections;

[RequireComponent(typeof(ObiRope))]
public class RopeCutNotifier : MonoBehaviour
{
    [SerializeField] private UnityEvent<ObiRope, int, Vector3> _onRopeCutDetailed = new UnityEvent<ObiRope, int, Vector3>();
    [SerializeField] private UnityEvent<Vector3> _onRopeCut = new UnityEvent<Vector3>();

    private ObiRope _rope;
    private ObiRope.ObiRopeTornEventArgs _lastTearInfo;

    public UnityEvent<ObiRope, int, Vector3> OnRopeCutDetailed => _onRopeCutDetailed;
    public UnityEvent<Vector3> OnRopeCut => _onRopeCut;

    public bool hasBeenCutOnce { get; private set; }

    private void Awake()
    {
        _rope = GetComponent<ObiRope>();
    }

    private void OnEnable()
    {
        _rope.OnRopeTorn += HandleRopeTorn;
    }

    private void OnDisable()
    {
        _rope.OnRopeTorn -= HandleRopeTorn;
    }

    public void HandleRopeTorn(ObiRope rope, ObiRope.ObiRopeTornEventArgs tearInfo)
    {
        // Only notify on the first cut
        if (hasBeenCutOnce)
            return;

        _lastTearInfo = tearInfo;
        hasBeenCutOnce = true;
        StartCoroutine(NotifyCutOnNextFrame());
    }

    private IEnumerator NotifyCutOnNextFrame()
    {
        yield return null;

        if (_lastTearInfo != null)
        {
            // Use the particle index from tearInfo - this is the NEW particle at the cut
            InvokeForParticle(_lastTearInfo.particleIndex);
        }

        _lastTearInfo = null;
    }

    private void InvokeForParticle(int particleIndex)
    {
        Vector3 particleLocalPos = _rope.solver.positions[particleIndex];
        Vector3 worldPos = _rope.solver.transform.TransformPoint(particleLocalPos);

        _onRopeCutDetailed.Invoke(_rope, particleIndex, worldPos);
        _onRopeCut.Invoke(worldPos);
    }
}
