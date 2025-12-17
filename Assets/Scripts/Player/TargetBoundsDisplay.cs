using UnityEngine;
using Sirenix.OdinInspector;
using DG.Tweening;
using System.Collections.Generic;

public class TargetBoundsDisplay : MonoBehaviour, ITargettableDisplay
{
    [FoldoutGroup("References")]
    [SerializeField] private GameObject _hoverContainer;

    [FoldoutGroup("References")]
    [SerializeField] private Transform[] _cornerTransforms = new Transform[8];

    [FoldoutGroup("Settings")]
    [SerializeField] private float _boundsOffset = 0.1f;

    [FoldoutGroup("Settings")]
    [SerializeField] private bool _autoFindColliders = true;

    [FoldoutGroup("Settings")]
    [SerializeField, HideIf("_autoFindColliders")] private Collider[] _targetColliders;

    [FoldoutGroup("Animation")]
    [SerializeField] private float _animationDuration = 0.3f;

    [FoldoutGroup("Animation")]
    [SerializeField] private Ease _animationEase = Ease.OutBack;

    [FoldoutGroup("Animation")]
    [SerializeField] private bool _useScaleAnimation = true;

    [FoldoutGroup("Animation")]
    [SerializeField] private bool _useFadeAnimation = false;

    private Bounds _combinedBounds;
    private Renderer[] _cornerRenderers;
    private Vector3 _originalContainerScale;
    private Sequence _animationSequence;

    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        CacheReferences();
        CalculateBounds();
        UpdateCornerPositions();

