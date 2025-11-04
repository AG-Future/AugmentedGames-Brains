using System;
using Unity.VisualScripting;
using UnityEngine;

public class ClassicCoin : MonoBehaviour,IPoolingObject
{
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
            ObjectPoolManager.Instance.Return(gameObject);
        }
    }
}
