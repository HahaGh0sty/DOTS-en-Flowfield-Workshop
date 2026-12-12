using Unity.Mathematics;
using UnityEngine;

namespace JUtils.Packages.JUtils.Runtime {
    public static class JMath {

        public static float Damp(float a, float b, float lambda, float dt) {
            return Mathf.Lerp(a, b, 1 - Mathf.Exp(-lambda * dt));
        }

        public static Vector2 Damp(Vector2 a, Vector2 b, float lambda, float dt) {
            return Vector2.Lerp(a, b, 1 - Mathf.Exp(-lambda * dt));
        }

        public static Vector3 Damp(Vector3 a, Vector3 b, float lambda, float dt) {
            return Vector3.Lerp(a, b, 1 - Mathf.Exp(-lambda * dt));
        }

        public static quaternion SDamp(quaternion a, quaternion b, float lambda, float dt) {
            return math.slerp(a, b, 1 - Mathf.Exp(-lambda * dt));
        }
    }
}