using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace TerrainGeneration
{
    public struct MapTerrain : INativeDisposable {
        public NativeArray<TerrainType> Points;
        public int2 Size;

        public bool IsCreated => Points.IsCreated;
        
        public MapTerrain(int2 size, Allocator allocator) {
            Points = new NativeArray<TerrainType>(size.y * size.x, allocator);
            Size = size;
        }

        public TerrainType this[int y, int x] {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Points[Size.x * y + x];
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set => Points[Size.x * y + x] = value;
        }

        public TerrainType this[int2 pos] {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => this[pos.y, pos.x];
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set => this[pos.y, pos.x] = value;
        }

        public void Dispose() {
            Points.Dispose();
        }

        public JobHandle Dispose(JobHandle inputDeps) {
            return Points.Dispose(inputDeps);
        }
    }
    
    
    public enum TerrainType
    {
        Water,
        Beach,
        Grass,
        ContaminatedGrass
    }
}
