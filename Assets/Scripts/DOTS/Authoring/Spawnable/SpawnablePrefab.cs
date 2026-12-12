using Unity.Entities;
using UnityEngine;

namespace DOTS.Authoring.Spawnable {
    public class SpawnablePrefab : MonoBehaviour {
        [field: SerializeField]
        public int SpawnId { get; private set; }

        [field: SerializeField]
        public TransformUsageFlags TransformUsageFlags { get; private set; } = TransformUsageFlags.None;
    }
}