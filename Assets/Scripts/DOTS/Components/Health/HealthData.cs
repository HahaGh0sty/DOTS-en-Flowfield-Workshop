using Unity.Entities;

namespace DOTS.Components.Health {
    public struct HealthData : IComponentData {
        public int Health;
    }


    public struct DamageBufferData : IBufferElementData {
        public int Value;
    }

    public struct IsDeadTag : IComponentData, IEnableableComponent {
    }
}