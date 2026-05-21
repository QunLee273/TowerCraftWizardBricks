using System.Collections.Generic;
using UnityEngine;

namespace _Game.Scripts.Systems.Pool
{
    public class ObjectPool
    {
        private readonly Queue<PoolObject> objects = new();

        private readonly PoolObject prefab;

        private readonly Transform parent;

        public ObjectPool(PoolObject prefab, int defaultCount, Transform parent)
        {
            this.prefab = prefab;
            this.parent = parent;

            for (int i = 0; i < defaultCount; i++)
            {
                CreateObject();
            }
        }

        private PoolObject CreateObject()
        {
            PoolObject obj = GameObject.Instantiate(prefab, parent);

            obj.gameObject.SetActive(false);

            objects.Enqueue(obj);

            return obj;
        }

        public PoolObject Get()
        {
            if (objects.Count <= 0)
            {
                CreateObject();
            }

            PoolObject obj = objects.Dequeue();

            obj.gameObject.SetActive(true);

            obj.OnSpawn();

            return obj;
        }

        public void Return(PoolObject obj)
        {
            obj.OnDespawn();

            obj.gameObject.SetActive(false);

            objects.Enqueue(obj);
        }
    }
}