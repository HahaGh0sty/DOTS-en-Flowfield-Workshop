using DOTS.Components.Enemy;
using DOTS.Systems.Building.Power;
using Unity.Collections;
using Unity.Entities;

namespace DOTS.Systems.Enemies {
    
    [UpdateInGroup(typeof(HealthSystemGroup))]
    public partial class ConcludeWaveSystem : SystemBase {

        private EntityQuery enemyExistsQuery;

        protected override void OnCreate() {
            base.OnCreate();
            enemyExistsQuery = new EntityQueryBuilder(Allocator.Temp)
               .WithAll<EnemyTag>()
               .Build(this);
        }

        protected override void OnUpdate() {
            using EntityCommandBuffer ecb = new(Allocator.Temp);

            bool didCleanup = false;
            
            foreach (var (_, entity) in SystemAPI.Query<EnemyTag>().WithNone<EnemyCleanupTag>().WithEntityAccess()) {
                ecb.AddComponent<EnemyCleanupTag>(entity);
            }
            
            foreach (var (_, entity) in SystemAPI.Query<EnemyCleanupTag>().WithNone<EnemyTag>().WithEntityAccess()) {
                ecb.RemoveComponent<EnemyCleanupTag>(entity);
                didCleanup = true;
            }
            
            ecb.Playback(EntityManager);
            
            if (!didCleanup) { return; }
            if (!enemyExistsQuery.IsEmpty) { return; }
            
            EventBus.instance.OnEnemyWaveConcluded?.Invoke();
        }
    }
}