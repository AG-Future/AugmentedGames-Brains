using System.Collections;
using UnityEngine;

public class CoinParticle : MonoBehaviour,IPoolingObject
{
    [SerializeField] private ParticleSystem particle;
    [SerializeField] private float lifeTime;
    public void OnBirth()
    {
        particle.Play();
    }

    private IEnumerator LifeFlow()
    {
        yield return new WaitForSeconds(lifeTime);
        ObjectPoolManager.Instance.Return(gameObject);
    }

    public void OnDeathInit()
    {
        
    }
}
