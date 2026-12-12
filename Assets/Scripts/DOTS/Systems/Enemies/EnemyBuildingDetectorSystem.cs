using DOTS.Components.Building;
using DOTS.Components.Building.Turrets;
using DOTS.Components.Enemy;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Physics;
using Unity.Transforms;
using static Unity.Mathematics.math;

namespace DOTS.Systems.Enemies {
    
    [UpdateInGroup(typeof(FixedStepSimulationSystemGroup))]
    public partial struct EnemyBuildingDetectorSystem : ISystem {
        
        private ComponentLookup<BuildingTag> buildingDataLookup;
        
        [BurstCompile]
        public void OnCreate(ref SystemState state) {
            state.RequireForUpdate<PhysicsWorldSingleton>();
            
            buildingDataLookup = state.GetComponentLookup<BuildingTag>();
        }
        
        [BurstCompile]
        public void OnDestroy(ref SystemState state) {}

        [BurstCompile]
        public void OnUpdate(ref SystemState state) {
            buildingDataLookup.Update(ref state);

            PhysicsWorldSingleton physicsWorld = SystemAPI.GetSingleton<PhysicsWorldSingleton>();

            state.Dependency = new EnemyDetectorSystemJob {
                PhysicsWorld = physicsWorld,
                BuildingDataLookup = buildingDataLookup
            }.ScheduleParallel(state.Dependency);
        }
    }
    
    
    [BurstCompile]
    public partial struct EnemyDetectorSystemJob : IJobEntity {

        [ReadOnly] public PhysicsWorldSingleton PhysicsWorld;
        [ReadOnly] public ComponentLookup<BuildingTag> BuildingDataLookup;

        public void Execute(
            in EnemySphereVisionData visionData,
            in LocalToWorld position,
            ref DynamicBuffer<EnemyTargetsBufferData> enemyTargetsBuffer
        ) {
            NativeList<ColliderCastHit> hits = new(8, Allocator.TempJob);

            enemyTargetsBuffer.Clear();
            if (!PhysicsWorld.SphereCastAll(position.Position, visionData.Radius, up(), 0, ref hits, CollisionFilter.Default, QueryInteraction.IgnoreTriggers)) {
                return;
            }
            
            foreach (ColliderCastHit colliderCastHit in hits) {
                if (!BuildingDataLookup.HasComponent(colliderCastHit.Entity)) {
                    continue;
                }

                enemyTargetsBuffer.Add(new EnemyTargetsBufferData {
                    Value = colliderCastHit.Entity
                });
            }

            hits.Dispose();
        }
    }
}