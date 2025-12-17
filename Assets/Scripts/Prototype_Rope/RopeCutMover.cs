using UnityEngine;
using Obi;

public class RopeCutMover : MonoBehaviour
{
    [SerializeField] private float _lifetime = 3f;
    [SerializeField] private bool _followRotation = true;

    private ObiRope _rope;
    private int _particleIndex;
    private float _spawnTime;
    private bool _isInitialized;

    public void Initialize(ObiRope rope, int particleIndex, Vector3 position)
    {
        _rope = rope;
        _particleIndex = particleIndex;
        _spawnTime = Time.time;
        _isInitialized = true;

        // Optionally use the passed position if you want to spawn it there initially
        transform.position = position;
    }

    private void LateUpdate()
    {
        if (!_isInitialized)
            return;

        if (_rope == null)
        {
            Destroy(gameObject);
            return;
        }

        // Update position
        Vector3 particleLocalPos = _rope.solver.positions[_particleIndex];
        transform.position = _rope.solver.transform.TransformPoint(particleLocalPos);

        // Update rotation based on rope normal (perpendicular to rope)
        if (_followRotation)
        {
            Quaternion ropeRotation = CalculateOutwardRotation();
            transform.rotation = ropeRotation;
        }

        // Auto-destroy after lifetime
        if (Time.time - _spawnTime >= _lifetime)
        {
            Destroy(gameObject);
        }
    }

    private Quaternion CalculateOutwardRotation()
    {
        // Find this particle in the elements to get neighboring particles
        Vector3 tangent = Vector3.zero;
        bool foundTangent = false;

        for (int i = 0; i < _rope.elements.Count; i++)
        {
            ObiStructuralElement element = _rope.elements[i];

            // Check if our particle is part of this element
            if (element.particle1 == _particleIndex)
            {
                // Use direction to next particle
                Vector3 pos1 = _rope.solver.positions[element.particle1];
                Vector3 pos2 = _rope.solver.positions[element.particle2];
                tangent = (pos2 - pos1).normalized;
                foundTangent = true;
                break;
            }
            else if (element.particle2 == _particleIndex)
            {
                // Use direction from previous particle
                Vector3 pos1 = _rope.solver.positions[element.particle1];
                Vector3 pos2 = _rope.solver.positions[element.particle2];
                tangent = (pos2 - pos1).normalized;
                foundTangent = true;
                break;
            }
        }

        if (!foundTangent)
        {
            return transform.rotation;
        }

        // Convert tangent to world space
        tangent = _rope.solver.transform.TransformDirection(tangent);

        if (tangent.sqrMagnitude < 0.001f)
        {
            return transform.rotation;
        }

        // Calculate a perpendicular direction (normal) to the rope tangent
        // This will point outward from the rope
        Vector3 referenceUp = Vector3.up;

        // If tangent is too close to up, use forward instead
        if (Mathf.Abs(Vector3.Dot(tangent, Vector3.up)) > 0.95f)
        {
            referenceUp = Vector3.forward;
        }

        // Get perpendicular direction (outward from rope)
        Vector3 outwardDirection = Vector3.Cross(tangent, referenceUp).normalized;

        // Create rotation where forward points outward from the rope
        return Quaternion.LookRotation(outwardDirection, tangent);
    }
}