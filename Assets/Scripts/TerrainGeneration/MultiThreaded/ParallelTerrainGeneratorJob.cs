using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using static Unity.Mathematics.math;
using int2 = Unity.Mathematics.int2;

namespace TerrainGeneration.MultiThreaded {
    [BurstCompile]
    public struct ParallelTerrainGeneratorJob : IJobParallelFor {
        private const float max = 0.5f;
        
        public int Seed;
        public NativeHeightmap Heightmap;

        public float inverseMulti;

        public void Execute(int index) {
            int y = (int)floor((float)index / Heightmap.Size.x);
            int x = index % Heightmap.Size.x;
            SamplePosition(int2(x, y));
        }

        private void SamplePosition(int2 position) {
            float2 samplePos = float2(position.x * 0.1f + Seed, position.y * 0.1f + Seed);
            float v = (noise.cnoise(samplePos) + 1) / 2f;

            float yv = position.y * inverseMulti - max;
            float yy = yv * yv * 3;
            float xv = position.x * inverseMulti - max;
            float xx = xv * xv * 3;
            v -= xx + yy - 0.4f;

            v = clamp(v, 0, 1);
            Heightmap[position] = v;
        }
    }
}