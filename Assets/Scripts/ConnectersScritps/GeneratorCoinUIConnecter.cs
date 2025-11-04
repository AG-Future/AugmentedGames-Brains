using UnityEngine;

public class GeneratorCoinUIConnecter : MonoBehaviour
{
    [SerializeField] private CoinLeftUI coinLeftUI;
    void Start()
    {
        ClassicGenerator.Instance.updateUI += coinLeftUI.OnUpdateCoinText;
        ClassicGenerator.Instance.Initialize();
    }
}
