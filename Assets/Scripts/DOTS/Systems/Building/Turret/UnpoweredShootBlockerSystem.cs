using DOTS.Components.Building;
using DOTS.Components.Building.Turrets;
using DOTS.Systems.Building.Power;
using Unity.Burst;
using Unity.Entities;

namespace DOTS.Systems.Building.Turret {
    
    [UpdateInGroup(typeof(PowerUpdatedSystemGroup))]
    [UpdateAfter(typeof(UpdateChildrenPoweredSystem))]
    public partial struct UnpoweredShootBlockerSystem : ISystem {
        [BurstCompile]
        public void OnCreate(ref SystemState state) {}
        
        [BurstCompile]
        public void OnDestroy(ref SystemState state) {}

        [BurstCompile]
        public void OnUpdate(ref SystemState state) {
            state.Dependency = new UpdateShootBlockersJob().Schedule(state.Dependency);
        }
    }


    [WithPresent(typeof(IsPoweredTag), typeof(UnpoweredShootBlockerTag))]
    [BurstCompile]
    public partial struct UpdateShootBlockersJob : IJobEntity {
        public void Execute(
            EnabledRefRO<IsPoweredTag> isPoweredTag,
            EnabledRefRW<UnpoweredShootBlockerTag> shootBlockerTag
        ) {
            shootBlockerTag.ValueRW = !isPoweredTag.ValueRO;
        }
    }
}