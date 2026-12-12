using System;
using Unity.Collections;
using Unity.Entities;

namespace DOTS.Components {
    public struct SpawnablePrefabManagerTag : IComponentData { }


    public struct SpawnablePrefabBufferData : IBufferElementData {
        public int ReferenceId;
        public Entity Entity;
    }


    public static class SpawnableBufferExtensions {
        public static bool TryGetPrefab(this DynamicBuffer<SpawnablePrefabBufferData> spawnableBuffer, int prefabId, out Entity prefabEntity) {
            foreach (SpawnablePrefabBufferData spawnable in spawnableBuffer) {
                if (spawnable.ReferenceId != prefabId) continue;
                prefabEntity = spawnable.Entity;
                return true;
            }

            prefabEntity = Entity.Null;
            return false;
        }

        public static Entity GetPrefab(this DynamicBuffer<SpawnablePrefabBufferData> spawnableBuffer, int prefabId) {
            foreach (SpawnablePrefabBufferData spawnable in spawnableBuffer) {
                if (spawnable.ReferenceId != prefabId) continue;
                return spawnable.Entity;
            }

            throw new Exception($"Could not find spawnable prefab with id {prefabId}");
        }
    }
}