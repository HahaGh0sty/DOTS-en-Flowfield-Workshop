using DOTS.Components.Building.Turrets;
using JUtils;
using Unity.Entities;
using UnityEngine;
using static Unity.Mathematics.math;


namespace DOTS.Authoring.Buildings.Turrets {
    public class TurretTargeter : MonoBehaviour {
        
        [SerializeField] private Optional<float> rotateSpeed;

        [Header("Targeting")]
        [SerializeField] private bool sphereTargeting = true;
        [ShowWhen(nameof(sphereTargeting), true)]
        [SerializeField] private float sphereRadius = 8;


        private class RotatorBaker : Baker<TurretTargeter> {
            public override void Bake(TurretTargeter authoring) {

                Entity entity = GetEntity(TransformUsageFlags.Dynamic);
                
                AddComponent<TurretTargetData>(entity);
                AddBuffer<EnemyInTurretVisionBufferData>(entity);

                if (authoring.sphereTargeting) {
                    AddComponent(entity, new TurretSphereTargetData {
                        Radius = authoring.sphereRadius
                    });
                }
                
                if (authoring.rotateSpeed.enabled) {
                    AddComponent(entity, new RotatingTargetingData { RotateSpeed = authoring.rotateSpeed.value / 360 * PI2 });
                    AddComponent<RotateOutOfRangeBlockerTag>(entity);
                }
            }
        }
    }
}