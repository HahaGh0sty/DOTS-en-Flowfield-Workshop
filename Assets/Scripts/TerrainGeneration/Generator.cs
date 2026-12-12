using Buildings.BuildSystem;
using DOTS.Authoring.Spawnable;
using DOTS.Components.Building;
using JUtils;
using Managers;
using TerrainGeneration.Settings;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;
using static Unity.Mathematics.math;
using int2 = Unity.Mathematics.int2;

namespace TerrainGeneration
{
    public class Generator : SingletonBehaviour<Generator>
    {
        [SerializeField] private NavMeshSurface navmesh;
        [SerializeField] private MeshGrid meshGrid;
        
        [Header("Prefabs")]
        [SerializeField] private GameObject _crystalPrefab;
        [SerializeField] private SpawnablePrefab _mainBasePrefab;

        [Header("General")]
        [SerializeField, SerializeInterface(typeof(IGeneratorApi))]
        private Object generator;
        [SerializeField] private int _size;
        [SerializeField] private float _scale;

        [Header("Terrain")]
        [SerializeField, Unpack] private TerrainSettings terrainSettings;
        
        [Header("Coloring")]
        [SerializeField, Unpack] private ColoringSettings coloringSettings;
        
        [Header("Crystals")]
        [SerializeField] private int _minCrystals;
        [SerializeField] private int _maxCrystals;
        [SerializeField] private int _maxCrystalDistance;
        [Space]
        [SerializeField] private int _minNearbyCrystals;
        [SerializeField] private int _maxNearbyCrystals;
        [SerializeField] private int _nearbyCrystalsDistance;

        [Header("Base")]
        [SerializeField] private int _baseSpawnRadius;

        [SerializeField] private Transform _container;

        public MapTerrain mapTerrain { get; private set; }
        private IGeneratorApi generatorApi => (IGeneratorApi)generator;

        
        public void GenerateMap() {
            GenerateTerrain(generatorApi);
        }

        public void BenchmarkGenerate(IGeneratorApi generatorApi) {
            int seed = SeedProvider.seed;
            int2 mapSize = int2(_size, _size);
            
            DestroyChildren();
            
            using NativeHeightmap heightmap = new(mapSize, Allocator.Persistent);
            using NativeColoringSettings coloringSettings = this.coloringSettings.ToNativeColoringSettings(Allocator.Persistent);

            float timeStarted = Time.realtimeSinceStartup;
            generatorApi.GenerateTerrainPart(heightmap, terrainSettings, seed);
            
            float timeHeightmapEnded = Time.realtimeSinceStartup;
            Mesh mesh = generatorApi.GenerateMesh(heightmap, coloringSettings, terrainSettings);
            float timeMeshGenEnded = Time.realtimeSinceStartup;
            mesh.Optimize();
            _container.GetComponent<MeshFilter>().mesh = mesh;
            _container.GetComponent<MeshCollider>().sharedMesh = mesh;
            float timeApplyMeshEnded = Time.realtimeSinceStartup;
            float timeGeneratorEnded = Time.realtimeSinceStartup;
            float timeEnded = Time.realtimeSinceStartup;

            RecreateMapTerrain(heightmap, coloringSettings);

#if TRUE
            Debug.Log("====================\n"
                + $"Grid size: {new int2(_size, _size)}\n"
                + "\n"
                + $"Generator: {generatorApi.generatorName}\n"
                + $"Height Map: {timeHeightmapEnded - timeStarted}s\n"
                + $"Mesh Generation: {timeMeshGenEnded - timeHeightmapEnded}s\n"
                + $"Mesh Optimize + Application (UNITY): {timeApplyMeshEnded - timeMeshGenEnded}s\n"
                + $"Total generator time: {timeGeneratorEnded - timeStarted}s\n"
                + "\n"
                + $"Total elapsed time: {timeEnded - timeStarted} \n"
                + "====================", this);
#endif
        }
        

        public void GenerateTerrain(IGeneratorApi generatorApi) {
            int seed = SeedProvider.seed;
            int2 mapSize = int2(_size, _size);
            
            DestroyChildren();
            
            using NativeHeightmap heightmap = new(mapSize, Allocator.Persistent);
            using NativeColoringSettings coloringSettings = this.coloringSettings.ToNativeColoringSettings(Allocator.Persistent);

            generatorApi.GenerateTerrainPart(heightmap, terrainSettings, seed);
            
            Mesh mesh = generatorApi.GenerateMesh(heightmap, coloringSettings, terrainSettings);
            
            _container.GetComponent<MeshFilter>().mesh = mesh;
            _container.GetComponent<MeshCollider>().sharedMesh = mesh;

            RecreateMapTerrain(heightmap, coloringSettings);
            meshGrid.InitializeFromTerrain(mapTerrain);
            
            SpawnCrystals();
            SpawnBase();
            
            navmesh.BuildNavMesh();
        }

