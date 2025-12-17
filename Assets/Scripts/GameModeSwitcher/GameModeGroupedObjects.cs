using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GameModeGroupedObjects
{
    public GameModes gameMode;
    public List<GameObject> objectsToToggle = new();

    public void ToggleObjects(bool isActive)
    {
        objectsToToggle.ForEach(obj => obj.SetActive(isActive));
    }
}
