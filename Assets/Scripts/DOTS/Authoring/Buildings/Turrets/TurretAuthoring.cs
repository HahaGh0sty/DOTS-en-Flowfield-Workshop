using DOTS.Components.Building;
using DOTS.Components.Building.Turrets;
using Unity.Entities;
using UnityEngine;

namespace DOTS.Authoring.Buildings.Turrets {
    public class TurretAuthoring : MonoBehaviour {

        [SerializeField] private bool mustBePowered = true;
        [SerializeField] private GameObject projectile;
        [SerializeField] private float reloadSpeed;
        [SerializeField] private BarrelSelectorType barrelSelector = BarrelSelectorType.Sequential;
        [SerializeField] private GameObject[] barrels;
        
        
        private class TurretAuthoringBaker : Baker<TurretAuthoring> {
            public override void Bake(TurretAuthoring authoring) {

                Entity entity = GetEntity(TransformUsageFlags.None);
                
                AddComponent(entity, new TurretData {
                    Projectile = GetEntity(authoring.projectile, TransformUsageFlags.Dynamic),
                    ReloadSpeed = authoring.reloadSpeed,
                    BarrelSelectorType = authoring.barrelSelector
                });
                
                AddComponent(entity, new TurretShootData());

                DynamicBuffer<TurretBarrelBufferData> barrelBuffer = AddBuffer<TurretBarrelBufferData>(entity);
                foreach (GameObject barrel in authoring.barrels) {
                    barrelBuffer.Add(new TurretBarrelBufferData {
                        Anchor = GetEntity(barrel, TransformUsageFlags.Dynamic)
                    });
                }

                if (authoring.mustBePowered) {
                    AddComponent<IsPoweredTag>(entity);
                    AddComponent<UnpoweredShootBlockerTag>(entity);
                }
            }
        }
    }
}