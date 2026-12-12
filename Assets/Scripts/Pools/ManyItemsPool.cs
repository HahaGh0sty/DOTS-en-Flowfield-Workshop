using System;
using System.Collections.Generic;
using JUtils;
using Unity.Transforms;
using UnityEditor;
using UnityEngine;



namespace Pools
{
    public class ManyItemsPool : SingletonBehaviour<ManyItemsPool>, IObjectPool
    {
		[Tooltip("When the pool is empty, should it create more items?")]
		[SerializeField] private bool _autoFill = true;
		[Tooltip("The amount of items to fill when autoFill is enabled")]
		[SerializeField] private int _autoFillSize = 1;
		
		[SerializeField] private PoolItem[] _poolItems;

		private readonly Dictionary<PoolItem, Stack<PoolItem>> _items = new ();
		private readonly Dictionary<PoolItem, PoolItem> _activeItems  = new ();

		protected override void Awake()
		{
			base.Awake();
			foreach (PoolItem poolItem in _poolItems) {
				_items.Add(poolItem, new Stack<PoolItem>());
			}
		}


		private void Start()
		{
			foreach (PoolItem poolItem in _poolItems) {
				Extend(poolItem, _autoFillSize);
			}
		}


		/// <summary>
		/// Expand the pool
		/// </summary>
		/// <param name="amount">The amount to expand with</param>
		public void Extend(PoolItem key, int amount )
		{
			var stack = GetStack(key);

			//	Adding new items
			
			for (int i = 0; i < amount; i++)
			{
				var obj = Instantiate(key.gameObject, Vector3.zero, Quaternion.identity, transform)
					.GetComponent<PoolItem>();
				
				obj.Create(this);
				stack.Push(obj);
			}
		}


		/// <summary>
		/// Grab an item from the pool
		/// </summary>
		/// <param name="key">The key of the stack</param>
		/// <param name="position">The target position</param>
		/// <param name="rotation">The target rotation</param>
		/// <param name="parent">The new parent, @nullable</param>
		/// <returns>The released pool item</returns>
		public T Grab<T>( T key, Vector3 position, Quaternion rotation, Transform parent = null ) where T : PoolItem
		{
			var stack = GetStack(key);
			
			if(stack.Count == 0 && !AutoFill(key))
			{
				Debug.LogError($"{name} could not create an new PoolItem because autofill is disabled.");
				return null;
			} 

			//	Grabbing items
			
			var item = stack.Pop();
			
			//	Activating
			
			_activeItems.Add(item, key);
			item.Activate(position, rotation, parent);
			
			return (T)item;
		}


		/// <summary>
		/// Return the object to the pool.
		/// </summary>
		/// <param name="item">The item to return</param>
		public void Return( PoolItem item )
		{
			var key = _activeItems[item];
			var stack = GetStack(key);
			
			//	Deactivating and returning item

			_activeItems.Remove(item);
			item.Deactivate();
			stack.Push(item);
		}


		/// <summary>
		/// Checks if this pool can spawn an item
		/// </summary>
		/// <param name="key">The key of the object pool</param>
		public bool CanSpawn( PoolItem key ) => GetStack(key).Count != 0 || _autoFill;


		/// <summary>
		/// If able to, autofill the pool
		/// </summary>
		/// <param name="key">The key of the stack to fill</param>
		/// <returns>Boolean indicating that the autofill was successful or not.</returns>
		private bool AutoFill( PoolItem key )
		{
			if(!_autoFill) return false;

			Extend(key, _autoFillSize);
			return true;
		}


		/// <summary>
		/// Gets a stack from the pool
		/// </summary>
		/// <param name="key"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		private Stack<PoolItem> GetStack( PoolItem key )
		{
			if (_items.ContainsKey(key)) return _items[key];
			throw new Exception("Item not found in pool");
		}


#if UNITY_EDITOR
	    [CustomEditor(typeof(ManyItemsPool))]
		private class Editor : UnityEditor.Editor
		{
			private bool _isOpen;
			
			public override void OnInspectorGUI()
			{
				ManyItemsPool pool = (ManyItemsPool) target;
				
				EditorGUILayout.BeginHorizontal();
				EditorGUILayout.LabelField("AutoFill", GUILayout.Width(EditorGUIUtility.labelWidth));
				
				pool._autoFill = EditorGUILayout.Toggle(pool._autoFill,GUILayout.Width(15));
				if (pool._autoFill) pool._autoFillSize = EditorGUILayout.IntField(pool._autoFillSize);
				
				EditorGUILayout.EndHorizontal();

				SerializedObject    obj = new (target);
				SerializedProperty list = obj.FindProperty("_poolItems");

				EditorGUILayout.PropertyField(list, true);

				if (_isOpen) {
					Rect rect = new (0, 0, Mathf.Infinity, 16);
					
					while (list.NextVisible(true)) {
						EditorGUI.PropertyField(rect, list);
					}
				}
				
				obj.ApplyModifiedProperties();
			}
		}
#endif
    }
}
