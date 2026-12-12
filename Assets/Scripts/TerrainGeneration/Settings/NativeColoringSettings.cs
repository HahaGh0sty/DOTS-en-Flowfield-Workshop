using System;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace TerrainGeneration.Settings {
    public struct NativeColoringSettings : INativeDisposable {
        public NativeArray<NativeColorData> ColorData;
        public int2 TilingDimensions;
        
        public float2 GetUvPos(float height, float2 vertexPos) {
            NativeColorData nativeColorData = ColorData[^1];
            foreach (NativeColorData d in ColorData) {
                if (height > d.ColorHeight) continue;
                nativeColorData = d;
                break;
            }
            
            float2 tileSize = 1f / (float2)TilingDimensions;
            float2 pos = tileSize * nativeColorData.UVPos + tileSize * vertexPos;
            return pos;
        }

        public TerrainType GetTerrainType(float height) {
            NativeColorData nativeColorData = ColorData[^1];
            foreach (NativeColorData d in ColorData) {
                if (height > d.ColorHeight) continue;
                nativeColorData = d;
                break;
            }
            return nativeColorData.TerrainType;
        }

        public void Dispose() {
            ColorData.Dispose();
        }

        public JobHandle Dispose(JobHandle inputDeps) {
            return ColorData.Dispose(inputDeps);
        }
    }

    public struct NativeColorData {
        public float ColorHeight;
        public TerrainType TerrainType;
        public int2 UVPos;
    }
}