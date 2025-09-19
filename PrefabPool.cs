using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnityUtilScripts
{
    /// <summary>
    /// PrefabPool 是一个通用的对象池管理器，用于复用 GameObject 实例，避免频繁 Instantiate/Destroy 的性能开销。
    /// 每个池子对应一个 prefab，可以按名称管理多个池子。
    /// 适用于子弹、特效、NPC 等需要频繁生成和销毁的对象。
    /// </summary>
    public class PrefabPool
    {
        /// <summary>
        /// 全局对象池字典，按池名称管理多个对象池。
        /// </summary>
        public static Dictionary<string, PrefabPool> s_Pools = new Dictionary<string, PrefabPool>();

        private string _poolName;              // 池子的名称
        private GameObject _prefab;            // 池子对应的 prefab
        private List<GameObject> _pool;        // 空闲对象列表
        private List<GameObject> _useList;     // 正在使用的对象列表

        /// <summary>
        /// 当前池子对应的 prefab，只读属性。
        /// </summary>
        public GameObject Prefab => _prefab;

        /// <summary>
        /// 当前正在使用的对象列表。
        /// </summary>
        public List<GameObject> UseList => _useList;

        private PrefabPool() { }

        /// <summary>
        /// 初始化对象池
        /// </summary>
        /// <param name="poolName">池子名称</param>
        /// <param name="prefab">对应的 prefab</param>
        private void Init(string poolName, GameObject prefab)
        {
            _pool = ListPool<GameObject>.Get();
            _useList = ListPool<GameObject>.Get();
            _prefab = prefab;
            _poolName = poolName;
        }

        /// <summary>
        /// 根据名称获取已经存在的对象池
        /// </summary>
        /// <param name="poolName">池子名称</param>
        /// <returns>对应的 PrefabPool，如果不存在返回 null</returns>
        public static PrefabPool Get(string poolName)
        {
            if (!string.IsNullOrEmpty(poolName) && s_Pools.TryGetValue(poolName, out var prefabPool))
            {
                return prefabPool;
            }
            return null;
        }

        /// <summary>
        /// 创建一个对象池，如果同名池子已存在则直接返回该池
        /// </summary>
        /// <param name="prefab">对象池的 prefab</param>
        /// <param name="poolName">池子名称，可选</param>
        /// <returns>PrefabPool 实例</returns>
        public static PrefabPool Create(GameObject prefab, string poolName = null)
        {
            if (prefab == null) return null;

            if (!string.IsNullOrEmpty(poolName) && s_Pools.TryGetValue(poolName, out var prefabPool))
            {
                return prefabPool;
            }

            var pool = new PrefabPool();
            pool.Init(poolName, prefab);

            if (!string.IsNullOrEmpty(poolName))
            {
                s_Pools.Add(poolName, pool);
            }

            return pool;
        }

        /// <summary>
        /// 从池中获取一个对象，如果没有空闲对象则 Instantiate 新对象
        /// </summary>
        /// <param name="parent">对象父物体，可选</param>
        /// <returns>获取到的 GameObject</returns>
        public GameObject Get(Transform parent = null)
        {
            if (_prefab == null) return null;

            GameObject go = null;
            if (_pool.Count > 0)
            {
                go = _pool[0];
                _pool.RemoveAt(0);
            }
            else
            {
                go = GameObject.Instantiate(_prefab);
            }

            go.transform.parent = parent;
            go.transform.localScale = Vector3.one;
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.SetActive(true);
            go.transform.SetAsLastSibling();
            _useList.Add(go);

            return go;
        }

        /// <summary>
        /// 回收单个对象到池中，将对象设置为非激活
        /// </summary>
        /// <param name="go">需要回收的对象</param>
        public void Recycle(GameObject go)
        {
            if (go != null)
            {
                go.SetActive(false);
                _pool.Add(go);
                _useList.Remove(go);
            }
        }

        /// <summary>
        /// 回收所有正在使用的对象
        /// </summary>
        public void RecycleUseList()
        {
            foreach (var go in _useList)
            {
                if (go != null)
                {
                    go.SetActive(false);
                    _pool.Add(go);
                }
            }
            _useList.Clear();
        }

        /// <summary>
        /// 销毁对象池，包括空闲对象和正在使用对象，并释放引用
        /// </summary>
        public void Destroy()
        {
            foreach (var go in _pool)
            {
                if (go != null)
                {
                    GameObject.Destroy(go);
                }
            }
            _pool.Clear();

            foreach (var go in _useList)
            {
                if (go != null)
                {
                    GameObject.Destroy(go);
                }
            }
            _useList.Clear();

            ListPool<GameObject>.Release(_pool);
            ListPool<GameObject>.Release(_useList);

            s_Pools.Remove(_poolName);

            _pool = null;
            _useList = null;
            _prefab = null;
            _poolName = null;
        }
    }
}
