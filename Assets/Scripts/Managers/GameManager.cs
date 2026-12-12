using System;
using System.Collections;

using Buildings.BuildSystem;
using Enemies;
using JUtils;

using TerrainGeneration;

using TMPro;

using UI;
using UI.Cards;
using Unity.Entities;
using Unity.Scenes;
using UnityEngine;



namespace Managers
{
    public class GameManager : SingletonBehaviour<GameManager>
    {
        [SerializeField] protected Generator _generator;
        [SerializeField] protected TMP_Text _countdown;
        [SerializeField] protected GameOverMenu _gameOverMenu;
        [SerializeField] private SubScene _entitiesScene;
        
        [SerializeField] protected float _maxCooldownTime = 10f;
        
        protected bool _isInCooldown = false;

        private Entity sceneEntity;
        
        
        private IEnumerator Start() {
            World entityWorld = World.DefaultGameObjectInjectionWorld;
            sceneEntity = SceneSystem.LoadSceneAsync(entityWorld.Unmanaged, _entitiesScene.SceneGUID);

            yield return new WaitUntil(() => SceneSystem.IsSceneLoaded(entityWorld.Unmanaged, sceneEntity));
            
            _gameOverMenu.gameObject.SetActive(false);
            _generator.GenerateMap();
            CardManager.instance.SpawnCards();
        }

        protected override void OnDestroy() {
            base.OnDestroy();
            World entityWorld = World.DefaultGameObjectInjectionWorld;
            SceneSystem.UnloadScene(entityWorld.Unmanaged, sceneEntity);
        }

        public void CardsSpawned()
        {
            StartCoroutine(CardsSpawnedCoroutine());
        }
        
        
        protected IEnumerator CardsSpawnedCoroutine()
        {
            if (_isInCooldown) throw new Exception("CardsSpawnedCoroutine called while in cooldown");
            
            _isInCooldown = true;
            _countdown.gameObject.SetActive(true);

            float timer = _maxCooldownTime;
            while (_isInCooldown && timer > 0) {
                timer -= Time.deltaTime;
                _countdown.text = timer.ToString("0");
                yield return null;
            }
            
            _countdown.gameObject.SetActive(false);
            _isInCooldown = false;
            
            WaveSpawner.instance.SpawnWave();
        }


        public void ExitCooldown()
        {
            _isInCooldown = false;
        }


        public static void GameOver()
        {
            instance._gameOverMenu.gameObject.SetActive(true);
            instance._gameOverMenu.DisplayStats();
        }
    }
}
