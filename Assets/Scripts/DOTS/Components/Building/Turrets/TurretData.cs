using Unity.Entities;
using UnityEngine;

namespace DOTS.Components.Building.Turrets {
    public struct TurretData : IComponentData {
        public BarrelSelectorType BarrelSelectorType;
        public float ReloadSpeed;
        public Entity Projectile;
    }


    public struct TurretBarrelBufferData : IBufferElementData {
        public Entity Anchor;
    }
    

    public struct ShootBlockBufferData : IBufferElementData {
        public int BlockerId;
    }
    

    public struct TurretShootData : IComponentData {
        public float NextShot;
        public int lastBarrelShot;
    }


    public enum BarrelSelectorType {
        Sequential,
        All
    }
}