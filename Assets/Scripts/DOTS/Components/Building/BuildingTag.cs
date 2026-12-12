using Data;
using Unity.Entities;

namespace DOTS.Components.Building {
    public struct UnpickupableTag : IComponentData { }
    
    
    public struct BuildingTag : IComponentData {
    }


    public class BuildingItemData : IComponentData {
        public Item Item;
    }
}