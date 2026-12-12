using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using DOTS.Components.Enemy;
using DOTS.Components.Flowfield;

namespace DOTS.Systems.Enemy
{
    [BurstCompile]
    [UpdateInGroup(typeof(FixedStepSimulationSystemGroup))]
    public partial struct EnemyMoveSystem : ISystem
    {
        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            foreach (var (gridData, cells)
                     in SystemAPI.Query<
                         RefRO<FlowFieldGridData>,
                         DynamicBuffer<FlowFieldCell>>())
            {
                var moveJob = new EnemyMoveJob
                {
                    DeltaTime = SystemAPI.Time.DeltaTime,

                    Width = gridData.ValueRO.Width,
                    Height = gridData.ValueRO.Height,

                    CellSize = gridData.ValueRO.CellSize,
                    Origin = gridData.ValueRO.Origin,

                    Cells = cells.AsNativeArray()
                };

                state.Dependency =
                    moveJob.ScheduleParallel(state.Dependency);

                break;
            }
        }
    }

    [BurstCompile]
    public partial struct EnemyMoveJob : IJobEntity
    {
        public float DeltaTime;

        public int Width;
        public int Height;

        public float CellSize;
        public float3 Origin;

        [ReadOnly]
        public NativeArray<FlowFieldCell> Cells;

        public void Execute(
            ref LocalTransform transform,
            in EnemyMoveData moveData)
        {
            float3 pos = transform.Position;

            int2 cell = WorldToGrid(
                pos,
                CellSize,
                Origin);

            if (!IsInsideGrid(cell, Width, Height))
                return;

            int index = GetIndex(
                cell,
                Width);

            float2 dir2D =
                Cells[index].Direction;

            float3 moveDir =
                new float3(
                    dir2D.x,
                    0f,
                    dir2D.y);

            transform.Position +=
                moveDir *
                moveData.Speed *
                DeltaTime;
        }

        private static int GetIndex(
            int2 pos,
            int width)
        {
            return pos.x + pos.y * width;
        }

        private static bool IsInsideGrid(
            int2 pos,
            int width,
            int height)
        {
            return pos.x >= 0 &&
                   pos.x < width &&
                   pos.y >= 0 &&
                   pos.y < height;
        }

        private static int2 WorldToGrid(
            float3 world,
            float cellSize,
            float3 origin)
        {
            float3 local =
                world - origin;

            return new int2(
                (int)math.floor(local.x / cellSize),
                (int)math.floor(local.z / cellSize)
            );
        }
    }
}