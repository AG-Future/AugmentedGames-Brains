using TMPro;
using UnityEngine;

public class CoinLeftUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI coinText;

    public void OnUpdateCoinText(int coin)
    {
        coinText.text = "Coins x"+coin;
    }
}
