using DOTS.Components.Building;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;

namespace DOTS.Systems.Building.Power {
    public partial struct PoweredBuildingCleanupSystem : ISystem {
        private EntityArchetype updateGridArchetype;
        
        public void OnCreate(ref SystemState state) {
            updateGridArchetype = state.EntityManager.CreateArchetype(ComponentType.ReadOnly<UpdatePowerGridSignal>());
        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state) {
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state) {
            using EntityCommandBuffer ecb = new(Allocator.Temp);
            
            foreach (var (_, entity) in SystemAPI.Query<PoweredBuildingData>().WithNone<PoweredBuildingCleanupTag>().WithEntityAccess()) {
                ecb.AddComponent<PoweredBuildingCleanupTag>(entity);
            }

            bool updateBuildings = false;
            foreach (var (_, entity) in SystemAPI.Query<PoweredBuildingCleanupTag>().WithNone<PoweredBuildingData>().WithEntityAccess()) {
                updateBuildings = true;
                ecb.RemoveComponent<PoweredBuildingCleanupTag>(entity);
            }

            if (updateBuildings) {
                ecb.CreateEntity(updateGridArchetype);
            }
            
            ecb.Playback(state.EntityManager);
        }
    }
}