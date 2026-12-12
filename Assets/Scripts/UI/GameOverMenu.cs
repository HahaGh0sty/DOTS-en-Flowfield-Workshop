using Enemies;
using TMPro;

using UnityEngine;
using UnityEngine.SceneManagement;



namespace UI
{
    public class GameOverMenu : MonoBehaviour
    {
        [SerializeField] private TMP_Text _waveText;


        public void DisplayStats()
        {
            _waveText.text = _waveText.text.Replace(
                "{X}", WaveSpawner.instance.currentWave.ToString()
            );
        }
        

        public void LoadScene(string name)
        {
            SceneManager.LoadScene(name);
        }
    }
}
