using UnityEngine;
using UnityEngine.Video;

[CreateAssetMenu(fileName = "Tutorial_NAME", menuName = "Tutorial/New Tutorial Data")]
public class GameData : ScriptableObject
{
    public string gameId;
    public string gameTitle;
    public string gameSubtitle;
    public Sprite gameThumbnail;
    public VideoClip tutorialVideo;
    public GameModes gameMode;
}


