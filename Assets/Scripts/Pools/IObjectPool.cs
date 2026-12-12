using UnityEngine;



namespace Pools
{
    public interface IObjectPool
    {
        public Transform transform { get; }
        public void Return( PoolItem item );
    }
}