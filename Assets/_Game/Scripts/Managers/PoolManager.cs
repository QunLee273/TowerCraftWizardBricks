using System.Collections.Generic;
using UnityEngine;

namespace _Game.Scripts.Systems.Pool
{
    public class PoolManager : Singleton<PoolManager>
    {
        private readonly Dictionary<string, ObjectPool> pools = new();

        public void CreatePool(string poolName,
            PoolObject prefab,
            int defaultCount)
        {
            if (pools.ContainsKey(poolName))
                return;

            Transform poolParent = new GameObject(poolName).transform;

            poolParent.SetParent(transform);

            ObjectPool pool =
                new ObjectPool(prefab, defaultCount, poolParent);

            pools.Add(poolName, pool);
        }

        public PoolObject Spawn(string poolName)
        {
            if (!pools.TryGetValue(poolName, out ObjectPool pool))
            {
                Debug.LogError($"Pool not found: {poolName}");
                return null;
            }

            return pool.Get();
        }

        public void Despawn(string poolName, PoolObject obj)
        {
            if (!pools.TryGetValue(poolName, out ObjectPool pool))
            {
                Debug.LogError($"Pool not found: {poolName}");
                return;
            }

            pool.Return(obj);
        }
    }
}