using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using static Unity.Mathematics.math;
using int2 = Unity.Mathematics.int2;

namespace DOTS.Components.Building {
    public struct TileGrid : IComponentData, INativeDisposable {
        public NativeHashMap<int2, Tile> Tiles;
        public int2 GridOffset;

        public Tile? this[int y, int x] {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => this[int2(x, y)];
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set => this[int2(x, y)] = value;
        }

        public Tile? this[int2 pos] {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Tiles.TryGetValue(pos, out Tile item) ? item : null;
            set {
                if (value.HasValue) {
                    Tile tile = value.Value;
                    if (Tiles.ContainsKey(pos) && all(tile.TilePosition != pos)) {
                        throw new Exception("Set tile to wrong position");
                    }

                    Tiles[pos] = value.Value;
                } else {
                    Tiles.Remove(pos);
                }
            }
        }

        public int2 GetTilePosition(float3 worldPosition) {
            return (int2)round(worldPosition).xz;
        }

        public int2 GetClosestTile(float3 worldPosition, int layers = 8) {
            int2 tilePosition = GetTilePosition(worldPosition);

            if (Contains(tilePosition)) {
                return tilePosition;
            }

            for (int i = 1; i < layers; i++) {
                int count = max(1, i * 4);
                int hhCount = count / 4;

                float tileDistSq = float.MaxValue;
                int2 tilePos = int2.zero;
                
                for (int j = 0; j < count; j++) {
                    int jModOff = (j + 1) % 2;
                    
                    int x = (jModOff * 2 - 1) * (hhCount - abs((int)round(j / 2) - hhCount));
                    int y = (int)round(j / 2) - hhCount;
                    int2 offset = int2(x, y);

                    if (!TryGetTile(tilePosition + offset, out Tile tile)) { continue; }
                    float distSq = lengthsq(tile.WorldPosition - worldPosition);
                    if (distSq > tileDistSq) { continue; }
                    tilePos = tile.TilePosition;
                    tileDistSq = distSq;
                }

                if (tileDistSq != float.MaxValue) {
                    return tilePos;
                }
            }

            throw new Exception("No closest tile found");
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryGetTile(int2 tilePosition, out Tile tile) {
            return Tiles.TryGetValue(tilePosition, out tile);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(int2 pos) {
            return Tiles.ContainsKey(pos);
        }

        public void SetTile(Tile tile) {
            Tiles[tile.TilePosition] = tile;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool RemoveTile(int2 pos) {
            return Tiles.Remove(pos);
        }

        public void Clear() {
            Tiles.Clear();
        }

        public void Dispose() {
            Tiles.Dispose();
        }

        public JobHandle Dispose(JobHandle inputDeps) {
            return Tiles.Dispose(inputDeps);
        }
    }

    
    public struct Tile {
        public int2 TilePosition;
        public float3 WorldPosition => new(TilePosition.x, 1, TilePosition.y);
        public Entity Object;
        public bool HasCrystal;
        public bool HasObject => Object != Entity.Null;
    }
}