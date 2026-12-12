using Buildings.BuildSystem;
using Data;
using DOTS.Components.Building;
using Managers;
using Unity.Entities;
using UnityEngine;



namespace UI.Inventory
{
    [CreateAssetMenu(fileName = "Delete", menuName = "DeleteItem")]
    public class DeleteItem : Item
    {
        
        public override Color HandleColor(Tile tile)
        {
            if (!tile.HasObject) return disabledColor;
            EntityManager mgr = World.DefaultGameObjectInjectionWorld.EntityManager;
            return mgr.HasComponent<UnpickupableTag>(tile.Object) ? disabledColor : Color.red;

        }
    }
}
