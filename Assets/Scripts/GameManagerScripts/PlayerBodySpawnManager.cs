using UnityEngine;
using System.Collections.Generic;

public class PlayerBodySpawnManager : SceneSingleMono<PlayerBodySpawnManager>
{
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject bodyPrefab;
    
    private List<GameObject> bodyChain = new List<GameObject>();

    void Start()
    {
        if (player != null)
        {
            bodyChain.Add(player);
        }
    }

    public void Spawn()
    {
        GameObject newBody = ObjectPoolManager.Instance.Get(bodyPrefab,bodyChain[bodyChain.Count - 1].transform.position,new Vector3(0,0,0));
        
        
        if (bodyChain.Count > 0)
        {
            GameObject lastBody = bodyChain[bodyChain.Count - 1];
            newBody.GetComponent<SnakeBody>().SetParent(lastBody);
        }
        
        bodyChain.Add(newBody);
    }

    public GameObject GetLastBody()
    {
        if (bodyChain.Count > 0)
            return bodyChain[bodyChain.Count - 1];
        return null;
    }

    public int GetBodyCount()
    {
        return bodyChain.Count;
    }
}