using System.Collections;
using System.Collections.Generic;
using Buildings;
using JUtils;
using Managers;
using UnityEngine;
using UnityEngine.AI;



namespace Enemies
{
    public class Enemy : MonoBehaviour
    {
        // [SerializeField] private Building       _targetBuilding;
        [SerializeField] private float          _minAttackDistance = 1f;
        [SerializeField] private int            _damage = 5;
        [SerializeField] private float          _attackSpeed = 1f;
        [SerializeField] private ParticleSystem _bloodParticle;
        
        private float        _attackRate;
        private Vector3      _targetPosition;
        
        private NavMeshAgent    _agent;
        private Animator        _animator;
        private Rigidbody       _rigidbody;
        private HealthComponent _healthComponent;

        // private List<Building> _buildings = new ();
        private static readonly int _isAttackingHash = Animator.StringToHash("IsAttacking");


        #region Properties
        
        
        // public Building target
        // {
        //     get => _targetBuilding == null ? MainBase.instance : _targetBuilding;
        //     set {
        //         _targetBuilding = value;
        //
        //         _targetPosition = _targetBuilding == null
        //             ? MainBase.instance.transform.position
        //             : _targetBuilding.position;
        //         
        //         if (!agentEnabled) return;
        //         _agent.SetDestination(_targetPosition);
        //     }
        // }


        public bool agentEnabled
        {
            get => _agent.enabled;
            set {
                if (_agent.enabled == value) return;
                _agent.enabled = value;
                if (value) _agent.SetDestination(_targetPosition);
            }
        }


        public Vector3 position => transform.position;
        public int health => _healthComponent.health;

        #endregion


        private void Awake()
        {
            _healthComponent = GetComponent<HealthComponent>();
            _rigidbody       = GetComponent<Rigidbody>();
            _agent           = GetComponent<NavMeshAgent>();
            _animator        = GetComponentInChildren<Animator>();
        }


        // private IEnumerator Start()
        // {
        //     WaveSpawner.AddEnemy(this);
        //     _agent.SetDestination(target.position);
        //     
        //     while (true) {
        //         yield return new WaitForSeconds(.2f);
        //         
        //         if (_buildings.Count == 0) {
        //             target = null;
        //             continue;
        //         }
        //     
        //         List<Building> enemiesToRemove = new List<Building>();
        //
        //         Building closest = null;
        //         float     distance = float.MaxValue;
        //         Vector3    pos = transform.position;
        //     
        //         foreach (Building building in _buildings) {
        //             if (!building) { enemiesToRemove.Add(building); continue; }
        //             float currDistance = (pos - building.position).sqrMagnitude;
        //         
        //             if (distance < currDistance) continue;
        //             distance = currDistance;
        //             closest = building;
        //         }
        //     
        //         target = closest;
        //     
        //         foreach (Building enemy in enemiesToRemove) {
        //             _buildings.Remove(enemy);
        //         }
        //     }
        // }
        //
        //
        // private void FixedUpdate()
        // {
        //     if (_rigidbody.linearVelocity.sqrMagnitude > .1f) {
        //         agentEnabled = false;
        //         return;
        //     }
        //
        //     agentEnabled = true;
        //     
        //     if (!target) return;
        //     
        //     float distance = (transform.position - target.position).sqrMagnitude;
        //     if (distance > _minAttackDistance * _minAttackDistance) {
        //         _animator.SetBool(_isAttackingHash, false);
        //         return;
        //     }
        //     
        //     _animator.SetBool(_isAttackingHash, true);
        //     
        //     if (_attackRate > 0) {
        //         _attackRate -= Time.fixedDeltaTime;
        //         return;
        //     }
        //     
        //     _attackRate = _attackSpeed;
        //
        //     target.GetComponent<HealthComponent>().Damage(_damage);
        // }
        //
        //
        // private void OnDamage()
        // {
        //     if (_bloodParticle) _bloodParticle.Play();
        // }
        //
        //
        // private void OnDeath()
        // {
        //     Destroy(gameObject);
        // }
        //
        //
        // private void OnDestroy()
        // {
        //     WaveSpawner.RemoveEnemy(this);
        // }
        //
        //
        // private void OnTriggerEnter(Collider other)
        // {
        //     if (other.isTrigger) return;
        //     if (!other.TryGetComponent(out Building building)) return;
        //     _buildings.Add(building);
        // }
        //
        //
        // private void OnTriggerExit(Collider other)
        // {
        //     if (other.isTrigger) return;
        //     if (!other.TryGetComponent(out Building building)) return;
        //     _buildings.Remove(building);
        // }
        //
        //
        // [Button]
        // public void ShowLocation()
        // {
        //     Debug.Log(target.position);
        //     Debug.Log(_agent.pathEndPosition);
        // }
    }
}