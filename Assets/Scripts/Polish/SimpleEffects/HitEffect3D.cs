using UnityEngine;
using DG.Tweening;
using Sirenix.OdinInspector;

public class HitEffect3D : MonoBehaviour
{
    [Title("Material Settings")]
    [SerializeField, Required]
    [Tooltip("The renderer whose material will flash")]
    private Renderer targetRenderer;

    [SerializeField]
    [Tooltip("Use a specific material index if the renderer has multiple materials")]
    private int materialIndex = 0;

    [Title("Flash Settings")]
    [SerializeField, ColorUsage(false)]
    private Color flashColor = Color.red;

    [SerializeField, Range(0.1f, 2f)]
    private float flashDuration = 0.3f;

    [SerializeField]
    [Tooltip("Ease type for the flash animation")]
    private Ease flashEase = Ease.OutQuad;

    [SerializeField]
    [Tooltip("Property name to animate (usually _Color or _BaseColor for URP)")]
    private string colorPropertyName = "_Color";

    [Title("Advanced")]
    [SerializeField]
    [Tooltip("If true, uses emission color for the flash instead of base color")]
    private bool useEmission = false;

    [SerializeField, ShowIf(nameof(useEmission))]
    private string emissionPropertyName = "_EmissionColor";

    private Material materialInstance;
    private Color originalColor;
    private Tween activeTween;

    private void Awake()
    {
        if (targetRenderer == null)
        {
            targetRenderer = GetComponent<Renderer>();
        }

        if (targetRenderer != null)
        {
            // Create material instance to avoid affecting other objects
            Material[] materials = targetRenderer.materials;
            materialInstance = materials[materialIndex];
            targetRenderer.materials = materials;

            // Store original color
            string propertyToUse = useEmission ? emissionPropertyName : colorPropertyName;
            if (materialInstance.HasProperty(propertyToUse))
            {
                originalColor = materialInstance.GetColor(propertyToUse);
            }
        }
        else
        {
            Debug.LogError($"[HitEffect3D] No Renderer found on {gameObject.name}", this);
        }
    }

    [Button("Test Flash"), DisableInEditorMode]
    public void Flash()
    {
        if (materialInstance == null)
        {
            Debug.LogWarning("[HitEffect3D] Material instance not initialized");
            return;
        }

        // Kill any active tween to prevent conflicts
        activeTween?.Kill();

        string propertyToUse = useEmission ? emissionPropertyName : colorPropertyName;

        // Flash to the flash color then back to original
        activeTween = materialInstance.DOColor(flashColor, propertyToUse, flashDuration * 0.5f)
            .SetEase(flashEase)
            .OnComplete(() =>
            {
                activeTween = materialInstance.DOColor(originalColor, propertyToUse, flashDuration * 0.5f)
                    .SetEase(flashEase);
            });
    }

    [Button("Update Original Color"), DisableInEditorMode]
    public void UpdateOriginalColor()
    {
        if (materialInstance != null)
        {
            string propertyToUse = useEmission ? emissionPropertyName : colorPropertyName;
            if (materialInstance.HasProperty(propertyToUse))
            {
                originalColor = materialInstance.GetColor(propertyToUse);
                Debug.Log($"[HitEffect3D] Updated original color to: {originalColor}");
            }
        }
    }

    private void OnDestroy()
    {
        // Clean up the tween
        activeTween?.Kill();

        // Destroy the material instance to prevent memory leaks
        if (materialInstance != null)
        {
            Destroy(materialInstance);
        }
    }

#if UNITY_EDITOR
    [Button("Preview Flash (Editor)")]
    private void PreviewFlashEditor()
    {
        if (!Application.isPlaying)
        {
            Debug.Log("[HitEffect3D] Flash preview only works in Play Mode");
            return;
        }
        Flash();
    }

    void OnValidate()
    {
        targetRenderer = GetComponent<Renderer>();
    }
#endif
}