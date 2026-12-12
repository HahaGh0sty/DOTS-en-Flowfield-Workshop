using DOTS.Components.Building;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;

namespace DOTS.Systems.Building.Power {
    
    [UpdateInGroup(typeof(PowerUpdatedSystemGroup))]
    [UpdateAfter(typeof(PlumbingSystem))]
    public partial struct UpdateChildrenPoweredSystem : ISystem {

        private ComponentLookup<IsPoweredTag> poweredTagLookup;
        
        [BurstCompile]
        public void OnCreate(ref SystemState state) {
            poweredTagLookup = state.GetComponentLookup<IsPoweredTag>();
        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state) {
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state) {
            poweredTagLookup.Update(ref state);
            
            using EntityCommandBuffer ecb = new(Allocator.TempJob);
            
            new UpdateChildrenJob {
                ECB = ecb.AsParallelWriter(),
                PoweredTagLookup = poweredTagLookup
            }.ScheduleParallel(state.Dependency).Complete();
            
            ecb.Playback(state.EntityManager);
        }
    }


    [BurstCompile]
    [WithPresent(typeof(IsPoweredTag))]
    public partial struct UpdateChildrenJob : IJobEntity {
        public EntityCommandBuffer.ParallelWriter ECB;
        
        [ReadOnly] public ComponentLookup<IsPoweredTag> PoweredTagLookup;

        public void Execute(
            EnabledRefRO<IsPoweredTag> isPoweredTag,
            in DynamicBuffer<LinkedEntityGroup> childrenBuffer,
            [ChunkIndexInQuery] int sortKey
        ) {
            bool isPowered = isPoweredTag.ValueRO;
            
            foreach (LinkedEntityGroup linkedEntityGroup in childrenBuffer) {
                Entity entity = linkedEntityGroup.Value;
                if (!PoweredTagLookup.HasComponent(entity)) { continue; }
                
                ECB.SetComponentEnabled<IsPoweredTag>(sortKey, entity, isPowered);
            }
        }
    }
}