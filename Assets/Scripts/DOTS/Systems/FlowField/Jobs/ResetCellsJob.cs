using DOTS.Components.Flowfield;
using Unity.Burst;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;

namespace DOTS.Systems.FlowField.Jobs {
    [BurstCompile]
    public struct ResetCellsJob : IJobParallelFor {
        
        [NativeDisableContainerSafetyRestriction]
        public DynamicBuffer<FlowFieldCell> Cells;

        public void Execute(int index) {
            FlowFieldCell cell = Cells[index];
            cell.IntegrationCost = ushort.MaxValue;
            cell.Direction = float2.zero;
            Cells[index] = cell;
        }
    }
}