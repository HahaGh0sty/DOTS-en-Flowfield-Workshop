using Unity.Entities;
using UnityEngine;

namespace DOTS.Components.Enemy {

    public struct EnemyHitAttackData : IComponentData {
        public float AttackSpeed;
        public int Damage;
    }


    public struct EnemyAttackCooldownData : IComponentData {
        public float NextAttack;
    }
}