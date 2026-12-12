using DOTS.Systems.Building.Turret;
using Unity.Entities;
using Unity.Rendering;
using UnityEngine;

namespace DOTS.Components.Building.Turrets {

    public struct TurretTargetData : IComponentData {
        public Entity TargetEntity;
    }


    public struct EnemyInTurretVisionBufferData : IBufferElementData {
        public Entity Value;
    }


    public struct TurretSphereTargetData : IComponentData {
        public float Radius;
    }
    
    
    public struct RotatingTargetingData : IComponentData {
        public float RotateSpeed;
    }


    [ShootBlocker]
    public struct RotateOutOfRangeBlockerTag : IComponentData, IEnableableComponent {
    }
}