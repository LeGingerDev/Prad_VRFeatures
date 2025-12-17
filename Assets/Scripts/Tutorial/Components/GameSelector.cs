using System;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GameSelector : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField, FoldoutGroup("References")]
    private GameData _tutorialData;
    [SerializeField, FoldoutGroup("References")]
    private TextMeshProUGUI _gameTitleText;
    [SerializeField, FoldoutGroup("References")]
    private TextMeshProUGUI _gameSubtitleText;
    [SerializeField, FoldoutGroup("References")]
    private Image _gameThumbnailImage;

    private Action<GameSelector> _onGameSelected;
    public GameData TutorialData => _tutorialData;
    public void Initialise(Action<GameSelector> onGameSelected)
    {
        _onGameSelected = onGameSelected;
        SetValues();

    }

    public void OnPointerDown(PointerEventData eventData)
    {
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _onGameSelected?.Invoke(this);
    }

    public void SetValues()
    {
        _gameTitleText.text = _tutorialData.gameTitle;
        _gameSubtitleText.text = _tutorialData.gameSubtitle;
        _gameThumbnailImage.sprite = _tutorialData.gameThumbnail;
    }

    public void TriggerPress()
    {
        _onGameSelected?.Invoke(this);
    }

    void OnValidate()
    {
        if (_tutorialData == null) return;
        SetValues();
    }


}
