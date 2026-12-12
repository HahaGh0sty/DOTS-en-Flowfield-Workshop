using DOTS.Components.Health;
using DOTS.Components.Projectiles;
using Unity.Burst;
using Unity.Entities;
using Unity.Physics;
using UnityEngine;

namespace DOTS.Systems.Projectile {
    
    [UpdateInGroup(typeof(FixedStepSimulationSystemGroup))]
    public partial struct ImpactDamageEnemySystem : ISystem {

        private BufferLookup<DamageBufferData> damageBufferLookup;
        private ComponentLookup<ImpactDamageData> impactDataLookup;
        
        [BurstCompile]
        public void OnCreate(ref SystemState state) {
            state.RequireForUpdate<EndFixedStepSimulationEntityCommandBufferSystem.Singleton>();
            state.RequireForUpdate<SimulationSingleton>();

            damageBufferLookup = state.GetBufferLookup<DamageBufferData>();
            impactDataLookup = state.GetComponentLookup<ImpactDamageData>();
        }
        
        [BurstCompile]
        public void OnDestroy(ref SystemState state) {}

        [BurstCompile]
        public void OnUpdate(ref SystemState state) {
            impactDataLookup.Update(ref state);
            damageBufferLookup.Update(ref state);
            
            SimulationSingleton simulationSingleton = SystemAPI.GetSingleton<SimulationSingleton>();
            EntityCommandBuffer ecb = SystemAPI.GetSingleton<EndFixedStepSimulationEntityCommandBufferSystem.Singleton>().CreateCommandBuffer(state.WorldUnmanaged);

            state.Dependency = new ImpactDamageEnemyJob {
                ECB = ecb,
                ImpactDataLookup = impactDataLookup,
                DamageBufferLookup = damageBufferLookup
            }.Schedule(simulationSingleton, state.Dependency);
        }
    }
    
    
    [BurstCompile]
    public struct ImpactDamageEnemyJob : ITriggerEventsJob {
        public EntityCommandBuffer ECB;
        public ComponentLookup<ImpactDamageData> ImpactDataLookup;
        public BufferLookup<DamageBufferData> DamageBufferLookup;
        
        public void Execute(TriggerEvent triggerEvent) {
            TryDamage(triggerEvent.EntityA, triggerEvent.EntityB);
            TryDamage(triggerEvent.EntityB, triggerEvent.EntityA);
        }

        public void TryDamage(Entity projectile, Entity target) {
            if (!ImpactDataLookup.TryGetComponent(projectile, out ImpactDamageData impactData)) { return; }
            if (!DamageBufferLookup.HasBuffer(target)) { return; }
            
            ECB.AppendToBuffer(target, new DamageBufferData {
                Value = impactData.Value
            });
        }
    }
}