using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

public class GameSelectionMenu : MonoBehaviour
{
    [SerializeField, FoldoutGroup("References")]
    private TutorialDisplayController _tutorialDisplayController;

    [SerializeField, FoldoutGroup("Events")]
    private UnityEvent<GameSelector> _onGameModeSelected;

    private List<GameSelector> _tutorialSelectors = new List<GameSelector>();
    public CanvasGroup _fadeCanvas;

    void Awake()
    {
        _fadeCanvas = GetComponent<CanvasGroup>();

        _tutorialSelectors = GetComponentsInChildren<GameSelector>(true).ToList();
        _tutorialSelectors.ForEach(selector => selector.Initialise(OnGameSelected));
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
    }

    private void OnGameSelected(GameSelector selectedGame)
    {
        _onGameModeSelected?.Invoke(selectedGame);
        _tutorialDisplayController.Initialise(selectedGame.TutorialData);
        Close();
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
