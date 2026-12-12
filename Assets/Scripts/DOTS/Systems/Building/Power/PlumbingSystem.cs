using System;
using DOTS.Components.Building;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;
using static Unity.Mathematics.math;

namespace DOTS.Systems.Building.Power {
    
    [UpdateInGroup(typeof(PowerUpdatedSystemGroup), OrderFirst = true)]
    public partial struct PlumbingSystem : ISystem {

        private ComponentLookup<LocalToWorld> positionLookup;
        private ComponentLookup<PoweredBuildingData> poweredBuildingLookup;
        private BufferLookup<PoweredBuildingConnectorBufferData> connectorLookup;
        
        [BurstCompile]
        public void OnCreate(ref SystemState state) {
            state.RequireForUpdate<TileGrid>();
            
            positionLookup = state.GetComponentLookup<LocalToWorld>();
            poweredBuildingLookup = state.GetComponentLookup<PoweredBuildingData>();
            connectorLookup = state.GetBufferLookup<PoweredBuildingConnectorBufferData>();
        }

        [BurstCompile]
        public void OnDestroy(ref SystemState state) {
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state) {
            using EntityCommandBuffer ecb = new(Allocator.Temp);
            
            foreach (var (poweredBuildingDataRW, isPoweredTagRW) in SystemAPI.Query<RefRW<PoweredBuildingData>, EnabledRefRW<IsPoweredTag>>()) {
                PoweredBuildingData data = poweredBuildingDataRW.ValueRO;
                data.PowerGridEntity = Entity.Null;
                poweredBuildingDataRW.ValueRW = data;
                isPoweredTagRW.ValueRW = false;
            }
            
            positionLookup.Update(ref state);
            poweredBuildingLookup.Update(ref state);
            connectorLookup.Update(ref state);

            TileGrid tileGrid = SystemAPI.GetSingleton<TileGrid>();

            using NativeHashSet<int2> tilesChecked = new(64, Allocator.Temp);
            using NativeQueue<int2> tilesToCheck = new(Allocator.Temp);
            
            foreach (var (localToWorld, powerGridChildBuffer, entity)
                in SystemAPI
                   .Query<RefRO<LocalToWorld>, DynamicBuffer<PowerGridChildBufferData>>()
                   .WithEntityAccess()
                   .WithAll<PowerGridProviderData>())
            {
                powerGridChildBuffer.Clear();
                tilesToCheck.Clear();
                
                int2 tilePosition = tileGrid.GetTilePosition(localToWorld.ValueRO.Position);
                if (!tileGrid.TryGetTile(tilePosition, out Tile tile)) {
                    throw new Exception($"Error! Tile {tilePosition} does not exist");
                }

                if (tile.Object != entity) {
                    throw new Exception($"Error! Tile {tilePosition} did not match expected entity");
                }

                if (tilesChecked.Contains(tilePosition)) {
                    continue;
                }

                tilesToCheck.Enqueue(tilePosition);
                tilesChecked.Add(tilePosition);

                ecb.SetComponent(entity, new PoweredBuildingData { PowerGridEntity = entity });
                ecb.SetComponentEnabled<IsPoweredTag>(entity, true);

                powerGridChildBuffer.Add(new PowerGridChildBufferData { TilePosition = tilePosition, ChildEntity = entity });
                
                while (tilesToCheck.TryDequeue(out int2 currentTile)) {
                    if (!tileGrid.TryGetTile(currentTile, out Tile childTile)) {
                        continue;
                    }

                    if (!childTile.HasObject) {
                        continue;
                    }

                    LocalToWorld ltw = positionLookup.GetRefRO(childTile.Object).ValueRO;
                    float objectRotation = Euler(ltw.Rotation).y;

                    if (!connectorLookup.TryGetBuffer(childTile.Object, out var myConnectors)) {
                        continue;
                    }
                    
                    foreach (PoweredBuildingConnectorBufferData connector in myConnectors) {
                        CheckConnection(tileGrid, tilesChecked, tilesToCheck, entity, powerGridChildBuffer, ecb, currentTile, connector, objectRotation);
                    }
                }
            }
            
            ecb.Playback(state.EntityManager);
        }

        private void CheckConnection(TileGrid tileGrid, NativeHashSet<int2> tilesChecked, NativeQueue<int2> tilesToCheck, Entity gridEntity, DynamicBuffer<PowerGridChildBufferData> powerGridChildBuffer, EntityCommandBuffer ecb, int2 tilePosition, PoweredBuildingConnectorBufferData connector, float objectRotation) {
            if (!connector.CanTransferPower) { return; }
            
            int2 connectorDir = FastConnectorRotate(connector.Direction, objectRotation);
            int2 connectorPos = tilePosition + connectorDir;
            if (tilesChecked.Contains(connectorPos)) { return; }
            
            if (!tileGrid.TryGetTile(connectorPos, out Tile otherTile)) {
                return;
            }

            if (!otherTile.HasObject) {
                return;
            }

            if (!connectorLookup.TryGetBuffer(otherTile.Object, out DynamicBuffer<PoweredBuildingConnectorBufferData> otherConnectorBuffer)) {
                return;
            }

            LocalToWorld otherLtw = positionLookup.GetRefRO(otherTile.Object).ValueRO;
            float rotation = Euler(otherLtw.Rotation).y;

            bool isConnected = false;
            
            foreach (PoweredBuildingConnectorBufferData otherConnectorData in otherConnectorBuffer) {
                int2 otherConnectorPos = connectorPos + FastConnectorRotate(otherConnectorData.Direction, rotation);
                if (!all(otherConnectorPos == tilePosition)) continue;
                isConnected = true;
                break;
            }

            if (!isConnected) {
                return;
            }

            tilesChecked.Add(connectorPos);
            tilesToCheck.Enqueue(connectorPos);

            powerGridChildBuffer.Add(new PowerGridChildBufferData { TilePosition = connectorPos, ChildEntity = otherTile.Object });
            ecb.SetComponent(otherTile.Object, new PoweredBuildingData { PowerGridEntity = gridEntity });
            ecb.SetComponentEnabled<IsPoweredTag>(otherTile.Object, true);
        }

        private int2 FastConnectorRotate(int2 connector, float rotation) {
            int rot = ((int)round(rotation / PI2 * 4) % 4 + 4) % 4;
            return rot switch {
                1 => int2(connector.y, -connector.x),
                2 => int2(-connector.x, -connector.y),
                3 => int2(-connector.y, connector.x),
                _ => connector
            };
        }
    }
}