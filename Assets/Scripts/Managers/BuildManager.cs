using System;
using System.Linq;
using Buildings;
using Buildings.BuildSystem;
using Data;
using DOTS.Authoring.Spawnable;
using DOTS.Components;
using DOTS.Components.Building;
using JUtils;
using TerrainGeneration;
using UI.Inventory;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;
using UnityEngine.EventSystems;
using static Unity.Mathematics.math;
using quaternion = Unity.Mathematics.quaternion;
using Tile = DOTS.Components.Building.Tile;

namespace Managers
{
    public class BuildManager : SingletonBehaviour<BuildManager>
    {
        [SerializeField] private InventoryItem   _selectedObject;
        [SerializeField] private BuildableObject _buildableObject;
        [Header("Effects")]
        [SerializeField] private ParticleSystem _placeParticle;
        [SerializeField] private ParticleSystem _destroyParticle;

        private Entity gridEntity;
        private TileGrid tileGrid;

        private int2? _selectedTile;
        

        protected override void Awake()
        {
            base.Awake();
            EntityManager mgr = World.DefaultGameObjectInjectionWorld.EntityManager;
            gridEntity = mgr.CreateEntity();
            mgr.AddComponent<TileGrid>(gridEntity);
            
            mgr.SetComponentData(gridEntity, tileGrid = new TileGrid {
                Tiles = new NativeHashMap<int2, Tile>(64, Allocator.Persistent)
            });
        }

        protected override void OnDestroy() {
            base.OnDestroy();

            EntityManager mgr = World.DefaultGameObjectInjectionWorld.EntityManager;
            mgr.DestroyEntity(gridEntity);
            tileGrid.Dispose();
            tileGrid = default;
        }

        /// <summary>
        /// QOL: Also set the buildable object
        /// </summary>
        private void OnValidate()
        {
            if (Application.isPlaying
                && isActiveAndEnabled
                && _buildableObject)
                _buildableObject.SetGhost(_selectedObject);
        }


        #region Building

        
        /// <summary>
        /// Build the selected item item on the tile
        /// </summary>
        public void Build(int2 tilePos)
        {
            if (!CanBuildOn(tilePos)) return;
            Tile tile = tileGrid[tilePos].Value;
            
            if (selectedObject.item is DeleteItem) {
                
                //  Particles
                Instantiate(_destroyParticle.gameObject, (Vector3)tile.WorldPosition - Vector3.down*.5f, Quaternion.identity);

                //  Checking if the building should be destroyed or not

                EntityManager mgr = World.DefaultGameObjectInjectionWorld.EntityManager;
                if (mgr.TryGetComponentObject(tile.Object, out BuildingItemData bid)) {
                    InventoryManager.AddItem(bid.Item, 1);
                }
                
                mgr.DestroyEntity(tile.Object);

                tile.Object = Entity.Null;
                tileGrid.SetTile(tile);
            }
            
            else {
                //  Build the item
                Instantiate(_placeParticle.gameObject, (Vector3)tile.WorldPosition - Vector3.down*.5f, Quaternion.identity);
                Build(selectedObject.item, tile.TilePosition, _buildableObject.transform.eulerAngles.y);
                selectedObject.amount--;
            }
        }


        /// <summary>
        /// Build a specific item on a specific tile
        /// </summary>
        public void Build(Item item, int2 tilePos, float rotation)
        {
            (bool didSpawn, EntityManager mgr, Entity entity) = Build(item.itemPrefab, tilePos, rotation);
            if (!didSpawn) return;
            
            mgr.AddComponent<BuildingItemData>(entity);
            mgr.SetComponentData(entity, new BuildingItemData { Item = item });
        }

