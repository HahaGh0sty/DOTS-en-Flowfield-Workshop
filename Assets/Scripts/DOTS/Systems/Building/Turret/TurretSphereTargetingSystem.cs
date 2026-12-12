using DOTS.Components.Building.Turrets;
using DOTS.Components.Enemy;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Physics;
using Unity.Transforms;
using static Unity.Mathematics.math;

namespace DOTS.Systems.Building.Turret {

    [UpdateInGroup(typeof(FixedStepSimulationSystemGroup))]
    public partial struct TurretSphereTargetingSystem : ISystem {
        private ComponentLookup<EnemyTag> enemyLookup;

        [BurstCompile]
        public void OnCreate(ref SystemState state) {
            state.RequireForUpdate<PhysicsWorldSingleton>();
            
            enemyLookup = state.GetComponentLookup<EnemyTag>();
        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state) { }

        [BurstCompile]
        public void OnUpdate(ref SystemState state) {
            enemyLookup.Update(ref state);

            PhysicsWorldSingleton physicsWorld = SystemAPI.GetSingleton<PhysicsWorldSingleton>();

            state.Dependency = new TurretSphereTargetingJob() {
                PhysicsWorld = physicsWorld,
                EnemyTagLookup = enemyLookup, 
            }.ScheduleParallel(state.Dependency);
        }
    }


    [BurstCompile]
    public partial struct TurretSphereTargetingJob : IJobEntity {

        [ReadOnly] public PhysicsWorldSingleton PhysicsWorld;
        [ReadOnly] public ComponentLookup<EnemyTag> EnemyTagLookup;
        
        public void Execute(
            in TurretSphereTargetData sphereTargetData,
            in LocalToWorld position,
            ref DynamicBuffer<EnemyInTurretVisionBufferData> enemyInVisionBuffer
        ) {
            NativeList<ColliderCastHit> hits = new(8, Allocator.TempJob);

            enemyInVisionBuffer.Clear();
            if (!PhysicsWorld.SphereCastAll(position.Position, sphereTargetData.Radius, up(), 0, ref hits, CollisionFilter.Default, QueryInteraction.IgnoreTriggers)) {
                return;
            }

            foreach (ColliderCastHit colliderCastHit in hits) {
                if (!EnemyTagLookup.HasComponent(colliderCastHit.Entity)) {
                    continue;
                }

                enemyInVisionBuffer.Add(new EnemyInTurretVisionBufferData { Value = colliderCastHit.Entity });
            }

            hits.Dispose();
            
        }
    }
}