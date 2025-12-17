using UnityEngine;
using Sirenix.OdinInspector;

public class ParticleSystemBurstPlayer : MonoBehaviour
{
    [FoldoutGroup("Settings")]
    [SerializeField] private ParticleSystem _particleSystem;

    [FoldoutGroup("Settings")]
    [SerializeField] private bool _includeChildren = true;

    private void Awake()
    {
        if (_particleSystem == null)
            _particleSystem = GetComponent<ParticleSystem>();
    }

    [Button("Play All Bursts", ButtonSizes.Medium)]
    public void PlayAllBursts()
    {
        if (_particleSystem == null)
        {
            Debug.LogWarning("Particle System is not assigned!");
            return;
        }

        // Stop any currently playing particles
        _particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        // Play the particle system (this will trigger bursts based on their timing)
        _particleSystem.Play(_includeChildren);
    }

    [Button("Emit Bursts Immediately", ButtonSizes.Medium)]
    private void EmitAllBurstsImmediately()
    {
        if (_particleSystem == null)
        {
            Debug.LogWarning("Particle System is not assigned!");
            return;
        }

        EmitBurstsRecursive(_particleSystem);
    }

    private void EmitBurstsRecursive(ParticleSystem ps)
    {
        ParticleSystem.EmissionModule emission = ps.emission;

        // Get all bursts and emit them immediately
        int burstCount = emission.burstCount;
        ParticleSystem.Burst[] bursts = new ParticleSystem.Burst[burstCount];
        emission.GetBursts(bursts);

        foreach (var burst in bursts)
        {
            ps.Emit((int)burst.maxCount);
        }

        // Handle children if needed
        if (_includeChildren)
        {
            foreach (Transform child in ps.transform)
            {
                ParticleSystem childPS = child.GetComponent<ParticleSystem>();
                if (childPS != null)
                    EmitBurstsRecursive(childPS);
            }
        }
    }
}