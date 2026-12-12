using System.Collections;
using Buildings.BuildSystem;
using DOTS.Authoring.Spawnable;
using DOTS.Components.Enemy;
using JUtils;
using Managers;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;



namespace Enemies
{
    public class Boat : MonoBehaviour
    {
        [SerializeField] private float _speed = 5f;
        
        private Rigidbody _rigidbody;
        private Vector3   _baseScale;
        private bool      _canMove = true;
        
        public WaveTemplate template;


        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _baseScale = transform.localScale;
        }


        private void Start()
        {
            _rigidbody.isKinematic = true;
            _rigidbody.detectCollisions = true;
            
            transform.localScale = _baseScale + _baseScale * template.enemies.Length * .1f;
        }


        private void Update()
        {
            if (!_canMove) return;
            transform.position -= transform.forward * _speed * Time.deltaTime;
        }


        private void OnCollisionEnter(Collision other)
        {
            if (!other.gameObject.TryGetComponent(out MeshGrid grid)) return;
            Vector3 position = other.contacts[0].point + transform.forward;

            StartCoroutine(SpawnEnemies(position));
        }


        private IEnumerator SpawnEnemies(Vector3 position)
        {
            _canMove = false;
            
            Transform transform = this.transform;
            int2 closestTile = BuildManager.TileGrid.GetClosestTile(position);
            float3 spawnPos = BuildManager.GetTile(closestTile).Value.WorldPosition;

            foreach (SpawnablePrefab enemy in template.enemies) {
                EventBus.instance.SpawnEnemySignal?.Invoke(new EnemySpawnData {
                    SpawnableId = enemy.SpawnId,
                    SpawnPosition = spawnPos + (float3)Random.insideUnitCircle.ToXZVector3() * .5f,
                    SpawnCount = 1
                });

                yield return new WaitForSeconds(.2f);
            }

            yield return new WaitForSeconds(2f);
            
            while (transform.position.y > -10) {
                transform.position += Vector3.down * _speed * Time.deltaTime;
                yield return null;
            }
            
            Destroy(gameObject);
        }
    }
}
