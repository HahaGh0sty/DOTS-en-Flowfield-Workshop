using DOTS.Components.Building;
using DOTS.Components.Building.Turrets;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;
using static Unity.Mathematics.math;
using quaternion = Unity.Mathematics.quaternion;

namespace DOTS.Systems.Building.Turret {
    public partial struct TurretRotateToTargetSystem : ISystem {

        private ComponentLookup<LocalToWorld> positionLookup;
        
        [BurstCompile]
        public void OnCreate(ref SystemState state) {
            positionLookup = state.GetComponentLookup<LocalToWorld>();
        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state) { }

        [BurstCompile]
        public void OnUpdate(ref SystemState state) {
            positionLookup.Update(ref state);

            state.Dependency = new RotateToTargetJob {
                PositionLookup = positionLookup,
                DT = SystemAPI.Time.DeltaTime
            }.ScheduleParallel(state.Dependency);
        }
    }


    [WithAll(typeof(IsPoweredTag))]
    [WithPresent(typeof(RotateOutOfRangeBlockerTag))]
    [BurstCompile]
    public partial struct RotateToTargetJob : IJobEntity {

        [ReadOnly] public ComponentLookup<LocalToWorld> PositionLookup;
        [ReadOnly] public float DT;

        public void Execute(
            ref LocalTransform localTransform,
            in LocalToWorld worldPosition,
            in TurretTargetData targetData,
            in RotatingTargetingData rotateData,
            in Parent parent,
            EnabledRefRW<RotateOutOfRangeBlockerTag> rotateBlocker
        ) {
            if (targetData.TargetEntity == Entity.Null) {
                rotateBlocker.ValueRW = true;
                return;
            }

            LocalToWorld parentPosition = PositionLookup[parent.Value];
            LocalToWorld enemyPosition = PositionLookup[targetData.TargetEntity];
            float3 myPos = worldPosition.Position;
            float3 dir = enemyPosition.Position - myPos;
            dir.y = 0; // always keep flat
            
            quaternion targetRot = mul(quaternion.LookRotation(dir, up()), inverse(parentPosition.Rotation));
            
            float ang = angle(localTransform.Rotation, targetRot);
            float maxDeg = min(1, DT * rotateData.RotateSpeed / ang);
            localTransform.Rotation = ang == 0.0f ? targetRot : slerp(localTransform.Rotation, targetRot, maxDeg);
            
            rotateBlocker.ValueRW = ang > radians(1);
        }
    }
}