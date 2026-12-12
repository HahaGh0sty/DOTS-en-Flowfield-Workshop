using DOTS.Components.Building;
using DOTS.Components.Enemy;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using static Unity.Mathematics.math;

namespace DOTS.Systems.Enemies {
    
    [UpdateInGroup(typeof(FixedStepSimulationSystemGroup))]
    public partial struct SnapEnemiesToGridSystem : ISystem {
        [BurstCompile]
        public void OnCreate(ref SystemState state) {
            state.RequireForUpdate<TileGrid>();
        }
        
        [BurstCompile]
        public void OnDestroy(ref SystemState state) {}

        [BurstCompile]
        public void OnUpdate(ref SystemState state) {
            TileGrid tileGrid = SystemAPI.GetSingleton<TileGrid>();
            
            state.Dependency = new SnapEnemiesToGridJob {
                TileGrid = tileGrid
            }.Schedule(state.Dependency);
        }
    }
    
    [WithAll(typeof(EnemyTag))]
    [BurstCompile]
    public partial struct SnapEnemiesToGridJob : IJobEntity {

        [ReadOnly]
        public TileGrid TileGrid;
        
        public void Execute(
            ref LocalTransform localTransform
        ) {
            float3 enemyPos = localTransform.Position;
            int2 tilePos = TileGrid.GetTilePosition(enemyPos);
            if (TileGrid.TryGetTile(tilePos, out Tile currentTile)) {
                localTransform.Position.y = min(localTransform.Position.y, currentTile.WorldPosition.y - .3f);
                return;
            }

            int2 closestTile = TileGrid.GetClosestTile(enemyPos);
            float3 closestWorldPos = TileGrid[closestTile].Value.WorldPosition;

            float3 clampedPos = float3(
                clamp(enemyPos.x, closestWorldPos.x - .4f, closestWorldPos.x + .4f),
                enemyPos.y,
                clamp(enemyPos.z, closestWorldPos.z - .4f, closestWorldPos.z + .4f)
            );

            localTransform.Position = clampedPos;
        }
    }
}