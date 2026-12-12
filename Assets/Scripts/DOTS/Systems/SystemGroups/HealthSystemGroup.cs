using Unity.Entities;

namespace DOTS.Systems.Building.Power {
    
    [WorldSystemFilter(WorldSystemFilterFlags.Default | WorldSystemFilterFlags.Editor | WorldSystemFilterFlags.ThinClientSimulation)]
    public partial class HealthSystemGroup : ComponentSystemGroup {
    }


    // [UpdateInGroup(typeof(HealthSystemGroup), OrderFirst = true)]
    // [WorldSystemFilter(WorldSystemFilterFlags.Default | WorldSystemFilterFlags.Editor | WorldSystemFilterFlags.ThinClientSimulation)]
    // public partial class StartOfHealthSystemGroupEntityCommandBufferSystem : EntityCommandBufferSystem {
    // }
}