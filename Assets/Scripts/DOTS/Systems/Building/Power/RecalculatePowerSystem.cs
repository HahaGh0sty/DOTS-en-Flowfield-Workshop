using DOTS.Components.Building;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;

namespace DOTS.Systems.Building.Power {
    
    [UpdateInGroup(typeof(PowerUpdatedSystemGroup))]
    public partial struct RecalculatePowerSystem : ISystem {

        private ComponentLookup<PowerDrawData> powerDrawLookup;
        private ComponentLookup<PowerGenerationData> powerGenerationLookup;

        [BurstCompile]
        public void OnCreate(ref SystemState state) {
            powerDrawLookup = state.GetComponentLookup<PowerDrawData>();
            powerGenerationLookup = state.GetComponentLookup<PowerGenerationData>();
        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state) { }

        [BurstCompile]
        public void OnUpdate(ref SystemState state) {
            powerDrawLookup.Update(ref state);
            powerGenerationLookup.Update(ref state);
            
            state.Dependency = new RecalculatePowerJob {
                PowerDrawLookup = powerDrawLookup,
                PowerGenerationLookup = powerGenerationLookup
            }.Schedule(state.Dependency);
        }
    }


    [BurstCompile]
    public partial struct RecalculatePowerJob : IJobEntity {

        [ReadOnly] public ComponentLookup<PowerDrawData> PowerDrawLookup;
        [ReadOnly] public ComponentLookup<PowerGenerationData> PowerGenerationLookup;
        
        public void Execute(
            in DynamicBuffer<PowerGridChildBufferData> gridChildBuffer,
            ref PowerGridProviderData gridProviderData
        ) {
            gridProviderData.PowerUsage = 0;
            gridProviderData.PowerGeneration = 0;
            
            foreach (PowerGridChildBufferData gridChild in gridChildBuffer) {
                Entity gridChildEntity = gridChild.ChildEntity;

                if (PowerDrawLookup.TryGetComponent(gridChildEntity, out PowerDrawData powerDraw)) {
                    gridProviderData.PowerUsage += powerDraw.Value;
                }

                if (PowerGenerationLookup.TryGetComponent(gridChildEntity, out PowerGenerationData powerGeneration)) {
                    gridProviderData.PowerGeneration += powerGeneration.Value;
                }
            }
        }
    }
}