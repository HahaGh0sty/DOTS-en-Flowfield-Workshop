using DOTS.Components.Building.Turrets;
using DOTS.Systems.Building.Power;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using static Unity.Mathematics.math;

namespace DOTS.Systems.Building.Turret {
    
    [UpdateInGroup(typeof(TargetingSystemGroup))]
    public partial struct TurretSelectNearestTargetSystem : ISystem {

        private ComponentLookup<LocalToWorld> positionLookup;
        
        [BurstCompile]
        public void OnCreate(ref SystemState state) {
            positionLookup = state.GetComponentLookup<LocalToWorld>();
        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state) {
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state) {
            positionLookup.Update(ref state);
            
            state.Dependency = new SelectEnemyJob {
                PositionLookup = positionLookup
            }.ScheduleParallel(state.Dependency);
        }
    }


    [BurstCompile]
    public partial struct SelectEnemyJob : IJobEntity {

        [ReadOnly]
        public ComponentLookup<LocalToWorld> PositionLookup;

        public void Execute(
            in LocalToWorld world,
            ref TurretTargetData targetData,
            in DynamicBuffer<EnemyInTurretVisionBufferData> enemiesBuffer
        ) {
            float3 worldPosition = world.Position;
            Entity closestEnemy = Entity.Null;
            float enemyDistanceSqr = float.PositiveInfinity;

            foreach (EnemyInTurretVisionBufferData enemyElement in enemiesBuffer) {
                if (!PositionLookup.TryGetComponent(enemyElement.Value, out LocalToWorld ltw)) {
                    continue;
                }

                float3 position = ltw.Position;
                float distanceSqr = distancesq(worldPosition, position);
                if (!(distanceSqr < enemyDistanceSqr)) continue;
                closestEnemy = enemyElement.Value;
                enemyDistanceSqr = distanceSqr;
            }

            targetData.TargetEntity = closestEnemy;
        }
    }
}