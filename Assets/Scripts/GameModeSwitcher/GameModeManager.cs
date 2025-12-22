using DG.Tweening;
using LGD.Core.Singleton;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

public class GameModeManager : MonoSingleton<GameModeManager>
{
    public GameModes startGameMode;

    public GameModes CurrentGameMode { get; private set; } = GameModes.Drones;
    public Image modeCover;

    private bool _isTransitioning = false;

    void Start()
    {
        SetMode(startGameMode);
        modeCover.DOFade(0, 0f);
    }

    [Button]
    public void SwitchGameMode(GameModes newMode)
    {
        if (CurrentGameMode == newMode)
            return;

        if (_isTransitioning)
            return;

        // End the current game mode first
        Publish(GameModeEventIds.ON_GAMEMODE_ENDED, CurrentGameMode);

        // Start the new game mode
        Publish(GameModeEventIds.ON_GAMEMODE_STARTED, newMode);
        Debug.Log($"Switched game mode to: {newMode}");

        modeCover.DOFade(1, 0.5f).OnStart(() => _isTransitioning = true).OnComplete(() => SetMode(newMode));
        modeCover.DOFade(0, 0.5f).SetDelay(0.7f).OnComplete(() => _isTransitioning = false);
    }

    public void SetMode(GameModes mode)
    {
        CurrentGameMode = mode;
        Publish(GameModeEventIds.ON_GAMEMODE_CHANGED, mode);
    }

}