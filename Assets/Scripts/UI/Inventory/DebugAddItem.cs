using System;

using Data;

using UnityEditor;

using UnityEngine;



namespace UI.Inventory
{

#if UNITY_EDITOR

    [CustomEditor(typeof(InventoryManager))]
    public class DebugAddItem : Editor
    {
        private Item _item;
        private int  _amount = 5;
        
        
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            
            if (!Application.isPlaying) return;

            //  Layout
            
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Debug Add Item", EditorStyles.boldLabel);
            
            _item   = EditorGUILayout.ObjectField("item", _item, typeof(Item), false) as Item;
            _amount = EditorGUILayout.IntField("Amount", _amount);
            if (!GUILayout.Button("Add Item")) return;

            //  Validate
            
            if (!_item) {
                Debug.LogWarning("No item selected");
                return;
            }

            if (_amount <= 0) {
                Debug.LogWarning("Amount cannot be less than 1");
                return;
            }
            
            //  Adding the item
            
            InventoryManager.AddItem(_item, _amount);
        }
    }
    
#endif
}
