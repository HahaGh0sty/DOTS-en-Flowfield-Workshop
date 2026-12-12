using System;
using Enemies;
using JUtils;
using UnityEditor;
using UnityEngine;



namespace Dev.__Assets.Scripts
{
    public class TestSpawner : MonoBehaviour
    {
        [SerializeField] private SpawnMode _spawnMode;


        [Button]
        public void Spawn()
        {
            switch (_spawnMode.mode) {
                case SpawnMode.Mode.List:
                    break;
                case SpawnMode.Mode.Template:
                    break;
            }
        }
        
        
        [System.Serializable]
        private class SpawnMode
        {
            [SerializeField] private Mode _mode;
            [SerializeField] private WaveTemplate _template;
            [SerializeField] private Enemy[] _enemies;
            
            public Mode mode => _mode;
            

            public enum Mode { Template, List }

#if UNITY_EDITOR
            
            [CustomPropertyDrawer(typeof(SpawnMode))]
            public class MyClass : PropertyDrawer
            {
                public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
                {
                    return 0;
                }


                public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
                {
                    SerializedObject obj = property.serializedObject;
                    
                    
                    SerializedProperty mode = obj.FindProperty("_spawnMode._mode");
                    EditorGUILayout.PropertyField(mode);

                    switch ((Mode)mode.enumValueIndex) {
                        case Mode.Template:
                            EditorGUILayout.PropertyField(obj.FindProperty("_spawnMode._template"));
                            break;
                        
                        case Mode.List:
                            EditorGUILayout.PropertyField(obj.FindProperty("_spawnMode._enemies"));
                            break;
                        
                        default: throw new ArgumentException();
                    }
                }
            }
#endif
        }
    }
}
