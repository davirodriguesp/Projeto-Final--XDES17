using UnityEngine;
using UnityEngine.SceneManagement;
using GameConfig;

namespace UI
{ 
    public class SelectModeUIController : MonoBehaviour
    {
        public void TutorialGame()
        {
           
            SceneManager.LoadScene("TutorialScene");
        }
        public void ModeGame(int mode)
        {
            GameMode.difMode =(Dificuldade)mode;
            SceneManager.LoadScene("GameScene");
        }
    }
}
