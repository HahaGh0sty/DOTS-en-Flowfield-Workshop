using DOTS.Components.Enemy;
using Unity.Burst;
using Unity.Entities;
using Unity.Physics;
using Unity.Physics.Systems;
using Unity.Transforms;
using static Unity.Mathematics.math;
using float3 = Unity.Mathematics.float3;
using quaternion = Unity.Mathematics.quaternion;

namespace DOTS.Systems.Enemies {
    
    [UpdateAfter(typeof(PhysicsSystemGroup))]
    public partial struct StableEnemiesSystem : ISystem {
        [BurstCompile]
        public void OnCreate(ref SystemState state) {}
        
        [BurstCompile]
        public void OnDestroy(ref SystemState state) {}

        [BurstCompile]
        public void OnUpdate(ref SystemState state) {
            state.Dependency = new StableEnemiesJob().Schedule(state.Dependency);
        }
    }
    
    [WithAll(typeof(EnemyTag))]
    [BurstCompile]
    public partial struct StableEnemiesJob: IJobEntity {

        public void Execute(
            ref LocalTransform localTransform,
            ref PhysicsVelocity physicsVelocity
        ) {
            physicsVelocity.Angular = float3.zero;
            physicsVelocity.Linear = min(8, length(physicsVelocity.Linear)) * normalizesafe(physicsVelocity.Linear);

            float3 fwd = localTransform.Forward();
            fwd.y = 0;
            localTransform.Rotation = quaternion.LookRotation(fwd, up());
        }
        
    }
}