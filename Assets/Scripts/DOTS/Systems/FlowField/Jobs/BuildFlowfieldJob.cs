using DOTS.Components.Flowfield;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using static Unity.Mathematics.math;
using float2 = Unity.Mathematics.float2;

namespace DOTS.Systems.FlowField.Jobs {
    [BurstCompile]
    public struct BuildFlowfieldJob : IJobParallelFor {

        [NativeDisableContainerSafetyRestriction]
        public DynamicBuffer<FlowFieldCell> CellsBuffer;
        
        public int Width;
        public int Height;
        
        public void Execute(int index) {
            
            int2 current = new (index % Width, (int)floor((float)index / Width));
            FlowFieldCell currentCell = CellsBuffer[index];

            ushort bestCost = currentCell.IntegrationCost;
            float2 bestDir = float2.zero;
            
            GetCost(ref bestCost, ref bestDir, current, int2(1, 0));
            GetCost(ref bestCost, ref bestDir, current, int2(-1, 0));
            GetCost(ref bestCost, ref bestDir, current, int2(0, 1));
            GetCost(ref bestCost, ref bestDir, current, int2(0, -1));
            GetCost(ref bestCost, ref bestDir, current, int2(1, 1));
            GetCost(ref bestCost, ref bestDir, current, int2(-1, 1));
            GetCost(ref bestCost, ref bestDir, current, int2(1, -1));
            GetCost(ref bestCost, ref bestDir, current, int2(-1, -1));

            currentCell.Direction = bestDir;
            CellsBuffer[index] = currentCell;
        }

        private void GetCost(ref ushort bestCost, ref float2 bestDir, int2 current, int2 direction) {
            int2 neighbor = current + direction;

            if (!IsInsideGrid(neighbor, Width, Height)) return;

            int neighborIndex = GetIndex(neighbor, Width);
            FlowFieldCell neighborCell = CellsBuffer[neighborIndex];

            if (neighborCell.IntegrationCost < bestCost) {
                bestCost = neighborCell.IntegrationCost;
                bestDir = normalize(neighbor - current);
            }
        }

        private int GetIndex(int2 pos, int width) {
            return pos.x + pos.y * width;
        }

        private bool IsInsideGrid(
            int2 pos,
            int width,
            int height
        ) {
            return pos.x >= 0 &&
                pos.x < width &&
                pos.y >= 0 &&
                pos.y < height;
        }
    }
}