        public (bool didSpawn, EntityManager mgr, Entity entity) Build(SpawnablePrefab itemPrefab, int2 tilePos, float rotation) {
            Tile tile = tileGrid[tilePos].Value;

            EntityManager mgr = World.DefaultGameObjectInjectionWorld.EntityManager;
            using EntityQuery query = mgr.CreateEntityQuery(
                ComponentType.ReadOnly<SpawnablePrefabManagerTag>(),
                ComponentType.ReadOnly<SpawnablePrefabBufferData>()
            );
            DynamicBuffer<SpawnablePrefabBufferData> bufferData = query.GetSingletonBuffer<SpawnablePrefabBufferData>();

            bool found = false;
            Entity prefabEntity = Entity.Null;
            foreach (SpawnablePrefabBufferData spawnablePrefabBufferData in bufferData) {
                if (spawnablePrefabBufferData.ReferenceId != itemPrefab.SpawnId) continue;
                found = true;
                prefabEntity = spawnablePrefabBufferData.Entity;
                break;
            }

            if (!found) {
                throw new Exception($"Could not find prefab entity with id {itemPrefab.SpawnId} for {itemPrefab.name}");
            }

            Entity entity = mgr.Instantiate(prefabEntity);
            mgr.SetComponentData(entity, LocalTransform.FromPositionRotation(tile.WorldPosition, quaternion.Euler(0, round(rotation / 90) / 2 * PI, 0)));

            if (mgr.HasComponent<PoweredBuildingData>(entity)) {
                mgr.CreateEntity(ComponentType.ReadOnly<UpdatePowerGridSignal>());
            }

            tile.Object = entity;
            tileGrid.SetTile(tile);

            return (true, mgr, entity);
        }

        #endregion


        #region Statics


        #region Properties


        public static TileGrid TileGrid => instance.tileGrid;

        public static int2? selectedTile
        {
            get => instance._selectedTile;
            set => instance._selectedTile = value.HasValue && instance.tileGrid.Contains(value.Value) ? value : null;
        }


        public static InventoryItem selectedObject
        {
            get => instance != null ? instance._selectedObject : null;
            set => instance._buildableObject.SetGhost(instance._selectedObject = value);
        }
        
        
        #endregion


        #region Tile management

        
        public static bool HasTile(int2 tilePos) {
            return instance.tileGrid.Contains(tilePos);
        }

        public static Tile? GetTile(int2 tilePosition) {
            return instance.tileGrid[tilePosition];
        }

        public static void SetTile(int2 position, Tile tile) {
            instance.tileGrid[position] = tile;
        }

        public static Tile GetSelectedTile() {
            if (instance._selectedTile == null) throw new NullReferenceException();
            return instance.tileGrid[instance._selectedTile.Value] ?? throw new NullReferenceException();
        }
        

        #endregion


        #region Building
        
        
        /// <summary>
        /// Check if a tile is buildable
        /// </summary>
        public static bool CanBuildOn(int2 tilePos) {
            if (selectedObject == null) return false;
            Tile? tileHUH = instance.tileGrid[tilePos];
            if (!tileHUH.HasValue) return false;
            if (EventSystem.current.IsPointerOverGameObject()) return false;

            Item item = selectedObject.item;
            Tile tile = tileHUH.Value;
            EntityManager mgr = World.DefaultGameObjectInjectionWorld.EntityManager;

            if (item is DeleteItem) {
                if (!tile.HasObject) return false;
                return !mgr.HasComponent<UnpickupableTag>(tile.Object);
            }
            
            if (tile.HasObject) return false;

            return item.canBuildOnCrystal == tile.HasCrystal;
        }


        /// <summary>
        /// Build the current selected tile
        /// </summary>
        public static void Build() {
            if (!instance._selectedTile.HasValue) return;
            if (!CanBuildOn(instance._selectedTile.Value)) return;
            instance.Build(instance._selectedTile.Value);
        }

        
        #endregion


        
        
        /// <summary>
        /// Create tiles from a list of positions
        /// </summary>
        /// <param name="cells"></param>
        public static void CreateTilesFromMap(Transform origin, MapTerrain cells) {
            Vector2Int offsetI = Vector2Int.RoundToInt(origin.position.XZToVector2());
            int2 offset = new(offsetI.x, offsetI.y);
            
            TileGrid grid = instance.tileGrid;
            grid.GridOffset = offset;
            
            for (int y = 0; y < cells.Size.y; y++) {
                for (int x = 0; x < cells.Size.x; x++) {
                    if (cells[y, x] == TerrainType.Water) continue;
                    Tile tile = new() {
                        Object = Entity.Null,
                        TilePosition = int2(x, y) + offset
                    };
                    grid.SetTile(tile);
                }
            }

            EntityManager mgr = World.DefaultGameObjectInjectionWorld.EntityManager;
            mgr.SetComponentData(instance.gridEntity, grid);
            instance.tileGrid = grid;
        }


        #region Utility


        /// <summary>
        /// Reset the build manager
        /// </summary>
        public static void ResetGrid()
        {
            instance.tileGrid.Clear();
        }
        
        
        /// <summary>
        /// Convert the vector to a vector on the grid.
        /// </summary>
        public static int2 GirdPosition(Vector3 vector)
        {
            return int2(round(vector.XZToVector2()));
        }
        

        #endregion
        

        #endregion
    }
}
