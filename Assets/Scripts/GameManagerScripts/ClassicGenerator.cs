using System;
using System.Collections.Generic;
using NetworkScripts;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

public class ClassicGenerator : SceneSingleMono<ClassicGenerator>
{
    public event Action<int> updateUI;
    [SerializeField] private StageSets stageSets;
    [SerializeField] private GameObject spawnPrefab;
    [SerializeField] private GameObject player;
    private Tilemap _currentTilemap;
    private int _spawnCount;

    private List<Vector3Int> _emptyTiles = new List<Vector3Int>();


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) SceneManager.LoadScene("Scenes/AGClassic");
    }

    public void Initialize()
    {
        StageRandomizer();
        InitEmptyTiles();
        SpawnObjects();
        updateUI?.Invoke(_spawnCount);
    }

    private void StageRandomizer()
    {
        var index =Random.Range(0,stageSets.stageInfos.Count);
        _currentTilemap=Instantiate(stageSets.stageInfos[index].prefab, Vector3.zero, Quaternion.identity).transform.GetChild(0).GetComponent<Tilemap>();
        _spawnCount+=stageSets.stageInfos[index].spawnCount;
    }

    private void InitEmptyTiles()
    {
        _emptyTiles.Clear();
        BoundsInt bounds = _currentTilemap.cellBounds;

        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                if (!_currentTilemap.HasTile(pos))
                {
                    _emptyTiles.Add(pos);
                }
            }
        }
    }

    public void SetTilemap(Tilemap newTilemap)
    {
        _currentTilemap = newTilemap;
        InitEmptyTiles();
    }

    private void SpawnObjects()
    {
        if (_emptyTiles.Count == 0)
        {
            Debug.LogWarning("No empty tiles found!");
            return;
        }
        
        for (int i = _emptyTiles.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (_emptyTiles[i], _emptyTiles[j]) = (_emptyTiles[j], _emptyTiles[i]);
        }

        int count = Mathf.Min(_spawnCount, _emptyTiles.Count);

        for (int i = 0; i < count; i++)
        {
            Vector3 worldPos = _currentTilemap.CellToWorld(_emptyTiles[i]) + _currentTilemap.cellSize / 2;
            //Instantiate(spawnPrefab, worldPos, Quaternion.Euler(0,0,45));
            ObjectPoolManager.Instance.Get(spawnPrefab,worldPos, new Vector3(0,0,45));
        }
        player.transform.position = _currentTilemap.CellToWorld(_emptyTiles[count + 1]) + _currentTilemap.cellSize / 2;
        
        _emptyTiles.RemoveRange(0, count+1);
    }

    public void CoinConsume()
    {
        _spawnCount--;
        updateUI?.Invoke(_spawnCount);
        if (_spawnCount <= 0)
        {
            SceneManager.LoadScene("Scenes/AGClassic");
        }
    }
}