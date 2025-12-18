using System.Linq;
using DG.Tweening;
using LGD.Core;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class TutorialDisplayController : BaseBehaviour
{
    [SerializeField]
    private TextMeshProUGUI _tutorialTitleText;
    [SerializeField]
    private VideoPlayer _tutorialVideoPlayer;

    private GameData _currentTutorialData;

    public CanvasGroup _fadeCanvas;

    public void Awake()
    {
        _fadeCanvas = GetComponent<CanvasGroup>();
    }

    void Start()
    {
        ToggleCanvasFade(false, true);
    }

    public void Open()
    {
        ToggleCanvasFade(true);
    }

    public void Close()
    {
        ToggleCanvasFade(false);
        _currentTutorialData = null;
    }

    [Button]
    public void Initialise(GameData tutorialData)
    {
        Open();

        _currentTutorialData = tutorialData;

        _tutorialTitleText.text = tutorialData.gameTitle;
        _tutorialVideoPlayer.clip = tutorialData.tutorialVideo;
        _tutorialVideoPlayer.Play();
    }

    [Button]
    public void OnGameEntered()
    {
        GameModeManager.Instance.SwitchGameMode(_currentTutorialData.gameMode);
    }
    public void ToggleCanvasFade(bool isVisible, bool isInstant = false)
    {
        float duration = isInstant ? 0f : 0.5f;

        //use dotween and .OnComplete handle toggling interactable
        _fadeCanvas.DOFade(isVisible ? 1 : 0, duration).OnComplete(() =>
        {
            _fadeCanvas.interactable = isVisible;
            _fadeCanvas.blocksRaycasts = isVisible;
        });
    }

}

[RequireComponent(typeof(CanvasGroup))]
public abstract class FadableCanvasPanel : MonoBehaviour
{
    [FoldoutGroup("Fade Settings")]
    [SerializeField] private float _fadeDuration = 0.5f;

    [FoldoutGroup("Fade Settings")]
    [SerializeField] private bool _startHidden = true;

    [FoldoutGroup("References")]
    [SerializeField, ReadOnly] protected CanvasGroup _fadeCanvas;

    private Sequence _fadeSequence;

    protected virtual void Awake()
    {
        _fadeCanvas = GetComponent<CanvasGroup>();
    }

    protected virtual void Start()
    {
        if (_startHidden)
        {
            ToggleCanvasFade(false, true);
        }
    }

    public void Open()
    {
        ToggleCanvasFade(true);
        OnOpened();
    }

    public void Close()
    {
        ToggleCanvasFade(false);
        OnClosed();
    }

    protected void ToggleCanvasFade(bool isVisible, bool isInstant = false)
    {
        float duration = isInstant ? 0f : _fadeDuration;

        KillExistingFade();

        _fadeSequence = DOTween.Sequence();
        _fadeSequence.Append(_fadeCanvas.DOFade(isVisible ? 1 : 0, duration))
            .OnComplete(() =>
            {
                GetComponentsInChildren<Collider>().ToList().ForEach(collider => collider.enabled = isVisible);
                _fadeCanvas.interactable = isVisible;
                _fadeCanvas.blocksRaycasts = isVisible;
            });
    }

    private void KillExistingFade()
    {
        if (_fadeSequence != null && _fadeSequence.IsActive())
        {
            _fadeSequence.Kill();
        }
    }

    protected virtual void OnOpened() { }
    protected virtual void OnClosed() { }

    [FoldoutGroup("Testing")]
    [Button("Test Open")]
    private void TestOpen()
    {
        Open();
    }

    [FoldoutGroup("Testing")]
    [Button("Test Close")]
    private void TestClose()
    {
        Close();
    }

    protected virtual void OnDestroy()
    {
        KillExistingFade();
    }
}