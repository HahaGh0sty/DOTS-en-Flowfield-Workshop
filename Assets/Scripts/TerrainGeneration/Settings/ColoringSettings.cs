using System;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace TerrainGeneration.Settings {
    [Serializable]
    public class ColoringSettings {
        [SerializeField] private int2 tileDimensions;
        [SerializeField] private ColorData[] colorData;

        public NativeColoringSettings ToNativeColoringSettings(Allocator allocator) {
            NativeColoringSettings native = new() {
                TilingDimensions = tileDimensions,
                ColorData = new NativeArray<NativeColorData>(colorData.Length, allocator)
            };

            for (int i = 0; i < colorData.Length; i++) {
                native.ColorData[i] = new NativeColorData {
                    ColorHeight = colorData[i].maxColorHeight,
                    TerrainType = colorData[i].terrainType,
                    UVPos = colorData[i].uvPos
                };
            }

            return native;
        }
    }

    [Serializable]
    public class ColorData {
        public float maxColorHeight;
        public TerrainType terrainType;
        public int2 uvPos;
    }
}