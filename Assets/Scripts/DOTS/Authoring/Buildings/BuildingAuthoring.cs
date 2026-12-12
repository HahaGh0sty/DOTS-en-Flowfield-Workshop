using DOTS.Components.Building;
using Unity.Entities;
using UnityEngine;

namespace DOTS.Authoring.Buildings {
    
    public class BuildingAuthoring : MonoBehaviour {

        [SerializeField] private bool canPickup = true;

        private class BuildingBaker : Baker<BuildingAuthoring> {
            public override void Bake(BuildingAuthoring authoring) {
                Entity entity = GetEntity(TransformUsageFlags.Dynamic);
                
                AddComponent<BuildingTag>(entity);
                
                if (!authoring.canPickup) {
                    AddComponent<UnpickupableTag>(entity);
                }
            }
        }
    }
}