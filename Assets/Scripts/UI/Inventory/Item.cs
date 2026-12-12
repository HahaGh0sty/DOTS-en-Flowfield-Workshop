using Buildings.BuildSystem;
using DOTS.Authoring.Spawnable;
using DOTS.Components.Building;
using UnityEngine;



namespace Data
{
    [CreateAssetMenu(fileName = "Item", menuName = "Item", order = 0)]
    public class Item : ScriptableObject
    {
        public static readonly Color activeColor = new (1f, 1f, 1f, 1f);
        public static readonly Color disabledColor = new (.5f, .5f, .5f, .1f);

        
        public Texture2D icon;
        public string itemName;
        public bool canBuildOnCrystal;
        public SpawnablePrefab itemPrefab;


        public virtual Color HandleColor(Tile tile) {
            if (tile.HasObject) return disabledColor;

            if (canBuildOnCrystal) {
                return tile.HasCrystal
                    ? activeColor
                    : disabledColor;
            }
            
            return tile.HasCrystal
                ? disabledColor
                : activeColor;
        }
    }
}
