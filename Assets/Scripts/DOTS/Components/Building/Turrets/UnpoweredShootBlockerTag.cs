using DOTS.Systems.Building.Turret;
using Unity.Entities;

namespace DOTS.Components.Building.Turrets {
    
    [ShootBlocker]
    public struct UnpoweredShootBlockerTag : IComponentData, IEnableableComponent {
    }
}