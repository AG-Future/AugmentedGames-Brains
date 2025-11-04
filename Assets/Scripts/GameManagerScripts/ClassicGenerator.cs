using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ClassicGenerator : MonoBehaviour
{
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private GameObject spawnPrefab;
    [SerializeField] private int spawnCount = 10;

    private List<Vector3Int> emptyTiles = new List<Vector3Int>();

    void Start()
    {
        InitEmptyTiles();
        SpawnObjects();
    }

    private void InitEmptyTiles()
    {
        emptyTiles.Clear();
        BoundsInt bounds = tilemap.cellBounds;

        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                if (!tilemap.HasTile(pos))
                {
                    emptyTiles.Add(pos);
                }
            }
        }
    }

    public void SetTilemap(Tilemap newTilemap)
    {
        tilemap = newTilemap;
        InitEmptyTiles();
    }

    private void SpawnObjects()
    {
        if (emptyTiles.Count == 0)
        {
            Debug.LogWarning("No empty tiles found!");
            return;
        }
        
        for (int i = emptyTiles.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (emptyTiles[i], emptyTiles[j]) = (emptyTiles[j], emptyTiles[i]);
        }

        int count = Mathf.Min(spawnCount, emptyTiles.Count);

        for (int i = 0; i < count; i++)
        {
            Vector3 worldPos = tilemap.CellToWorld(emptyTiles[i]) + tilemap.cellSize / 2;
            ObjectPoolManager.Instance.Get(gameObject,worldPos,new Vector3Int(0,0,45));
        }
        
        emptyTiles.RemoveRange(0, count);
    }
}