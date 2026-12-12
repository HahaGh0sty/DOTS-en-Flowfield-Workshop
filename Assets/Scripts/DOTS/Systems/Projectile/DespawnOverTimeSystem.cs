using DOTS.Components.Projectiles;
using Unity.Burst;
using Unity.Entities;

namespace DOTS.Systems.Projectile {
    public partial struct DespawnOverTimeSystem : ISystem {
        [BurstCompile]
        public void OnCreate(ref SystemState state) {
            state.RequireForUpdate<EndSimulationEntityCommandBufferSystem.Singleton>();
        }
        
        [BurstCompile]
        public void OnDestroy(ref SystemState state) {}

        [BurstCompile]
        public void OnUpdate(ref SystemState state) {
            EntityCommandBuffer ecb = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>().CreateCommandBuffer(state.WorldUnmanaged);
            
            state.Dependency = new DespawnOverTimeJob {
                ECB = ecb,
                DT = SystemAPI.Time.DeltaTime
            }.Schedule(state.Dependency);
        }
    }
    
    
    [BurstCompile]
    public partial struct DespawnOverTimeJob : IJobEntity {
        public EntityCommandBuffer ECB;
        public float DT;
        
        public void Execute(
            ref DespawnTimerData despawnTimerData,
            Entity entity
        ) {
            despawnTimerData.Value -= DT;
            if (despawnTimerData.Value > 0) return;
            ECB.DestroyEntity(entity);
        }
    }
}