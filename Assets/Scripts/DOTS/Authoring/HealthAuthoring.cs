using DOTS.Components.Health;
using JUtils;
using Unity.Entities;
using UnityEngine;

namespace DOTS.Authoring {
    public class HealthAuthoring : MonoBehaviour {
        [SerializeField] private int health;
        
        [SerializeField] private bool deleteSelfOnDeath = true;
        [SerializeField] private Optional<GameObject> deleteEntityOnDeath;
        
        private class HealthBaker : Baker<HealthAuthoring> {
            public override void Bake(HealthAuthoring authoring) {
                Entity entity = GetEntity(TransformUsageFlags.None);
                
                AddComponent(entity, new HealthData {
                    Health = authoring.health
                });
                
                AddComponent<IsDeadTag>(entity);
                SetComponentEnabled<IsDeadTag>(entity, false);
                
                AddBuffer<DamageBufferData>(entity);

                if (authoring.deleteSelfOnDeath) {
                    AddComponent<DestroySelfOnDeathTag>(entity);
                }

                if (authoring.deleteEntityOnDeath.enabled) {
                    AddComponent(entity, new DestroyEntityOnDeathData {
                        Entity = GetEntity(authoring.deleteEntityOnDeath, TransformUsageFlags.None)
                    });
                }
            }
        }
    }
}