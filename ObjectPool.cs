using System;
using System.Collections;
using System.Collections.Generic;

/*
 * SkierFramework 对象池系统
 *
 * 功能：
 * 1. ObjectPool<T>       ：用于自定义类或结构体对象的复用，避免频繁创建和销毁。
 * 2. ListPool<T>         ：专门管理 List<T> 对象，自动清空列表并复用，减少 GC 压力。
 * 3. DictionaryPool<K,V> ：专门管理 Dictionary<K,V> 对象，自动清空字典并复用，减少 GC 压力。
 * 4. Pool.AllPool        ：存储所有池子，可一次性释放全部池子。
 *
 * 使用方式：
 * 不用手动新建直接调用
 * 1. 普通对象池
 * MyClass obj = ObjectPool<MyClass>.Get();   // 从池子获取对象
 * ObjectPool<MyClass>.Release(obj);         // 使用完成后归还池子
 *
 * 2. List 池
 * List<int> list = ListPool<int>.Get();     // 从池子获取列表
 * list.Add(1);
 * list.Add(2);
 * ListPool<int>.Release(list);              // 使用完成后归还池子，自动清空列表
 *
 * 3. Dictionary 池
 * Dictionary<string,int> dict = DictionaryPool<string,int>.Get(); // 获取字典
 * dict["Alice"] = 10;
 * DictionaryPool<string,int>.Release(dict);                       // 使用完成后归还池子，自动清空字典
 *
 * 4. 释放所有池子
 * Pool.ReleaseAll(); // 清空所有对象池
 */


namespace UnityUtilScripts
{
    public static class Pool
    {
        public readonly static List<PoolBase> AllPool = new List<PoolBase>();

        public static void ReleaseAll()
        {
            foreach (var pool in AllPool)
            {
                pool.Dispose();
            }
            AllPool.Clear();
        }
    }

    public interface IObject
    {
        void OnRelease();
    }

    public interface PoolBase
    {
        void Dispose();
    }

    public class ObjectPool<T> : PoolBase where T : new()
    {
        private static ObjectPool<T> Instance;

        private Stack<T> _pool;

        private ObjectPool() { }


        private static void Init()
        {
            if (Instance == null)
            {
                Instance = new ObjectPool<T>();
                Instance._pool = new Stack<T>();
                Pool.AllPool.Add(Instance);
            }
        }

        public static T Get()
        {
            Init();

            if (Instance._pool.Count > 0)
            {
                return Instance._pool.Pop();
            }
            else
            {
                return new T();
            }
        }

        public static void Release(T obj)
        {
            if (obj == null || Instance == null) return;

            if (obj is IObject interfac)
            {
                interfac.OnRelease();
            }
            Instance._pool.Push(obj);
        }

        public void Dispose()
        {
            if (Instance != null)
            {
                if (Instance._pool != null)
                {
                    Instance._pool.Clear();
                    Instance._pool = null;
                }
                Instance = null;
            }
        }
    }

    public class ListPool<T> : PoolBase
    {
        private static ListPool<T> Instance;

        private Stack<List<T>> _pool;

        private ListPool() { }

        private static void Init()
        {
            if (Instance == null)
            {
                Instance = new ListPool<T>();
                Instance._pool = new Stack<List<T>>();
                Pool.AllPool.Add(Instance);
            }
        }

        public static List<T> Get()
        {
            Init();

            if (Instance._pool.Count > 0)
            {
                return Instance._pool.Pop();
            }
            else
            {
                return new List<T>();
            }
        }

        public static void Release(List<T> list)
        {
            if (list == null || Instance == null) return;
            list.Clear();
            Instance._pool.Push(list);
        }

        public void Dispose()
        {
            if (Instance != null)
            {
                if (Instance._pool != null)
                {
                    Instance._pool.Clear();
                    Instance._pool = null;
                }
                Instance = null;
            }
        }
    }

    public class DictionaryPool<Key, Value> : PoolBase
    {
        private static DictionaryPool<Key, Value> Instance;

        private Stack<Dictionary<Key, Value>> _pool;

        private DictionaryPool() { }

        private static void Init()
        {
            if (Instance == null)
            {
                Instance = new DictionaryPool<Key, Value>();
                Instance._pool = new Stack<Dictionary<Key, Value>>();
                Pool.AllPool.Add(Instance);
            }
        }

        public static Dictionary<Key, Value> Get()
        {
            Init();

            if (Instance._pool.Count > 0)
            {
                return Instance._pool.Pop();
            }
            else
            {
                return new Dictionary<Key, Value>();
            }
        }

        public static void Release(Dictionary<Key, Value> dict)
        {
            if (dict == null || Instance == null) return;
            dict.Clear();
            Instance._pool.Push(dict);
        }

        public void Dispose()
        {
            if (Instance != null)
            {
                if (Instance._pool != null)
                {
                    Instance._pool.Clear();
                    Instance._pool = null;
                }
                Instance = null;
            }
        }
    }
}
