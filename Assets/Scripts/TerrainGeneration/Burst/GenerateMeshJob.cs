using TerrainGeneration.Settings;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using static Unity.Mathematics.math;
using float2 = Unity.Mathematics.float2;
using int2 = Unity.Mathematics.int2;

namespace TerrainGeneration.Burst {
    [BurstCompile]
    public struct GenerateMeshJob : IJob {
        private const float yPosition = 0.5f;

        public float minHeight;
        public NativeColoringSettings ColoringSettings;
        public NativeHeightmap Heightmap;
        
        public NativeList<MeshVertex> Vertices;
        public NativeList<int> Indices;

        public void Execute() {
            for (int y = 0; y < Heightmap.Size.y; y++)
            for (int x = 0; x < Heightmap.Size.x; x++) {
                CreateMeshForTile(int2(x, y));
            }
        }

        public void CreateMeshForTile(int2 pos) {
            float height = Heightmap[pos];
            if (height < minHeight) return;

            int vertIndex = Vertices.Length;
            AddVertex(pos, new float2(0, 0), height);
            AddVertex(pos, new float2(0, 1), height);
            AddVertex(pos, new float2(1, 0), height);
            AddVertex(pos, new float2(1, 1), height);
            
            Indices.Add(vertIndex + 0);
            Indices.Add(vertIndex + 1);
            Indices.Add(vertIndex + 3);
            Indices.Add(vertIndex + 0);
            Indices.Add(vertIndex + 3);
            Indices.Add(vertIndex + 2);
            
            AddFace(pos, int2(0, -1));
            AddFace(pos, int2(-1, 0));
            AddFace(pos, int2(0, 1));
            AddFace(pos, int2(1, 0));
        }

        public void AddFace(int2 pos, int2 faceDir) {
            int2 facePos = pos + faceDir;
            if (Contains(facePos) && Heightmap[facePos] > minHeight) return;

            float3 normal = float3(faceDir.x, 0, faceDir.y);
            float2 center = float2(.5f, .5f);
            float2 faceDirf = normal.xz * 0.5f;
            float2 crs = float2(-faceDirf.y, faceDirf.x);
            
            int vertIndex = Vertices.Length;
            AddFaceVertex(pos, faceDirf + crs * -1f + center, normal, 0);
            AddFaceVertex(pos, faceDirf + crs * -1f + center, normal, -1);
            AddFaceVertex(pos, faceDirf + crs * 1f + center, normal, 0);
            AddFaceVertex(pos, faceDirf + crs * 1f + center, normal, -1);
            
            Indices.Add(vertIndex + 0);
            Indices.Add(vertIndex + 3);
            Indices.Add(vertIndex + 1);
            Indices.Add(vertIndex + 0);
            Indices.Add(vertIndex + 2);
            Indices.Add(vertIndex + 3);
        }

        public void AddVertex(int2 tilePos, float2 vertPos, float heightValue) {
            Vertices.Add(new MeshVertex {
                Position = float3(tilePos.x + vertPos.x, yPosition, tilePos.y + vertPos.y),
                Normal = up(),
                UV = ColoringSettings.GetUvPos(heightValue, vertPos * 0.8f + 0.1f)
            });
        }

        public void AddFaceVertex(int2 tilePos, float2 vertPos, float3 normal, float height) {
            float h = Heightmap[tilePos];
            
            float2 crs = float2(-normal.y, normal.x);
            float x = dot(vertPos, normal.xy);
            float y = dot(vertPos, crs) * 0.8f + 0.1f;
            float2 uvOffset = normal.xy * x + crs * y;
            
            Vertices.Add(new MeshVertex {
                Position = float3(tilePos.x + vertPos.x, yPosition + height, tilePos.y + vertPos.y),
                Normal = normal,
                UV = float2.zero //ColoringSettings.GetUvPos(h, vertPos + uvOffset)
            });
        }

        private bool Contains(int2 pos) {
            return pos.x >= 0 && pos.y >= 0 && pos.x < Heightmap.Size.x && pos.y < Heightmap.Size.y;
        }
    }
}