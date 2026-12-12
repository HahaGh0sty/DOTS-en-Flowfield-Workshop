using DOTS.Components.Building;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine.Scripting;

namespace DOTS.Systems.Building.Power {

    [UpdateAfter(typeof(TransformSystemGroup))]
    [WorldSystemFilter(WorldSystemFilterFlags.Default | WorldSystemFilterFlags.Editor | WorldSystemFilterFlags.ThinClientSimulation)]
    public partial class PowerUpdatedSystemGroup : ComponentSystemGroup {
        protected override void OnCreate() {
            base.OnCreate();
            RequireForUpdate<UpdatePowerGridSignal>();
        }

        protected override void OnUpdate() {
            base.OnUpdate();
            
            using EntityCommandBuffer ecb = new(Allocator.Temp);
            foreach (var (_, entity) in SystemAPI.Query<UpdatePowerGridSignal>().WithEntityAccess()) {
                ecb.DestroyEntity(entity);
            }
            
            ecb.Playback(EntityManager);
        }
    }
}