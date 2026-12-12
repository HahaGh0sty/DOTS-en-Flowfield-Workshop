using System;

using UnityEngine;



namespace Buildings
{
    public class BuildingDestroyed : MonoBehaviour
    {
        [SerializeField] private int _aliveTime = 2;
        [SerializeField] private int _speed     = 1;
        [SerializeField] private Transform _container;

        private float _deleteAt = -1;
        private bool  _isAlive  = true;
        
        
        public void Initialize(Transform target)
        {
            transform.position = target.position;
            transform.rotation = target.rotation;
            transform.localScale = target.lossyScale;
            
            _deleteAt = Time.time + _aliveTime;
            
            foreach (MeshFilter child in target.GetComponentsInChildren<MeshFilter>()) {
                MeshRenderer renderer = child.GetComponent<MeshRenderer>();

                GameObject obj = new GameObject();
                Transform childTransform = child.transform;
                
                obj.transform.parent = _container;
                obj.transform.position = childTransform.position;
                obj.transform.rotation = childTransform.rotation;
                obj.transform.localScale = childTransform.localScale;

                obj.AddComponent<MeshFilter>().mesh = child.sharedMesh;
                obj.AddComponent<MeshRenderer>().material = renderer.sharedMaterial;
            }
        }
        
        
        private void Update()
        {
            if (_deleteAt < 0) return;
            if (!_isAlive) return;
            
            if (Time.time > _deleteAt) {
                _isAlive = false;
                Destroy(gameObject);
                return;
            }
            
            _container.position -= _container.up * _speed * Time.deltaTime;
        }
    }
}
