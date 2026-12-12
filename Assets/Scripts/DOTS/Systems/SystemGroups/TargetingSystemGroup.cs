using Unity.Entities;
using Unity.Transforms;

namespace DOTS.Systems.Building.Power {
    
    [WorldSystemFilter(WorldSystemFilterFlags.Default | WorldSystemFilterFlags.Editor | WorldSystemFilterFlags.ThinClientSimulation)]
    [UpdateAfter(typeof(TransformSystemGroup))]
    public partial class TargetingSystemGroup : ComponentSystemGroup {
    }
}