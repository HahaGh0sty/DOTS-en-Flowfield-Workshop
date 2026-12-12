using System;
using DOTS.Components;
using DOTS.Components.Enemy;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;

namespace DOTS.Systems.Enemies {
    [UpdateInGroup(typeof(InitializationSystemGroup))]
    public partial class SpawnEnemiesSystem : SystemBase {
        protected override void OnCreate() {
            RequireForUpdate<EndSimulationEntityCommandBufferSystem.Singleton>();
            RequireForUpdate<SpawnablePrefabBufferData>();
            EventBus.instance.SpawnEnemySignal += HandleEnemySpawnSignal;
        }

        protected override void OnDestroy() {
            EventBus.instance.SpawnEnemySignal -= HandleEnemySpawnSignal;
        }

        protected override void OnUpdate() {
            EntityCommandBuffer ecb = SystemAPI.GetSingleton<EndInitializationEntityCommandBufferSystem.Singleton>().CreateCommandBuffer(World.Unmanaged);
            DynamicBuffer<SpawnablePrefabBufferData> spawnableBuffer = SystemAPI.GetSingletonBuffer<SpawnablePrefabBufferData>();

            Dependency = new SpawnEnemiesJob {
                ECB = ecb,
                SpawnableBuffer = spawnableBuffer
            }.Schedule(Dependency);
        }

        private void HandleEnemySpawnSignal(EnemySpawnData obj) {
            Entity entity = EntityManager.CreateEntity();
            EntityManager.AddComponentData(entity, obj);
        }
    }


    [BurstCompile]
    public partial struct SpawnEnemiesJob : IJobEntity {
        public EntityCommandBuffer ECB;
        
        [ReadOnly]
        public DynamicBuffer<SpawnablePrefabBufferData> SpawnableBuffer;

        public void Execute(
            in EnemySpawnData spawnData,
            Entity entity
        ) {
            ECB.DestroyEntity(entity);

            Entity enemyPrefab = SpawnableBuffer.GetPrefab(spawnData.SpawnableId);

            for (int i = 0; i < spawnData.SpawnCount; i++) {
                Entity spawnedEnemy = ECB.Instantiate(enemyPrefab);
                ECB.SetComponent(spawnedEnemy, LocalTransform.FromPosition(spawnData.SpawnPosition));
            }
        }
    }
}