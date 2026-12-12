using DOTS.Components;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace DOTS.Authoring.Spawnable {
    public class SpawnablePrefabManager : MonoBehaviour {
        [SerializeField] private string resourcesDir = "Spawnable";
        
        
        private class SpawnablePrefabManagerBaker : Baker<SpawnablePrefabManager> {
            public override void Bake(SpawnablePrefabManager authoring) {
                SpawnablePrefab[] prefabs = Resources.LoadAll<SpawnablePrefab>(authoring.resourcesDir);
                
                Entity entity = GetEntity(TransformUsageFlags.None);
                AddComponent<SpawnablePrefabManagerTag>(entity);
                DynamicBuffer<SpawnablePrefabBufferData> spawnablePrefabBuffer = AddBuffer<SpawnablePrefabBufferData>(entity);
                
                foreach (SpawnablePrefab spawnablePrefab in prefabs) {
                    Entity e = GetEntity(spawnablePrefab, spawnablePrefab.TransformUsageFlags);
                    spawnablePrefabBuffer.Add(new SpawnablePrefabBufferData {
                        ReferenceId = spawnablePrefab.SpawnId,
                        Entity = e
                    });
                }
            }
        }
    }
}