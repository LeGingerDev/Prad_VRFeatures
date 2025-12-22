using LGD.Core;
using LGD.Core.Events;
using UnityEngine;
using TMPro;
using Sirenix.OdinInspector;

public class MinigameTimerDisplay : BaseBehaviour
{
    [FoldoutGroup("References")]
    [SerializeField] private TextMeshProUGUI _timerText;

    [FoldoutGroup("References")]
    [SerializeField] private TextMeshProUGUI _challengesText;

    [FoldoutGroup("Settings")]
    [SerializeField] private Color _normalColor = Color.white;

    [FoldoutGroup("Settings")]
    [SerializeField] private Color _warningColor = Color.yellow;

    [FoldoutGroup("Settings")]
    [SerializeField] private Color _criticalColor = Color.red;

    [FoldoutGroup("Settings")]
    [SerializeField] private float _warningThreshold = 30f;

    [FoldoutGroup("Settings")]
    [SerializeField] private float _criticalThreshold = 10f;

    [Topic(GameModeEventIds.ON_GAMEMODE_TIMER_UPDATED)]
    public void OnTimerUpdated(object sender, float timeRemaining)
    {
        UpdateTimerDisplay(timeRemaining);
    }

    [Topic(GameModeEventIds.ON_GAMEMODE_SCORE_UPDATED)]
    public void OnScoreUpdated(object sender, GameInfoData data)
    {
        UpdateChallengesDisplay(data);
    }

    private void UpdateTimerDisplay(float timeRemaining)
    {
        if (_timerText == null)
            return;

        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);

        _timerText.text = $"{minutes:00}:{seconds:00}";

        // Update color based on time remaining
        if (timeRemaining <= _criticalThreshold)
        {
            _timerText.color = _criticalColor;
        }
        else if (timeRemaining <= _warningThreshold)
        {
            _timerText.color = _warningColor;
        }
        else
        {
            _timerText.color = _normalColor;
        }
    }

    private void UpdateChallengesDisplay(GameInfoData data)
    {
        if (_challengesText == null)
            return;

        _challengesText.text = $"{data.completedCount} / {data.totalCount}";
    }

    [Topic(GameModeEventIds.ON_GAMEMODE_STARTED)]
    public void OnMinigameStarted(object sender, GameModes mode)
    {
    }

    [Topic(GameModeEventIds.ON_GAMEMODE_ENDED)]
    public void OnMinigameEnded(object sender, GameModes mode)
    {

    }
}