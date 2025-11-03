using UnityEngine;

[CreateAssetMenu(fileName = "MapInfo", menuName = "Scriptable Objects/MapInfo")]
public class MapInfo : ScriptableObject
{
    public GameObject mapPrefab;
    public string mapName;
    public Sprite mapSprite;
}
