using System;

using Buildings.BuildSystem;

using JUtils;

using TerrainGeneration;

using TMPro;

using UnityEngine;
using UnityEngine.SceneManagement;



namespace Managers
{
    public class MapPreviewManager : SingletonBehaviour<MapPreviewManager>
    {
        [SerializeField] private TMP_InputField _seedInput;
        [SerializeField] private float _generateCooldown = 1f;
        [SerializeField] private string _gameSceneName = "Game";

        private float _canGenerateAt;


        private void Start()
        {
            _seedInput.text = SeedProvider.seed.ToString();
            GenerateMap();
        }


        public void Play()
        {
            SceneManager.LoadScene(_gameSceneName);
        }


        public void Quit()
        {
            Debug.Log("Quit!");
            Application.Quit();
        }


        public void RandomizeSeed()
        {
            if (Time.time < _canGenerateAt) return;
            SeedProvider.RegenerateSeed();
            _seedInput.text = SeedProvider.seed.ToString();
            GenerateMap();
        }

        
        public void GenerateMap()
        {
            if (Time.time < _canGenerateAt) return;
            _canGenerateAt = Time.time + _generateCooldown;
            
            if (!int.TryParse(_seedInput.text, out int seed)) {
                SeedProvider.RegenerateSeed();
                seed = SeedProvider.seed;
                _seedInput.text = seed.ToString();
            }
            
            SeedProvider.seed = seed;
            
            Generator generator = Generator.instance;
            MeshGrid meshGrid = generator.GetComponentInChildren<MeshGrid>();
            
            BuildManager.ResetGrid();
            
            generator.GenerateMap();
        }
    }
}
