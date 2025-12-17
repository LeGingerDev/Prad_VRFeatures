using System.Collections.Generic;
using LGD.Core;
using LGD.Core.Events;
using UnityEngine;

public class GameModeChangeListener : BaseBehaviour
{
    public List<GameModeGroupedObjects> modeGroupedObjects = new();

    [Topic(GameModeEventIds.ON_GAMEMODE_CHANGED)]
    public void OnGameModeChanged(object sender, GameModes newMode)
    {
        Debug.Log($"Game mode changed to: {newMode}");
        modeGroupedObjects.ForEach(group =>
        {
            bool isActive = group.gameMode == newMode;
            group.ToggleObjects(isActive);
        });

    }
}