        if (_hoverContainer != null)
        {
            _hoverContainer.SetActive(false);
        }
    }

    private void CacheReferences()
    {
        if (_hoverContainer == null)
        {
            _hoverContainer = transform.Find("HoverContainer")?.gameObject;

            if (_hoverContainer == null)
            {
                Debug.LogError("HoverContainer not found! Please ensure there's a child GameObject named 'HoverContainer'", this);
                return;
            }
        }

        _originalContainerScale = _hoverContainer.transform.localScale;

        if (_useFadeAnimation)
        {
            CacheCornerRenderers();
        }

        if (_autoFindColliders)
        {
            FindAllColliders();
        }
    }

    private void CacheCornerRenderers()
    {
        if (_cornerTransforms.Length > 0)
        {
            _cornerRenderers = new Renderer[_cornerTransforms.Length];

            for (int i = 0; i < _cornerTransforms.Length; i++)
            {
                if (_cornerTransforms[i] != null)
                {
                    _cornerRenderers[i] = _cornerTransforms[i].GetComponent<Renderer>();
                }
            }
        }
    }

    private void FindAllColliders()
    {
        List<Collider> colliders = new List<Collider>();

        // Get collider on this object
        Collider parentCollider = GetComponent<Collider>();
        if (parentCollider != null)
        {
            colliders.Add(parentCollider);
        }

        // Get all colliders in children
        Collider[] childColliders = GetComponentsInChildren<Collider>();
        foreach (Collider col in childColliders)
        {
            // Skip if it's part of the HoverContainer
            if (_hoverContainer != null && col.transform.IsChildOf(_hoverContainer.transform))
            {
                continue;
            }

            if (!colliders.Contains(col))
            {
                colliders.Add(col);
            }
        }

        _targetColliders = colliders.ToArray();
    }

    private void CalculateBounds()
    {
        if (_targetColliders == null || _targetColliders.Length == 0)
        {
            Debug.LogWarning("No colliders found to calculate bounds!", this);
            _combinedBounds = new Bounds(Vector3.zero, Vector3.one);
            return;
        }

        // Calculate bounds in LOCAL space
        Bounds localBounds = new Bounds();
        bool firstCollider = true;

        foreach (Collider col in _targetColliders)
        {
            // Get vertices in local space
            Bounds colBounds = GetLocalBounds(col);

            if (firstCollider)
            {
                localBounds = colBounds;
                firstCollider = false;
            }
            else
            {
                localBounds.Encapsulate(colBounds.min);
                localBounds.Encapsulate(colBounds.max);
            }
        }

        // Apply offset
        localBounds.Expand(_boundsOffset * 2f);

        _combinedBounds = localBounds;
    }

    private Bounds GetLocalBounds(Collider col)
    {
        // Transform collider bounds to local space of THIS object
        Bounds worldBounds = col.bounds;

        // Get all 8 corners of the world-space bounds
        Vector3[] worldCorners = new Vector3[8];
        Vector3 min = worldBounds.min;
        Vector3 max = worldBounds.max;

        worldCorners[0] = new Vector3(min.x, min.y, min.z);
        worldCorners[1] = new Vector3(max.x, min.y, min.z);
        worldCorners[2] = new Vector3(min.x, max.y, min.z);
        worldCorners[3] = new Vector3(max.x, max.y, min.z);
        worldCorners[4] = new Vector3(min.x, min.y, max.z);
        worldCorners[5] = new Vector3(max.x, min.y, max.z);
        worldCorners[6] = new Vector3(min.x, max.y, max.z);
        worldCorners[7] = new Vector3(max.x, max.y, max.z);

        // Transform all corners to local space and create new bounds
        Bounds localBounds = new Bounds();
        bool first = true;

        foreach (Vector3 worldCorner in worldCorners)
        {
            Vector3 localCorner = transform.InverseTransformPoint(worldCorner);

            if (first)
            {
                localBounds = new Bounds(localCorner, Vector3.zero);
                first = false;
            }
            else
            {
                localBounds.Encapsulate(localCorner);
            }
        }

        return localBounds;
    }

    private void UpdateCornerPositions()
    {
        if (_cornerTransforms.Length != 8)
        {
            Debug.LogError("Corner transforms array must have exactly 8 elements!", this);
            return;
        }

        Vector3 min = _combinedBounds.min;
        Vector3 max = _combinedBounds.max;

        // 8 corners in LOCAL space
        Vector3[] localCorners = new Vector3[8]
        {
            new Vector3(min.x, min.y, min.z), // 0: back-bottom-left
            new Vector3(max.x, min.y, min.z), // 1: back-bottom-right
            new Vector3(min.x, max.y, min.z), // 2: back-top-left
            new Vector3(max.x, max.y, min.z), // 3: back-top-right
            new Vector3(min.x, min.y, max.z), // 4: front-bottom-left
            new Vector3(max.x, min.y, max.z), // 5: front-bottom-right
            new Vector3(min.x, max.y, max.z), // 6: front-top-left
            new Vector3(max.x, max.y, max.z)  // 7: front-top-right
        };

        // Transform to world space
        for (int i = 0; i < _cornerTransforms.Length; i++)
        {
            if (_cornerTransforms[i] != null)
            {
                _cornerTransforms[i].position = transform.TransformPoint(localCorners[i]);
            }
        }
    }

    public void OnHoverEnter()
    {
        if (_hoverContainer == null) return;

        KillExistingAnimation();
        _hoverContainer.SetActive(true);
        PlayEnterAnimation();
    }

    public void OnHoverExit()
    {
        if (_hoverContainer == null) return;

        KillExistingAnimation();
        PlayExitAnimation();
    }

    private void PlayEnterAnimation()
    {
        _animationSequence = DOTween.Sequence();

        if (_useScaleAnimation)
        {
            _hoverContainer.transform.localScale = Vector3.zero;
            _animationSequence.Append(
                _hoverContainer.transform.DOScale(_originalContainerScale, _animationDuration)
                    .SetEase(_animationEase)
            );
        }

        if (_useFadeAnimation && _cornerRenderers != null)
        {
            SetCornersAlpha(0f);

            foreach (Renderer renderer in _cornerRenderers)
            {
                if (renderer != null)
                {
                    _animationSequence.Join(
                        renderer.material.DOFade(1f, _animationDuration)
                    );
                }
            }
        }
    }

    private void PlayExitAnimation()
    {
        _animationSequence = DOTween.Sequence();

        if (_useScaleAnimation)
        {
            _animationSequence.Append(
                _hoverContainer.transform.DOScale(Vector3.zero, _animationDuration)
                    .SetEase(Ease.InBack)
            );
        }

        if (_useFadeAnimation && _cornerRenderers != null)
        {
            foreach (Renderer renderer in _cornerRenderers)
            {
                if (renderer != null)
                {
                    _animationSequence.Join(
                        renderer.material.DOFade(0f, _animationDuration)
                    );
                }
            }
        }

        _animationSequence.OnComplete(() =>
        {
            if (_hoverContainer != null)
            {
                _hoverContainer.SetActive(false);
            }
        });
    }

    private void SetCornersAlpha(float alpha)
    {
        if (_cornerRenderers == null) return;

        foreach (Renderer renderer in _cornerRenderers)
        {
            if (renderer != null)
            {
                Color color = renderer.material.color;
                color.a = alpha;
                renderer.material.color = color;
            }
        }
    }

    private void KillExistingAnimation()
    {
        if (_animationSequence != null && _animationSequence.IsActive())
        {
            _animationSequence.Kill();
        }
    }

    [FoldoutGroup("Testing")]
    [Button("Recalculate Bounds")]
    private void RecalculateBounds()
    {
        if (_autoFindColliders)
        {
            FindAllColliders();
        }
        CalculateBounds();
        UpdateCornerPositions();
    }

    [FoldoutGroup("Testing")]
    [Button("Test Hover Enter")]
    private void TestHoverEnter()
    {
        OnHoverEnter();
    }

    [FoldoutGroup("Testing")]
    [Button("Test Hover Exit")]
    private void TestHoverExit()
    {
        OnHoverExit();
    }

    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying)
        {
            if (_autoFindColliders)
            {
                FindAllColliders();
            }
            CalculateBounds();
        }

        // Draw the bounds box in world space
        Gizmos.color = Color.yellow;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(_combinedBounds.center, _combinedBounds.size);
        Gizmos.matrix = Matrix4x4.identity;

        // Draw corner positions
        if (_cornerTransforms != null && _cornerTransforms.Length == 8)
        {
            Gizmos.color = Color.red;
            Vector3 min = _combinedBounds.min;
            Vector3 max = _combinedBounds.max;

            Vector3[] localCorners = new Vector3[8]
            {
                new Vector3(min.x, min.y, min.z),
                new Vector3(max.x, min.y, min.z),
                new Vector3(min.x, max.y, min.z),
                new Vector3(max.x, max.y, min.z),
                new Vector3(min.x, min.y, max.z),
                new Vector3(max.x, min.y, max.z),
                new Vector3(min.x, max.y, max.z),
                new Vector3(max.x, max.y, max.z)
            };

            foreach (Vector3 localCorner in localCorners)
            {
                Vector3 worldCorner = transform.TransformPoint(localCorner);
                Gizmos.DrawSphere(worldCorner, 0.1f);
            }
        }
    }

    private void OnDestroy()
    {
        KillExistingAnimation();
    }
}