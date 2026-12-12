using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace UI
{
        public class PauseMenuUIController : MonoBehaviour
        {   
            public Toggle toggleAutoReset;
            public GameObject pauseMenu;
            private bool pausado = false;
            void Start()
            {
                toggleAutoReset.isOn = Opcoes.ReiniciarDireto;
            }
            
            private void Update()
            {
                if(Input.GetKeyDown(KeyCode.Escape))
                {
                    if (pausado) ContinueGame();
                    else PauseGame();
                }
            }

            public void RestartGame()
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }

            public void PauseGame()
            {
                pauseMenu.SetActive(true);
                Time.timeScale = 0f;
                pausado = true;
            }

            public void ContinueGame()
            {
                pauseMenu.SetActive(false);
                Time.timeScale = 1f;
                pausado = false;
            }
           

            public void AutoReset(bool valor)
            {
                
                Opcoes.ReiniciarDireto = valor;
            }
            public void MainMenu()
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene("MainMenu");
            }
        }
}