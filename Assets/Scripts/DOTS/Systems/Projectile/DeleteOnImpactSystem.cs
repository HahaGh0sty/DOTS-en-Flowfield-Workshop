using DOTS.Components.Projectiles;
using Unity.Burst;
using Unity.Entities;
using Unity.Physics;

namespace DOTS.Systems.Projectile {
    
    [UpdateInGroup(typeof(FixedStepSimulationSystemGroup))]
    public partial struct DeleteOnImpactSystem : ISystem {

        private ComponentLookup<DeleteOnImpactTag> deleteTagLookup;

        [BurstCompile]
        public void OnCreate(ref SystemState state) {
            state.RequireForUpdate<EndFixedStepSimulationEntityCommandBufferSystem.Singleton>();
            state.RequireForUpdate<SimulationSingleton>();

            deleteTagLookup = state.GetComponentLookup<DeleteOnImpactTag>();
        }
        
        [BurstCompile]
        public void OnDestroy(ref SystemState state) {}
        
        [BurstCompile]
        public void OnUpdate(ref SystemState state) {
            deleteTagLookup.Update(ref state);
            SimulationSingleton simulationSingleton = SystemAPI.GetSingleton<SimulationSingleton>();
            EntityCommandBuffer ecb = SystemAPI.GetSingleton<EndFixedStepSimulationEntityCommandBufferSystem.Singleton>().CreateCommandBuffer(state.WorldUnmanaged);

            state.Dependency = new DeleteOnImpactJob {
                ECB = ecb,
                DeleteTagLookup = deleteTagLookup
            }.Schedule(simulationSingleton, state.Dependency);
        }
        
    }


    [BurstCompile]
    public struct DeleteOnImpactJob : ITriggerEventsJob {
        public EntityCommandBuffer ECB;
        public ComponentLookup<DeleteOnImpactTag> DeleteTagLookup;

        public void Execute(TriggerEvent triggerEvent) {
            TryDelete(triggerEvent.EntityA);
            TryDelete(triggerEvent.EntityB);
        }

        public void TryDelete(Entity entity) {
            if (!DeleteTagLookup.HasComponent(entity)) return;
            ECB.DestroyEntity(entity);
        }
    }
}