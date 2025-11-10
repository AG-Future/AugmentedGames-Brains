using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameManagerScripts
{
    public class EscToTitleScene : MonoBehaviour
    {
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape)) SceneManager.LoadScene("TitleScene");
        }
    }
}
