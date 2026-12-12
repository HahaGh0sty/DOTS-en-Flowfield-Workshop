using TerrainGeneration.Settings;
using UnityEngine;

namespace TerrainGeneration {
    
    public interface IGeneratorApi {
        public string generatorName { get; }
        public void GenerateTerrainPart(NativeHeightmap heightmap, TerrainSettings terrainSettings, int seed);
        public Mesh GenerateMesh(NativeHeightmap heightmap, NativeColoringSettings coloringSettings, TerrainSettings terrainSettings);
    }


    [System.Serializable]
    public struct TerrainSettings {
        public Color grassColor;
        public Color beachColor;
        public float maxWaterHeight;
        public float maxBeachHeight;
        public float randomColorOffset;
    }
}