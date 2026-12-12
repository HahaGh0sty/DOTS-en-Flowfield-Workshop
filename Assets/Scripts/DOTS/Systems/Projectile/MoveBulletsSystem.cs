using DOTS.Components.Projectiles;
using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;

namespace DOTS.Systems.Projectile {
    public partial struct MoveBulletsSystem : ISystem {
        [BurstCompile]
        public void OnCreate(ref SystemState state) {}
        
        [BurstCompile]
        public void OnDestroy(ref SystemState state) {}

        [BurstCompile]
        public void OnUpdate(ref SystemState state) {
            state.Dependency = new MoveBulletsJob {
                DT = SystemAPI.Time.DeltaTime
            }.Schedule(state.Dependency);
        }
    }
    
    [BurstCompile]
    public partial struct MoveBulletsJob : IJobEntity {
        public float DT;
        
        public void Execute(
            ref LocalTransform localTransform,
            in BulletProjectile bulletProjectile
        ) {
            localTransform.Position += localTransform.Forward() * bulletProjectile.Speed * DT;
        }
    }
}