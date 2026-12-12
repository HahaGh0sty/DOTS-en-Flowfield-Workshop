using TerrainGeneration.Burst;
using TerrainGeneration.Settings;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;
using static Unity.Mathematics.math;

namespace TerrainGeneration.MultiThreaded {
    public class MultiThreadedBurstGenerator : MonoBehaviour, IGeneratorApi {
        [SerializeField] private int terrainGeneratorBatchSize = 64;
        
        private const float max = 0.5f;
        public string generatorName => "MultiThreaded Burst API";
        
        public void GenerateTerrainPart(NativeHeightmap heightmap, TerrainSettings terrainSettings, int seed) {
            
            JobHandle handle = new ParallelTerrainGeneratorJob {
                Seed = seed,
                Heightmap = heightmap,
                inverseMulti = 1 / (min(heightmap.Size.y, heightmap.Size.x) * max * 2)
            }.Schedule(heightmap.Size.y * heightmap.Size.x, terrainGeneratorBatchSize);

            handle = new RemoveIslandsJob {
                Heightmap = heightmap, TerrainSettings = terrainSettings
            }.Schedule(handle);
            
            handle.Complete();
        }
        
        public Mesh GenerateMesh(NativeHeightmap heightmap, NativeColoringSettings coloringSettings, TerrainSettings terrainSettings) {
            using NativeList<MeshVertex> vertices = new(2048, Allocator.TempJob);
            using NativeList<int> indices = new(2048, Allocator.TempJob);

            new GenerateMeshJob() {
                minHeight = terrainSettings.maxWaterHeight,
                ColoringSettings = coloringSettings,
                Heightmap = heightmap,
                Vertices = vertices,
                Indices = indices
            }.Schedule().Complete();

            Mesh mesh = new() { name = "Burst Generated Mesh" };
            mesh.SetVertexBufferParams(vertices.Length, MeshVertex.Layout);
            mesh.SetVertexBufferData(vertices.AsArray(), 0, 0, vertices.Length);
            mesh.SetIndexBufferParams(indices.Length, IndexFormat.UInt32);
            mesh.SetIndexBufferData(indices.AsArray(), 0, 0, indices.Length);
            
            mesh.subMeshCount = 1;
            SubMeshDescriptor smd = new () {
                topology = MeshTopology.Triangles,
                vertexCount = vertices.Length,
                indexCount = indices.Length
            };
            mesh.SetSubMesh(0, smd);
            
            mesh.RecalculateBounds();
            
            return mesh;
        }
    }
}