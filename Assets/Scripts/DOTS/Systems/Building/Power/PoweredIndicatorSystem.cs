using DOTS.Components.Building;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Rendering;
using UnityEngine.Rendering;

namespace DOTS.Systems.Building.Power {
    
    [UpdateInGroup(typeof(PowerUpdatedSystemGroup))]
    public partial struct PoweredIndicatorSystem : ISystem {
        private ComponentLookup<URPMaterialPropertyBaseColor> urpBaseColorLookup;

        [BurstCompile]
        public void OnCreate(ref SystemState state) {
            state.RequireForUpdate<EndSimulationEntityCommandBufferSystem.Singleton>();
            urpBaseColorLookup = state.GetComponentLookup<URPMaterialPropertyBaseColor>();
        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state) { }

        [BurstCompile]
        public void OnUpdate(ref SystemState state) {
            urpBaseColorLookup.Update(ref state);

            var ecbSingleton = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>();
            EntityCommandBuffer ecb = ecbSingleton.CreateCommandBuffer(state.WorldUnmanaged);
            
            state.Dependency = new UpdatePoweredMaterials {
                UrpBaseColorlookup = urpBaseColorLookup,
                ECB = ecb
            }.Schedule(state.Dependency);
        }
    }


    [BurstCompile]
    [WithPresent(typeof(IsPoweredTag))]
    public partial struct UpdatePoweredMaterials : IJobEntity {

        [ReadOnly] public ComponentLookup<URPMaterialPropertyBaseColor> UrpBaseColorlookup;
        public EntityCommandBuffer ECB;
        
        public void Execute(
            in PoweredBuildingMaterialsData materialsData,
            in DynamicBuffer<LinkedEntityGroup> entityGroupBuffer,
            EnabledRefRO<IsPoweredTag> isPoweredTag
        ) {
            float4 colorOverride = isPoweredTag.ValueRO ? materialsData.PoweredMaterialColor : materialsData.UnpoweredMaterialColor;
            
            foreach (LinkedEntityGroup linkedEntityGroup in entityGroupBuffer) {
                if (!UrpBaseColorlookup.HasComponent(linkedEntityGroup.Value)) {
                    continue;
                }

                ECB.SetComponent(linkedEntityGroup.Value, new URPMaterialPropertyBaseColor {
                    Value = colorOverride
                });
            }
        }
    } 
}