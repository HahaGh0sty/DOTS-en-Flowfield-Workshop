using Unity.Entities;

namespace DOTS.Components.Health {
    public struct DestroySelfOnDeathTag : IComponentData { }


    public struct DestroyEntityOnDeathData : IComponentData, IEnableableComponent {
        public Entity Entity;
    }
}