using DOTS.Components.Flowfield;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using static Unity.Mathematics.math;

namespace DOTS.Systems.FlowField.Jobs {
    [BurstCompile]
    public struct BuildCostFieldJob : IJob {

        [NativeDisableContainerSafetyRestriction]
        public DynamicBuffer<FlowFieldCell> CellsBuffer;
        
        public int2 TargetPosition;
        public int Width;
        public int Height;

        public void Execute() {
            if (!IsInsideGrid(TargetPosition, Width, Height))
                return;

            int targetIndex = GetIndex(TargetPosition, Width);

            FlowFieldCell target =
                CellsBuffer[targetIndex];

            target.IntegrationCost = 0;

            CellsBuffer[targetIndex] = target;

            NativeList<int2> cellsToCheck = new(CellsBuffer.Length, Allocator.TempJob);
            cellsToCheck.Add(TargetPosition);

            int index = 0;

            while (index < cellsToCheck.Length)
            {
                int2 current = cellsToCheck[index];
                index++;

                int currentIndex = GetIndex(current, Width);
                FlowFieldCell currentCell = CellsBuffer[currentIndex];
                
                CheckCell(ref cellsToCheck, currentCell, current, int2(1, 0));
                CheckCell(ref cellsToCheck, currentCell, current, int2(-1, 0));
                CheckCell(ref cellsToCheck, currentCell, current, int2(0, 1));
                CheckCell(ref cellsToCheck, currentCell, current, int2(0, -1));
                CheckCell(ref cellsToCheck, currentCell, current, int2(1, 1));
                CheckCell(ref cellsToCheck, currentCell, current, int2(-1, 1));
                CheckCell(ref cellsToCheck, currentCell, current, int2(1, -1));
                CheckCell(ref cellsToCheck, currentCell, current, int2(-1, -1));
            }

            cellsToCheck.Dispose();
        }

        private void CheckCell(ref NativeList<int2> cellsToCheck, FlowFieldCell currentCell, int2 current, int2 offset) {
            int2 neighbor = current + offset;
            if (!IsInsideGrid(neighbor, Width, Height)) return;

            int neighborIndex = GetIndex(neighbor, Width);
            FlowFieldCell neighborCell = CellsBuffer[neighborIndex];

            if (neighborCell.IsObstacle) return;

            bool diagonal = abs(offset.x) + abs(offset.y) == 2;
            ushort moveCost = (ushort)(diagonal ? 14 : 10);

            ushort newCost = (ushort)(currentCell.IntegrationCost + moveCost + neighborCell.Cost);

            if (newCost >= neighborCell.IntegrationCost) return;
            neighborCell.IntegrationCost = newCost;
            
            CellsBuffer[neighborIndex] = neighborCell;

            cellsToCheck.Add(neighbor);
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