using System;
using DOTS.Components.Building.Turrets;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using static Unity.Mathematics.math;

namespace DOTS.Systems.Building.Turret {
    public partial struct ShootTurretSystem : ISystem {

        private ComponentLookup<LocalToWorld> positionLookup;
        private EntityQuery jobQuery;
        
        public void OnCreate(ref SystemState state) {
            state.RequireForUpdate<EndSimulationEntityCommandBufferSystem.Singleton>();
            positionLookup = state.GetComponentLookup<LocalToWorld>();

            using EntityQueryBuilder jobQueryBuilder = new EntityQueryBuilder(Allocator.Temp)
               .WithAll<TurretData, TurretBarrelBufferData, TurretTargetData>()
               .WithAllRW<TurretShootData>()
               .WithShootBlockers();

            jobQuery = jobQueryBuilder.Build(ref state);
        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state) { }

        [BurstCompile]
        public void OnUpdate(ref SystemState state) {

            EntityCommandBuffer ecb = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>().CreateCommandBuffer(state.WorldUnmanaged);
            positionLookup.Update(ref state);
            
            state.Dependency = new ShootTurretJob {
                PositionLookup = positionLookup,
                Now = (float)SystemAPI.Time.ElapsedTime,
                ECB = ecb.AsParallelWriter()
            }.ScheduleParallel(jobQuery, state.Dependency);
        }
    }


    [BurstCompile]
    public partial struct ShootTurretJob : IJobEntity {

        [ReadOnly]
        public ComponentLookup<LocalToWorld> PositionLookup;

        [ReadOnly]
        public float Now;

        public EntityCommandBuffer.ParallelWriter ECB;
        
        public void Execute(
            in TurretData turretData,
            ref TurretShootData shootData,
            in DynamicBuffer<TurretBarrelBufferData> barrelBuffer,
            in TurretTargetData targetData,
            [ChunkIndexInQuery] int sortKey
        ) {
            if (shootData.NextShot == 0) {
                shootData.NextShot = Now + turretData.ReloadSpeed;
            }
            
            if (shootData.NextShot > Now) { return; }
            if (targetData.TargetEntity == Entity.Null) { return; }

            shootData.NextShot = Now + turretData.ReloadSpeed;

            switch (turretData.BarrelSelectorType) {
                case BarrelSelectorType.Sequential:
                    ShootSequential(sortKey, in turretData, in barrelBuffer, ref shootData);
                    break;
                case BarrelSelectorType.All:
                    ShootAll(sortKey, in turretData, in barrelBuffer, ref shootData);
                    break;
                default: throw new ArgumentOutOfRangeException();
            }
        }

        private void ShootSequential(int sortKey, in TurretData turretData, in DynamicBuffer<TurretBarrelBufferData> barrelBuffer, ref TurretShootData shootData) {
            shootData.lastBarrelShot = (shootData.lastBarrelShot + 1) % barrelBuffer.Length;
            FireShot(sortKey, in turretData, barrelBuffer[shootData.lastBarrelShot].Anchor);
        }

        private void ShootAll(int sortKey, in TurretData turretData, in DynamicBuffer<TurretBarrelBufferData> barrelBuffer, ref TurretShootData shootData) {
            foreach (TurretBarrelBufferData barrelData in barrelBuffer) {
                FireShot(sortKey, in turretData, barrelData.Anchor);
            }
        }

        private void FireShot(int sortKey, in TurretData turretData, Entity barrel) {
            LocalToWorld shootPoint = PositionLookup[barrel];
            
            Entity entity = ECB.Instantiate(sortKey, turretData.Projectile);
            ECB.SetComponent(sortKey, entity, LocalTransform.FromPositionRotation(shootPoint.Position, shootPoint.Rotation));
        }
    }
}