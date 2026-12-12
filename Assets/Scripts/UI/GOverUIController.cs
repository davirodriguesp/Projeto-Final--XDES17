using GameConfig;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UI
{
    public class GOverUIController : MonoBehaviour
    {
        
        public void StartGame()
        {
            if (GameMode.difMode == Dificuldade.Tutorial)
            {
                SceneManager.LoadScene("TutorialScene");
            }
            else
            {
                SceneManager.LoadScene("GameScene");
            }
           
        }

        public void MainMenu()
        {
            SceneManager.LoadScene("MainMenu");
        }

        public void QuitGame()
        {
            Application.Quit();
        }
    }
}