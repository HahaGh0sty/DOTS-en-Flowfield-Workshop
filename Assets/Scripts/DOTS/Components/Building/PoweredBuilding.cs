using Unity.Entities;
using Unity.Mathematics;
using UnityEngine.Rendering;

namespace DOTS.Components.Building {
    public struct UpdatePowerGridSignal : IComponentData {
    }
    
    
    public struct PoweredBuildingData : IComponentData {
        public Entity PowerGridEntity;
    }


    public struct IsPoweredTag : IComponentData, IEnableableComponent {
    }


    public struct PoweredBuildingMaterialsData : IComponentData {
        public float4 PoweredMaterialColor;
        public float4 UnpoweredMaterialColor;
    }


    public struct PoweredBuildingCleanupTag : ICleanupComponentData {
    }


    public struct PowerGridProviderData : IComponentData {
        public int PowerGeneration;
        public int PowerUsage;
        public int PowerBalance => PowerGeneration - PowerUsage;
    }


    public struct PowerGridChildBufferData : IBufferElementData {
        public int2 TilePosition;
        public Entity ChildEntity;
    }


    public struct PowerDrawData : IComponentData {
        public int Value;
    }


    public struct PowerGenerationData : IComponentData {
        public int Value;
    }
    
    
    [InternalBufferCapacity(4)]
    public struct PoweredBuildingConnectorBufferData : IBufferElementData {
        public int2 Direction;
        public bool CanTransferPower;
    }
}