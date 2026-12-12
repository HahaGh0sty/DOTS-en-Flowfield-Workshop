using System.Collections.Generic;
using UnityEngine;



namespace Pools
{
	public class ObjectPool : MonoBehaviour, IObjectPool
	{
		[SerializeField] public int prefill = 1;
		[SerializeField] public PoolItem poolItem;

		[Header("Auto Fill")]
		[Tooltip("When the pool is empty, should it create more items?")]
		[SerializeField] private bool autoFill = true;
		[Tooltip("The amount of items to fill when autoFill is enabled")]
		[SerializeField] private int autoFillSize = 1;

		private Stack<PoolItem> _stack = new Stack<PoolItem>();

		//	Virtual so it can be inherited
		private void Start()
		{
			if(poolItem) Extend(prefill);
		}


		/// <summary>
		/// Expand the pool
		/// </summary>
		/// <param name="amount">The amount to expand with</param>
		public void Extend( int amount )
		{
			for(int i = 0; i < amount; i++)
			{
				var poolItem = Instantiate(this.poolItem, transform);
				poolItem.Create(this);

				_stack.Push(poolItem);
			}
		}


		/// <summary>
		/// Grab an item from the pool
		/// </summary>
		/// <param name="position">The target position</param>
		/// <param name="rotation">The target rotation</param>
		/// <param name="parent">The new parent, @nullable</param>
		/// <returns>The released poolitem</returns>
		public PoolItem Grab( Vector3 position, Quaternion rotation, Transform parent = null )
		{
			if(_stack.Count == 0 && !_AutoFill())
			{
				Debug.LogError($"{name} could not create an new PoolItem because autofill is disabled.");
				return null;
			} 

			var item = _stack.Pop();
			item.Activate(position, rotation, parent);
			return item;
		}


		/// <summary>
		/// Return the object to the pool.
		/// </summary>
		/// <param name="item"></param>
		public void Return( PoolItem item )
		{
			item.Deactivate();
			_stack.Push(item);
		}


		/// <summary>
		/// Checks if this pool can spawn an item
		/// </summary>
		public bool CanSpawn() => _stack.Count != 0 || autoFill;


		/// <summary>
		/// If able to, autofill the pool
		/// </summary>
		/// <returns>Boolean indicating that the autofill was successful or not.</returns>
		private bool _AutoFill()
		{
			if(!autoFill) return false;

			Extend(autoFillSize);
			return true;
		}
	}
}
