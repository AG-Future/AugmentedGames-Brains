using System;
using Unity.VisualScripting;
using UnityEngine;

public class Apple : MonoBehaviour,IPoolingObject
{
    [SerializeField] private GameObject particle;
    public void OnBirth()
    {
        
    }

    public void OnDeathInit()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerBodySpawnManager.Instance.Spawn();
            AppleGenerator.Instance.DestroyApple();
            ObjectPoolManager.Instance.Get(particle,gameObject.transform.position,new Vector3(0,0,0));
            Destroy(gameObject);
        }
    }
}
