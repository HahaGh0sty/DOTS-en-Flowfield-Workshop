using UnityEngine;



namespace Pools
{
	public class PoolItem : MonoBehaviour
	{
		/// <summary>
		/// The pool this object belongs to.
		/// </summary>
		public IObjectPool objectPool { get; private set; }

		/// <summary>
		/// Bool to check if the object already started or not, so it can call the OnStart method
		/// </summary>
		private bool _started = false;


		/// <summary>
		/// Function called right after the item has been created.
		/// </summary>
		/// <param name="pool"></param>
		public void Create(IObjectPool pool)
		{
			objectPool = pool;
			gameObject.SetActive(false);
		}


		/// <summary>
		/// Return this object to the pool.
		/// </summary>
		public void ReturnToPool()
		{
			objectPool.Return(this);
		}


		/// <summary>
		/// Activates the item
		/// </summary>
		/// <param name="position">The target position</param>
		/// <param name="rotation">the target rotation</param>
		/// <param name="parent">The parent, @nullable</param>
		public void Activate( Vector3 position, Quaternion rotation, Transform parent = null )
		{
			transform.position = position;
			transform.rotation = rotation;
			if(transform.parent) transform.parent = parent;

			gameObject.SetActive(true);
			
			//	Method for starting
			
			if (!_started) _started = true;
		}
		

		/// <summary>
		/// Deactivates this object
		/// </summary>
		public void Deactivate()
		{
			gameObject.SendMessage("OnDeactivate", SendMessageOptions.DontRequireReceiver);
			
			transform.parent = objectPool.transform;
			transform.localPosition = Vector3.zero;
			
			gameObject.SetActive(false);
		}
	}
}
