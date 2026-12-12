using DOTS.Components.Projectiles;
using JUtils;
using Unity.Entities;
using UnityEngine;

namespace DOTS.Authoring.Projectiles {
    public class BulletAuthoring : MonoBehaviour {

        [SerializeField] private float speed;
        [SerializeField] private int impactDamage;

        [Header("Despawning")]
        [SerializeField] private bool despawnOnImpact = true;
        [SerializeField] private Optional<float> despawnTimer = new(2);

        private class BulletBaker : Baker<BulletAuthoring> {
            public override void Bake(BulletAuthoring authoring) {
                Entity entity = GetEntity(TransformUsageFlags.Dynamic);
                AddComponent(entity, new BulletProjectile {
                    Speed = authoring.speed,
                });
                
                AddComponent(entity, new ImpactDamageData {
                    Value = authoring.impactDamage
                });

                if (authoring.despawnOnImpact) {
                    AddComponent<DeleteOnImpactTag>(entity);
                }

                if (authoring.despawnTimer.enabled) {
                    AddComponent(entity, new DespawnTimerData {
                        Value = authoring.despawnTimer.value
                    });
                }
            }
        }
    }
}