using Unity.Mathematics;
using UnityEngine.Rendering;

namespace TerrainGeneration.Burst {
    public struct MeshVertex {
        public static readonly VertexAttributeDescriptor[] Layout = {
            new() { attribute = VertexAttribute.Position, format = VertexAttributeFormat.Float32, dimension = 3 },
            new() { attribute = VertexAttribute.Normal, format = VertexAttributeFormat.Float32, dimension = 3 },
            new() { attribute = VertexAttribute.TexCoord0, format = VertexAttributeFormat.Float32, dimension = 2 },
        };
        
        public float3 Position;
        public float3 Normal;
        public float2 UV;
    }
}