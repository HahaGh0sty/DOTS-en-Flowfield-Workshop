using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using static Unity.Mathematics.math;
using int2 = Unity.Mathematics.int2;

namespace TerrainGeneration
{
    public static class TerrainGenerator
    {
        public static float[,] GenerateIslandHeightmap(
            int2 size,
            float scale,
            float seed)
        {

            float[,] falloffMap = GenerateFalloffMap2(size);
            float[,] terrain = new float[size.y, size.x];
            
            for (int y = 0; y < size.y; y++) {
                float yPos = y * scale + seed;
                
                for (int x = 0; x < size.x; x++) {
                    float xPos = x * scale + seed;
                    
                    terrain[y, x] = Mathf.Clamp01(Mathf.PerlinNoise(xPos, yPos) - falloffMap[y, x]);
                }
            }

            return terrain;
        }


        
        /// <summary>
        /// My own falloff map generator.
        /// </summary>
        public static float[,] GenerateFalloffMap2(int2 size)
        {
            float[,] falloffMap = new float[size.y, size.x];
            
            const float max = .5f;
            float inverseMulti = 1/(min(size.y, size.x) * max * 2);
            
            for(int y = 0; y < size.y; y++) {
                float yv = y * inverseMulti - max;
                float yy = yv * yv * 3;
                
                for(int x = 0; x < size.x; x++) {
                    float xv = x * inverseMulti - max;
                    float xx = xv * xv * 3;

                    falloffMap[y, x] = xx + yy - 0.4f; //Mathf.Clamp01(xx + yy);
                }
            }

            return falloffMap;
        }


        /// <summary>
        /// Deletes all unconnected islands.
        /// </summary>
        /// <param name="map">The current map</param>
        /// <param name="minHeight">The minimal height</param>
        /// <returns></returns>
        public static float[,] DeleteUnconnected(float[,] map, float minHeight)
        {
            int width  = map.GetLength(1);
            int height = map.GetLength(0);

            float[,] clonedMap = map.Clone() as float[,];
            float[,] newMap = new float [width, height];
            

            void Check(int x, int y)
            {
                if (y < 0 || y > height - 1 || x < 0 || x > width - 1) return;
                if (clonedMap[y, x] < 0) return;

                if (clonedMap[y, x] > minHeight) {
                    newMap[y, x] = clonedMap[y, x];
                    clonedMap[y, x] = -1f;
                    Validate(x, y);
                }
                
                else clonedMap[y, x] = -1f;
            }

            void Validate(int x, int y)
            {
                Check(x + 1, y);
                Check(x - 1, y);
                Check(x, y + 1);
                Check(x, y - 1);
            }
            
            Validate(width/2, height/2);
            return newMap;
        }
        

        /// <summary>
        /// https://github.com/IndividualKex/ProceduralGrid/blob/81cadf6809cab74b0328f20d95a1bb54cf9b4875/Grid_part1.cs#L21
        /// </summary>
        public static float[,] GenerateFalloffMap(float size)
        {
            float[,] falloffMap = new float[(int)size, (int)size];
            for(int y = 0; y < size; y++) {
                for(int x = 0; x < size; x++) {
                    float xv = x / size * 2 - 1;
                    float yv = y / size * 2 - 1;
                    float v = Mathf.Max(Mathf.Abs(xv), Mathf.Abs(yv));
                    falloffMap[x, y] = Mathf.Pow(v, 3f) / (Mathf.Pow(v, 3f) + Mathf.Pow(2.2f - 2.2f * v, 3f));
                }
            }

            return falloffMap;
        }
        
        
        public static float[,] RemoveIslands(float[,] map, float minHeight) {
            List<int2> biggestIsland = new();
            List<int2> currIsland = new();
            List<int2> searchStack = new();

            int width = map.GetLength(1);
            int height = map.GetLength(0);

            HashSet<int2> positions = new();

            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++) {
                if (map[y, x] > minHeight) {
                    positions.Add(int2(x, y));
                }
            }

            while (TryGetFirst(positions, out int2 startPos)) {
                positions.Remove(startPos);
                searchStack.Clear();
                searchStack.Add(startPos);
                currIsland.Clear();

                while (searchStack.Count > 0) {
                    int2 searchPos = searchStack[^1];
                    searchStack.RemoveAt(searchStack.Count-1);
                    currIsland.Add(searchPos);

                    CheckPosition(positions, searchPos + int2(0, -1), searchStack);
                    CheckPosition(positions, searchPos + int2(0, 1), searchStack);
                    CheckPosition(positions, searchPos + int2(-1, 0), searchStack);
                    CheckPosition(positions, searchPos + int2(1, 0), searchStack);
                }

                if (currIsland.Count > biggestIsland.Count) {
                    (currIsland, biggestIsland) = (biggestIsland, currIsland);
                }
            }

            float[,] newMap = new float[height, width];
            foreach (int2 pos in biggestIsland) {
                newMap[pos.y, pos.x] = map[pos.y, pos.x];
            }

            return newMap;
        }

        private static bool TryGetFirst(HashSet<int2> positions, out int2 pos) {
            HashSet<int2>.Enumerator enumerator = positions.GetEnumerator();
            
            if (enumerator.MoveNext()) {
                pos = enumerator.Current;
                return true;
            }

            pos = int2.zero;
            return false;
        }

        private static void CheckPosition(HashSet<int2> positions, int2 searchPos, List<int2> searchStack) {
            if (!positions.Contains(searchPos)) return;
            positions.Remove(searchPos);
            searchStack.Add(searchPos);
        }
    }
}
