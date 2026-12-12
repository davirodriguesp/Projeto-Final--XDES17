using UnityEngine;
using UnityEngine.SceneManagement;

namespace UI
{
    public class MainUIController : MonoBehaviour
    {
        public void StartGame()
        {
            Player.ResetarCheckpoint();
            SceneManager.LoadScene("ModeSelectScene");
        }

        public void QuitGame()
        {
            Application.Quit();
        }
    }
}
