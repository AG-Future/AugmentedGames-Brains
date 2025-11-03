using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MapArray", menuName = "Scriptable Objects/MapArray")]
public class MapArray : ScriptableObject
{
    public List<MapInfo> mapInfos;
}
