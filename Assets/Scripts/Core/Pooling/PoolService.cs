using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Object = UnityEngine.Object;

namespace Project.Core.Pooling
{
    /// <summary>Optional callbacks for any component on a pooled object or its children.</summary>
    public interface IPoolable
    {
        void OnSpawn();
        void OnDespawn();
    }

    /// <summary>
    /// One Unity <see cref="ObjectPool{T}"/> per prefab, created on first use. Instances are kept under
    /// the pool root in the Starter scene, so unloading a content scene never destroys them.
    /// </summary>
    public sealed class PoolService : IDisposable
    {
        private readonly Transform _root;
        private readonly Dictionary<GameObject, ObjectPool<GameObject>> _pools = new();
        private readonly Dictionary<GameObject, ObjectPool<GameObject>> _spawned = new();
        private readonly Dictionary<GameObject, IPoolable[]> _callbacks = new();
        private readonly List<GameObject> _buffer = new();

        public PoolService(Transform root)
        {
            _root = root;
        }

        /// <summary>Makes sure at least <paramref name="count"/> instances exist, e.g. when a level starts.</summary>
        public void Prewarm(GameObject prefab, int count)
        {
            var pool = GetPool(prefab);
            _buffer.Clear();
            for (var i = 0; i < count; i++) _buffer.Add(pool.Get());
            foreach (var instance in _buffer) pool.Release(instance);
            _buffer.Clear();
        }

        public T Spawn<T>(T prefab, Vector3 position, Transform parent = null) where T : Component
        {
            var pool = GetPool(prefab.gameObject);
            var instance = pool.Get();
            _spawned.Add(instance, pool);

            var transform = instance.transform;
            if (parent != null) transform.SetParent(parent, false);
            transform.position = position;
            instance.SetActive(true);
            foreach (var callback in _callbacks[instance]) callback.OnSpawn();
            return instance.GetComponent<T>();
        }

        public void Despawn(Component instance)
        {
            if (instance == null) return;
            var go = instance.gameObject;
            if (_spawned.Remove(go, out var pool))
            {
                Release(go, pool);
                return;
            }

            if (_callbacks.ContainsKey(go))
            {
                Debug.LogWarning($"[Pool] '{go.name}' is already despawned.");
                return;
            }

            Debug.LogWarning($"[Pool] '{go.name}' is not spawned from a pool; destroying it instead.");
            Object.Destroy(go);
        }

        /// <summary>Returns every spawned object, e.g. when a level ends or the scene changes.</summary>
        public void DespawnAll()
        {
            _buffer.Clear();
            _buffer.AddRange(_spawned.Keys);
            foreach (var go in _buffer)
            {
                _spawned.Remove(go, out var pool);
                if (go == null) _callbacks.Remove(go); // destroyed from outside the pool
                else Release(go, pool);
            }
            _buffer.Clear();
        }

        public void Dispose()
        {
            DespawnAll();
            foreach (var pool in _pools.Values) pool.Clear();
            _pools.Clear();
            _callbacks.Clear();
        }

        private void Release(GameObject go, ObjectPool<GameObject> pool)
        {
            foreach (var callback in _callbacks[go]) callback.OnDespawn();
            pool.Release(go);
        }

        private ObjectPool<GameObject> GetPool(GameObject prefab)
        {
            if (_pools.TryGetValue(prefab, out var pool)) return pool;

            var container = new GameObject($"Pool - {prefab.name}").transform;
            container.SetParent(_root, false);
            pool = new ObjectPool<GameObject>(
                createFunc: () =>
                {
                    var go = Object.Instantiate(prefab, container);
                    go.name = prefab.name;
                    go.SetActive(false);
                    _callbacks[go] = go.GetComponentsInChildren<IPoolable>(true);
                    return go;
                },
                actionOnRelease: go =>
                {
                    go.SetActive(false);
                    go.transform.SetParent(container, false);
                },
                actionOnDestroy: go =>
                {
                    _callbacks.Remove(go);
                    Object.Destroy(go);
                },
                collectionCheck: false);
            _pools.Add(prefab, pool);
            return pool;
        }
    }
}
