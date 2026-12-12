using Unity.Entities;

namespace DOTS.Components.Enemy {

    public struct EnemySphereVisionData : IComponentData {
        public float Radius;
    }
        
    
    public struct CurrentEnemyTargetData : IComponentData {
        public Entity Value;
    }


    public struct EnemyTargetsBufferData : IBufferElementData {
        public Entity Value;
    }
    
}