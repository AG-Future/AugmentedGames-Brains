using UnityEngine;

[CreateAssetMenu(fileName = "MapInfo", menuName = "Scriptable Objects/MapInfo")]
public class MapInfo : ScriptableObject
{
    public string sceneName;
    public string mapName;
    public Sprite mapSprite;
}
