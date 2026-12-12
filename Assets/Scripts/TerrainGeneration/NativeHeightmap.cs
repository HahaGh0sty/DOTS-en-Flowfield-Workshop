using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace TerrainGeneration {
    public struct NativeHeightmap : INativeDisposable {
        // Does not get used for indexing, only defines the position this part is assigned to
        public readonly int2 Size;
        public NativeArray<float> Points;

        public float this[int2 pos] {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => this[pos.y, pos.x];
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set => this[pos.y, pos.x] = value;
        }

        public float this[int y, int x] {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Points[y * Size.x + x];
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set => Points[y * Size.x + x] = value;
        }

        public NativeHeightmap(int2 size, Allocator allocator) {
            Points = new NativeArray<float>(size.y * size.x, allocator);
            Size = size;
        }

        public void Dispose() {
            Points.Dispose();
        }

        public JobHandle Dispose(JobHandle inputDeps) {
            return Points.Dispose(inputDeps);
        }
    }
}