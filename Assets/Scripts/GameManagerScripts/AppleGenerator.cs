using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class AppleGenerator : SceneSingleMono<AppleGenerator>
{
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private GameObject applePrefab;
    [SerializeField] private Camera mainCamera;

    private List<Vector3Int> validTilePositions = new List<Vector3Int>();
    private GameObject currentApple;
    private bool isAppleDestroyed = false;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
            
        CollectValidTiles();
        SpawnApple();
    }

    void Update()
    {
        if (currentApple == null && !isAppleDestroyed)
        {
            isAppleDestroyed = true;
            OnAppleDestroyed();
        }
    }

    private void CollectValidTiles()
    {
        validTilePositions.Clear();
        
        Vector3 cameraBottomLeft = mainCamera.ViewportToWorldPoint(new Vector3(0, 0, mainCamera.nearClipPlane));
        Vector3 cameraTopRight = mainCamera.ViewportToWorldPoint(new Vector3(1, 1, mainCamera.nearClipPlane));
        
        Vector3Int minTilePos = tilemap.WorldToCell(cameraBottomLeft);
        Vector3Int maxTilePos = tilemap.WorldToCell(cameraTopRight);

        for (int x = minTilePos.x; x <= maxTilePos.x; x++)
        {
            for (int y = minTilePos.y; y <= maxTilePos.y; y++)
            {
                Vector3Int tilePos = new Vector3Int(x, y, 0);
                if (!tilemap.HasTile(tilePos))
                {
                    validTilePositions.Add(tilePos);
                }
            }
        }
    }

    public void SpawnApple()
    {
        if (validTilePositions.Count == 0)
            return;

        int randomIndex = Random.Range(0, validTilePositions.Count);
        Vector3Int randomTilePos = validTilePositions[randomIndex];

        Vector3 worldPos = tilemap.GetCellCenterWorld(randomTilePos);

        currentApple = Instantiate(applePrefab, worldPos, Quaternion.identity);
        isAppleDestroyed = false;
    }

    private void OnAppleDestroyed()
    {
        SpawnApple();
    }

    public void DestroyApple()
    {
        if (currentApple != null)
        {
            Destroy(currentApple);
        }
    }
}