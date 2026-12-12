using System;
using DOTS.Components.Building;
using Managers;
using Unity.Mathematics;
using UnityEngine;



namespace Buildings.BuildSystem
{
    public class Crystal : MonoBehaviour
    {
        private void Awake()
        {
            int2 tilePosition = BuildManager.GirdPosition(transform.position);
            Tile tile = BuildManager.GetTile(tilePosition).Value;
            tile.HasCrystal = true;
            BuildManager.SetTile(tilePosition, tile);
        }


        private void OnDestroy()
        {
            int2 tilePosition = BuildManager.GirdPosition(transform.position);
            Tile tile = BuildManager.GetTile(tilePosition).Value;
            tile.HasCrystal = false;
            BuildManager.SetTile(tilePosition, tile);
        }
    }
}
