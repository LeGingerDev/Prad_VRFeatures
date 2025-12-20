using UnityEngine;
using LGD.Core;
using LGD.Core.Events;
using TMPro;
using UnityEngine.SocialPlatforms.Impl;

public class ScoreDisplay : BaseBehaviour
{
    public GameObject scorePanel;

    public TextMeshProUGUI scoreText;

    void Start()
    {
        scorePanel.SetActive(false);
    }

    [Topic(MinigameEventIds.ON_MINIGAME_STARTED)]
    public void OnMinigameStarted(object sender, GameModes mode)
    {
        scorePanel.SetActive(true);
    }

    [Topic(MinigameEventIds.ON_MINIGAME_ENDED)]
    public void OnMinigameEnded(object sender, GameModes mode)
    {
        scorePanel.SetActive(false);
    }

    [Topic(MinigameEventIds.ON_MINIGAME_SCORE_UPDATED)]
    public void OnMinigameScoreUpdated(object sender, GameInfoData gameInfo)
    {
        scoreText.text = $"Score: {gameInfo.score}/{gameInfo.totalScoreAquirable}";
        Debug.Log($"Score Updated: {gameInfo.score} / {gameInfo.totalScoreAquirable}");
    }
}
