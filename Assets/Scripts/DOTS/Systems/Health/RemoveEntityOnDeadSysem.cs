using DOTS.Components.Health;
using DOTS.Systems.Building.Power;
using Unity.Burst;
using Unity.Entities;
using Unity.Jobs;

namespace DOTS.Systems.Health {
    
    [UpdateInGroup(typeof(HealthSystemGroup))]
    public partial struct DestroyEntityOnDeadSystem : ISystem {
        [BurstCompile]
        public void OnCreate(ref SystemState state) {
            state.RequireForUpdate<EndSimulationEntityCommandBufferSystem.Singleton>();
        }
        
        [BurstCompile]
        public void OnDestroy(ref SystemState state) {}
        
        [BurstCompile]
        public void OnUpdate(ref SystemState state) {
            EntityCommandBuffer ecb = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>().CreateCommandBuffer(state.WorldUnmanaged);

            state.Dependency = new DestroySelfOnDeadJob {
                ECB = ecb
            }.Schedule(state.Dependency);
            
            state.Dependency = new DestroyEntityOnDeadJob {
                ECB = ecb
            }.Schedule(state.Dependency);
        }
    }
    
    
    [WithAll(typeof(IsDeadTag), typeof(DestroySelfOnDeathTag))]
    [BurstCompile]
    public partial struct DestroySelfOnDeadJob : IJobEntity {

        public EntityCommandBuffer ECB;
        
        public void Execute(
            Entity entity
        ) {
            ECB.DestroyEntity(entity);
        }
    }
    
    
    [WithAll(typeof(IsDeadTag))]
    [BurstCompile]
    public partial struct DestroyEntityOnDeadJob : IJobEntity {

        public EntityCommandBuffer ECB;

        public void Execute(
            in DestroyEntityOnDeathData destroyEntity,
            Entity entity
        ) {
            ECB.DestroyEntity(destroyEntity.Entity);
            ECB.SetComponentEnabled<DestroyEntityOnDeathData>(entity, false);
        }
    }
}