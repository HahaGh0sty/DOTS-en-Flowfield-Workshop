using DOTS.Components.Building;
using Managers;
using TerrainGeneration;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;



namespace Buildings.BuildSystem
{
    public class MeshGrid : MonoBehaviour
    {
        private NavMeshSurface _navMeshSurface;
        private Collider       _collider;
        private Camera         _camera;
        

        private void Awake()
        {
            _collider       = GetComponent<Collider>();
            _navMeshSurface = GetComponent<NavMeshSurface>();
            _camera         = Camera.main;
        }


        public void InitializeFromTerrain(MapTerrain heightMap)
        {
            BuildManager.CreateTilesFromMap(transform, heightMap);
            if (_navMeshSurface) _navMeshSurface.BuildNavMesh();
        }


        private void FixedUpdate()
        {
            Ray ray = _camera.ScreenPointToRay(Input.mousePosition);

            if (!_collider.Raycast(ray, out RaycastHit hit, 100000)) {
                BuildManager.selectedTile = null;
                return;
            }
            
            int2 tilePosition = BuildManager.GirdPosition(hit.point);
            BuildManager.selectedTile = tilePosition;
        }


        private void Update()
        {
            if (!Input.GetMouseButtonDown(0)) return;
            BuildManager.Build();
        }
    }
}
