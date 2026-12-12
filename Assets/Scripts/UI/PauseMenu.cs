using System;
using UnityEngine;
using UnityEngine.SceneManagement;



namespace UI
{
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] private GameObject _pauseMenu;
        private bool _isPaused;


        public bool isPaused
        {
            get => _isPaused;
            set {
                _pauseMenu.SetActive(_isPaused = value);
                Time.timeScale = value ? 0 : 1;
            }
        }


        private void Start()
        {
            isPaused = false;
        }


        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape)) {
                isPaused = !isPaused;
            }
        }


        public void MainMenu()
        {
            SceneManager.LoadScene(0);
        }
        
        
        public void UnPause()
        {
            isPaused = false;
        }


        private void OnDestroy()
        {
            if (!isPaused) return;
            Time.timeScale = 1f;
        }
    }
}
