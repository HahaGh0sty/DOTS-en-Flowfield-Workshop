using Unity.Entities;
using Unity.Mathematics;

namespace DOTS.Components.Enemy {
    public struct EnemySpawnData : IComponentData {
        public int SpawnableId;
        public float3 SpawnPosition;
        public int SpawnCount;
    }
}