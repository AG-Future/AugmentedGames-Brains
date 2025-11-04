
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MapSelectUI : MonoBehaviour
{
    [SerializeField] private MapArray mapArray;
    [SerializeField] private Image mapDisplay;
    [SerializeField] private TMP_Text mapNameText;

    private int currentIndex = 0;

    void Start()
    {
        UpdateUI();
    }

    public void NextMap()
    {
        currentIndex = (currentIndex + 1) % mapArray.mapInfos.Count;
        UpdateUI();
    }

    public void PreviousMap()
    {
        currentIndex = (currentIndex - 1 + mapArray.mapInfos.Count) % mapArray.mapInfos.Count;
        UpdateUI();
    }

    public void SelectMap()
    {
        SceneManager.LoadScene(mapArray.mapInfos[currentIndex].sceneName);
    }

    private void UpdateUI()
    {
        mapDisplay.sprite = mapArray.mapInfos[currentIndex].mapSprite;
        mapNameText.text = mapArray.mapInfos[currentIndex].mapName;
    }
}