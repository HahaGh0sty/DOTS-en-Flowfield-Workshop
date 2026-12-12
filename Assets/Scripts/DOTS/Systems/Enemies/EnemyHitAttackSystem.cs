using DOTS.Components.Enemy;
using DOTS.Components.Health;
using Unity.Burst;
using Unity.Entities;

namespace DOTS.Systems.Enemies {
    
    public partial struct EnemyHitAttackSystem : ISystem {
        [BurstCompile]
        public void OnCreate(ref SystemState state) {
            state.RequireForUpdate<EndSimulationEntityCommandBufferSystem.Singleton>();
        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state) {
            
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state) {
            EntityCommandBuffer ecb = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>().CreateCommandBuffer(state.WorldUnmanaged);
            float now = (float)SystemAPI.Time.ElapsedTime;

            state.Dependency = new EnemyHitAttackJob {
                ECB = ecb,
                Now = now
            }.Schedule(state.Dependency);
        }
    }


    [BurstCompile]
    public partial struct EnemyHitAttackJob : IJobEntity {

        public EntityCommandBuffer ECB;
        public float Now;
        
        public void Execute(
            in CurrentEnemyTargetData targetData,
            in EnemyHitAttackData hitAttackData,
            ref EnemyAttackCooldownData cooldownData
        ) {
            Entity turretEntity = targetData.Value;

            if (cooldownData.NextAttack == 0) {
                cooldownData.NextAttack = Now + hitAttackData.AttackSpeed;
            }
            
            if (turretEntity == Entity.Null) {
                return;
            }

            if (cooldownData.NextAttack > Now) {
                return;
            }

            cooldownData.NextAttack = Now + hitAttackData.AttackSpeed;
            ECB.AppendToBuffer(turretEntity, new DamageBufferData {
                Value = hitAttackData.Damage
            });
        }
    }
}