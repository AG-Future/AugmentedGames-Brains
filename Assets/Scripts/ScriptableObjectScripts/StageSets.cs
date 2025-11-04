using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class StageInfo
{
    public GameObject prefab;
    public int spawnCount;
}

[CreateAssetMenu(fileName = "StageSets", menuName = "Scriptable Objects/StageSets")]
public class StageSets : ScriptableObject
{
    public List<StageInfo> stageInfos;
}
