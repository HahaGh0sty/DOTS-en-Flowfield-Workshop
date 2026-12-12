using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using static Unity.Mathematics.math;
using int2 = Unity.Mathematics.int2;

namespace TerrainGeneration.MultiThreaded {
    [BurstCompile]
    public struct RemoveIslandsJob : IJob {

        public NativeHeightmap Heightmap;
        public TerrainSettings TerrainSettings;
        
        public void Execute() {
            using NativeHashSet<int2> positionsToCheck = new(Heightmap.Size.y * Heightmap.Size.x, Allocator.TempJob);

            for (int y = 0; y < Heightmap.Size.y; y++)
            for (int x = 0; x < Heightmap.Size.x; x++) {
                int2 pos = int2(x, y);
                if (Heightmap[pos] > TerrainSettings.maxWaterHeight) {
                    positionsToCheck.Add(pos);
                }
            }

            RemoveIslands(positionsToCheck);
        }
        
        private void RemoveIslands(NativeHashSet<int2> positions) {
            NativeList<int2> prevIsland = new(512, Allocator.TempJob);
            NativeList<int2> currIsland = new(512, Allocator.TempJob);

            using NativeList<int2> searchStack = new(128, Allocator.TempJob); 
            
            while (TryGetFirst(positions, out int2 startPos)) {
                positions.Remove(startPos);
                searchStack.Clear();
                searchStack.Add(startPos);
                currIsland.Clear();

                while (!searchStack.IsEmpty) {
                    int2 searchPos = searchStack[^1];
                    searchStack.RemoveAt(searchStack.Length-1);
                    currIsland.Add(searchPos);

                    CheckPosition(positions, searchPos + int2(0, -1), searchStack);
                    CheckPosition(positions, searchPos + int2(0, 1), searchStack);
                    CheckPosition(positions, searchPos + int2(-1, 0), searchStack);
                    CheckPosition(positions, searchPos + int2(1, 0), searchStack);
                }

                if (currIsland.Length > prevIsland.Length) {
                    (currIsland, prevIsland) = (prevIsland, currIsland);
                }
                
                ClearIsland(currIsland);
            }

            prevIsland.Dispose();
            currIsland.Dispose();
        }

        private bool TryGetFirst(NativeHashSet<int2> positions, out int2 pos) {
            using NativeHashSet<int2>.Enumerator enumerator = positions.GetEnumerator();
            
            if (enumerator.MoveNext()) {
                pos = enumerator.Current;
                return true;
            }

            pos = int2.zero;
            return false;
        }

        private void CheckPosition(NativeHashSet<int2> positions, int2 searchPos, NativeList<int2> searchStack) {
            if (!positions.Contains(searchPos)) return;
            positions.Remove(searchPos);
            searchStack.Add(searchPos);
        }

        private void ClearIsland(NativeList<int2> positions) {
            foreach (int2 pos in positions) {
                Heightmap[pos] = 0;
            }
        }
    }
}