        protected override void OnDestroy() {
            base.OnDestroy();
            if (!mapTerrain.IsCreated) return;
            mapTerrain.Dispose();
            mapTerrain = new MapTerrain();
        }

        private void RecreateMapTerrain(NativeHeightmap heightmap, NativeColoringSettings coloringSettings) {
            if (this.mapTerrain.IsCreated) {
                this.mapTerrain.Dispose();
            }

            MapTerrain mapTerrain = new(heightmap.Size, Allocator.Domain);

            for (int y = 0; y < heightmap.Size.y; y++)
            for (int x = 0; x < heightmap.Size.x; x++) {
                mapTerrain[y, x] = coloringSettings.GetTerrainType(heightmap[y, x]);
            }

            this.mapTerrain = mapTerrain;
        }


        /// <summary>
        /// Randomly spawns crystals on the island.
        /// </summary>
        private void SpawnCrystals()
        {
            System.Random randomizer = new(SeedProvider.seed / 5 * 3);
            int nearbyCount = randomizer.Next(_minNearbyCrystals, _maxNearbyCrystals);
            int crystalCount = randomizer.Next(_minCrystals, _maxCrystals);
            int center = _size / 2;

            int nearbyRange  = _nearbyCrystalsDistance,
                crystalRange = _maxCrystalDistance;

            for (int i = 0; i < nearbyCount; i++) {
                int x = int.MaxValue, y = 0;
                for (int j = 0; j < 1000; j++) {
                    x = randomizer.Next(-nearbyRange, nearbyRange);
                    y = randomizer.Next(-nearbyRange, nearbyRange);

                    int2 tilePos = BuildManager.GirdPosition(new Vector3(x, 0, y));
                    Tile? tile = BuildManager.GetTile(tilePos);
                    
                    if (tile == null) continue;
                    if (tile.Value.HasCrystal) continue;
                    if (tile.Value.HasObject) continue;
                    if (mapTerrain[center + y, center + x] != TerrainType.ContaminatedGrass) continue;
                    break;
                }

                if (x == int.MaxValue) {
                    Debug.LogWarning("Nearby Crystal did not spawn");
                }

                Instantiate(
                    _crystalPrefab,
                    _container.position.Round() + new Vector3(
                        center+x, 1, center+y
                    ),
                    Quaternion.identity,
                    _container
                );
            }
            
            
            for (int i = 0; i < crystalCount; i++) {
                int x = int.MaxValue, y = 0;
                for (int j = 0; j < 1000; j++) {
                    x = randomizer.Next(-crystalRange, crystalRange);
                    y = randomizer.Next(-crystalRange, crystalRange);

                    int2 tilePos = BuildManager.GirdPosition(new Vector3(x, 0, y));
                    Tile? tile = BuildManager.GetTile(tilePos);

                    if (tile == null) continue;
                    if (tile.Value.HasCrystal) continue;
                    if (tile.Value.HasObject) continue;
                    if (mapTerrain[center + y, center + x] != TerrainType.ContaminatedGrass) continue;
                    break;
                }

                if (x == int.MaxValue) {
                    Debug.LogWarning("Far Crystal did not spawn");
                }

                Instantiate(
                    _crystalPrefab, 
                    _container.position.Round() + new Vector3(
                        center + x, 1, center + y
                    ),
                    Quaternion.identity,
                    _container
                );
            }
        }


        /// <summary>
        /// Spawn the base in the middle of the map
        /// </summary>
        private void SpawnBase()
        {
            System.Random randomizer = new(SeedProvider.seed / 3 * 2);
            int radius = _baseSpawnRadius / 2;
            Vector3 center = _container.position + new Vector3(_size*.5f, 0, _size*.5f);
            
            int i = 0;
            
            while (true) {
                int iDiv = i / 10;
                int x = randomizer.Next(-radius-iDiv, radius + iDiv);
                int y = randomizer.Next(-radius-iDiv, radius + iDiv);
                
                Vector3 targetPos = center + new Vector3(x, 0, y);
                int2 tilePos = BuildManager.GirdPosition(targetPos);
                Tile? tile = BuildManager.GetTile(tilePos);
                i++;
                if (tile == null) continue;
                if (tile.Value.HasCrystal) continue;
                if (tile.Value.HasObject) continue;
                BuildManager.instance.Build(_mainBasePrefab, tilePos, 0);
                break;
            }
        }


        /// <summary>
        /// Destroy all objects on the island
        /// </summary>
        private void DestroyChildren()
        {
            foreach (Transform child in _container.transform.GetChildren()) {
                Destroy(child.gameObject);
            }
        }


        #region Statics

        public static float maxWaterHeight => instance.terrainSettings.maxWaterHeight;

        #endregion
    }
}
