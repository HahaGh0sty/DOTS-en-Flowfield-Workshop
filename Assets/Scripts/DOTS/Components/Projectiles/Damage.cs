using Unity.Entities;

namespace DOTS.Components.Projectiles {
    
    public struct ImpactDamageData : IComponentData {
        public int Value;
    }


    public struct DeleteOnImpactTag : IComponentData {
    }
}