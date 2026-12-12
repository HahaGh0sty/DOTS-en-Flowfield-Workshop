using DOTS.Components.Health;
using DOTS.Systems.Building.Power;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;

namespace DOTS.Systems.Health {
    
    [UpdateInGroup(typeof(HealthSystemGroup), OrderFirst = true)]
    public partial struct DeadCheckSystem : ISystem {
        [BurstCompile]
        public void OnCreate(ref SystemState state) {
            state.RequireForUpdate<EndSimulationEntityCommandBufferSystem.Singleton>();
        }
        
        [BurstCompile]
        public void OnDestroy(ref SystemState state) {}

        [BurstCompile]
        public void OnUpdate(ref SystemState state) {
            using EntityCommandBuffer ecb = new(Allocator.TempJob);

            new AddDeadTagJob {
                ECB = ecb.AsParallelWriter()
            }.ScheduleParallel(state.Dependency).Complete();
            
            ecb.Playback(state.EntityManager);
        }
    }


    [BurstCompile]
    public partial struct AddDeadTagJob : IJobEntity {
        public EntityCommandBuffer.ParallelWriter ECB;

        private void Execute(
            ref DynamicBuffer<DamageBufferData> healthChangeBuffer,
            ref HealthData healthData,
            Entity entity,
            [ChunkIndexInQuery] int sortKey
        ) {
            foreach (DamageBufferData damageBufferData in healthChangeBuffer) {
                healthData.Health -= damageBufferData.Value;
            }

            healthChangeBuffer.Clear();

            if (healthData.Health <= 0) {
                ECB.SetComponentEnabled<IsDeadTag>(sortKey, entity, true);
            }
        }
    }
}