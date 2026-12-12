using TerrainGeneration.Settings;
using UnityEngine;

namespace TerrainGeneration.Old {
    public class OldMeshGenerator : MonoBehaviour, IGeneratorApi {
        
        public string generatorName => "Old Generator";
        
        public void GenerateTerrainPart(NativeHeightmap heightmap, TerrainSettings terrainSettings, int seed) {
            float[,] cells = TerrainGenerator.GenerateIslandHeightmap(
                heightmap.Size,
                0.1f,
                seed
            );

            
            cells = TerrainGenerator.RemoveIslands(cells, terrainSettings.maxWaterHeight);
            // I know it makes it slower, but we already allocate so much data with the old one its fine
            for (int y = 0; y < heightmap.Size.y; y++)
            for (int x = 0; x < heightmap.Size.x; x++) {
                heightmap[y, x] = cells[y, x];
            }
        }
        
        public Mesh GenerateMesh(NativeHeightmap part, NativeColoringSettings coloringSettings, TerrainSettings terrainSettings) {
            float[,] cells = new float[part.Size.y, part.Size.x];
            for (int y = 0; y < part.Size.y; y++)
            for (int x = 0; x < part.Size.x; x++) {
                cells[y, x] = part[y, x];
            }

            Mesh mesh = MeshGenerator.GenerateMesh(cells, 0.35f);
            return mesh;
        }
    }
}