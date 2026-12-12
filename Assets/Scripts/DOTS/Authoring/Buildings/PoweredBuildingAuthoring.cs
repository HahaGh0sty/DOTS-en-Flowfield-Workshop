using System;
using DOTS.Components.Building;
using JUtils;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Rendering;
using UnityEngine;
using static Unity.Mathematics.math;

namespace DOTS.Authoring {
    public class PoweredBuildingAuthoring : MonoBehaviour {

        [Header("Usage")]
        [SerializeField] private Optional<int> powerDraw;
        [SerializeField] private Optional<int> powerGeneration;

        [Header("Connectors")]
        [SerializeField] private bool northConnector = true;
        [SerializeField] private bool eastConnector = true;
        [SerializeField] private bool southConnector = true;
        [SerializeField] private bool westConnector = true;

        [Header("Special")]
        [SerializeField] private bool canTransferPower;
        [SerializeField] private bool isGridProvider;

        [Header("Materials")]
        [SerializeField] private bool updateMaterials = true;
        [ShowWhen(nameof(updateMaterials), true)]
        [SerializeField] private Color poweredMaterialColor;
        [ShowWhen(nameof(updateMaterials), true)]
        [SerializeField] private Color unpoweredMaterialColor;
        
        
        private class PoweredBuildingBaker : Baker<PoweredBuildingAuthoring> {
            public override void Bake(PoweredBuildingAuthoring authoring) {

                Entity entity = GetEntity(TransformUsageFlags.WorldSpace);
                
                AddComponent(entity, new PoweredBuildingData());
                AddComponent(entity, new IsPoweredTag());
                SetComponentEnabled<IsPoweredTag>(entity, false);

                if (authoring.powerDraw.enabled) {
                    AddComponent(entity, new PowerDrawData { Value = authoring.powerDraw.value });
                }

                if (authoring.powerGeneration.enabled) {
                    AddComponent(entity, new PowerGenerationData { Value = authoring.powerGeneration.value });
                }

                if (authoring.isGridProvider) {
                    AddComponent(entity, new PowerGridProviderData());
                    AddBuffer<PowerGridChildBufferData>(entity);
                }

                if (authoring.updateMaterials) {
                    AddComponent(entity, new PoweredBuildingMaterialsData {
                        PoweredMaterialColor = ConvertColor(authoring.poweredMaterialColor),
                        UnpoweredMaterialColor = ConvertColor(authoring.unpoweredMaterialColor)
                    });
                }
                
                DynamicBuffer<PoweredBuildingConnectorBufferData> connectorBuffer = AddBuffer<PoweredBuildingConnectorBufferData>(entity);
                
                if (authoring.northConnector) {
                    connectorBuffer.Add(new PoweredBuildingConnectorBufferData { Direction = int2(0, 1), CanTransferPower = authoring.canTransferPower});
                }

                if (authoring.eastConnector) {
                    connectorBuffer.Add(new PoweredBuildingConnectorBufferData { Direction = int2(1, 0), CanTransferPower = authoring.canTransferPower});
                }

                if (authoring.southConnector) {
                    connectorBuffer.Add(new PoweredBuildingConnectorBufferData { Direction = int2(0, -1), CanTransferPower = authoring.canTransferPower});
                }

                if (authoring.westConnector) {
                    connectorBuffer.Add(new PoweredBuildingConnectorBufferData { Direction = int2(-1, 0), CanTransferPower = authoring.canTransferPower});
                }
            }
            
            private float4 ConvertColor(Color color) {
                return float4(color.r, color.g, color.b, color.a);
            }
        }
    }
}