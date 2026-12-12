using Data;
using DOTS.Components.Building;
using JetBrains.Annotations;
using JUtils;
using Managers;
using UI.Inventory;
using UnityEngine;
using UnityEngine.EventSystems;



namespace Buildings.BuildSystem
{
    public class BuildableObject : MonoBehaviour
    {
        [SerializeField] private Material  _material;
        [SerializeField] private Transform _rangeRing;
        
        public new MeshRenderer renderer { get; private set; }
        
        
        #region events
        
        
        private void Awake()
        {
            renderer = GetComponent<MeshRenderer>();
        }


        /// <summary>
        /// Sets the position of the buildable object
        /// </summary>
        private void Update()
        {
            //  Rotate the buildable object
            if (Input.GetKeyDown(KeyCode.R)) Rotate(90);

            //  Cache the transform
            Transform t = transform;

            //  Moving and updating the buildable object

            if (BuildManager.selectedTile != null && !EventSystem.current.IsPointerOverGameObject()) {
                Tile tile = BuildManager.GetSelectedTile();
                t.position = tile.WorldPosition;

                //  Letting the item decide which color the ring should be
                if (BuildManager.selectedObject) {
                    renderer.material.color = BuildManager.selectedObject.item.HandleColor(tile);
                }
                //
                // //  When over a building, the ring should be white when nothing selected
                // else if (tile.HasObject) {
                //     renderer.material.color = Item.activeColor;
                // }

                // When over nothing, the ring should be disabled
                else {
                    renderer.material.color = Item.disabledColor;
                }
            }
            
            //  Hiding the ring when no tile is selected
            else {
                t.position = Vector3.up * 10000;
            }
        }


        #endregion


        /// <summary>
        /// Change the item that is selected 
        /// </summary>
        public void SetGhost([CanBeNull] InventoryItem item)
        {
            //  Cleanup
            
            ClearChildren();
            _rangeRing.gameObject.SetActive(false);
            
            //  Delete item if null
            
            if (item == null)  return;

            //  Set item
            
            if (item.item is DeleteItem) renderer.material.color = Color.red;
            else {
                renderer.material.color = Color.white;
                PopulateChildren(item.item.itemPrefab.gameObject);

                //  Set range ring
                
                if (item.item.itemPrefab.TryGetComponent(out SphereCollider c) &&
                    c.isTrigger)
                {
                    _rangeRing.gameObject.SetActive(true);
                    float radius = c.radius * 2;
                    _rangeRing.localScale = new Vector3(radius, .1f, radius);
                }
            }
        }


        /// <summary>
        /// Rotate the ghost of the item
        /// </summary>
        public void Rotate(float degrees)
        {
            transform.eulerAngles += new Vector3(0, degrees, 0);
        }


        /// <summary>
        /// Populate the children of the item
        /// </summary>
        private void PopulateChildren(GameObject prefab)
        {
            foreach (MeshRenderer renderer in prefab.GetComponentsInChildren<MeshRenderer>()) {
                Mesh mesh = renderer.GetComponent<MeshFilter>().sharedMesh;
                
                //  Creating component
                
                GameObject child = new GameObject(renderer.name);
                child.AddComponent<MeshFilter>().mesh = mesh;
                child.AddComponent<MeshRenderer>().material = _material;
                
                //  Caching properties
                
                Transform targetTransform = renderer.transform;
                Transform childTransform  = child.transform;
                
                //  Setting properties
                
                childTransform.parent = transform;
                childTransform.localPosition = targetTransform.position;
                childTransform.localRotation = targetTransform.rotation;
                childTransform.localScale    = targetTransform.lossyScale;
                
            }
        }
        
        
        private void ClearChildren()
        {
            foreach (Transform child in transform.GetChildren())
                Destroy(child.gameObject);
        }
    }
}
