using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;

/*
 * EventManager.cs
 * --------------------------
 * 简要介绍：
 * 这是一个全局事件总线（Event Bus）实现，用于在 Unity 项目中注册、触发和管理事件。
 * 使用单例模式（Instance），跨场景有效，支持多订阅者和类型安全。
 * 每种事件用其类类型 T 作为 Key，事件类型必须是 class。
 *
 * 功能：
 * 1. AddHandler<T>(Action<T> handler)       -> 注册事件回调
 * 2. RemoveHandler<T>(Action<T> handler)    -> 移除事件回调
 * 3. TriggerEvent<T>(T eventData)           -> 触发事件
 * 4. ClearHandlers<T>()                     -> 清除指定事件类型的回调
 * 5. ClearAllHandlers()                     -> 清除所有事件回调
 *
 * 调用示例：
 *
 * // 1. 定义事件类
 * public class PlayerHitEvent
 * {
 *     public string PlayerName;
 *     public int HP;
 * }
 *
 * // 2. 注册事件
 * void OnEnable()
 * {
 *     EventManager.Instance.AddHandler<PlayerHitEvent>(OnPlayerHit);//注册
 * }
 *
 * void OnDisable()
 * {
 *     EventManager.Instance.RemoveHandler<PlayerHitEvent>(OnPlayerHit);//不要忘了移除
 * }
 *
 * void OnPlayerHit(PlayerHitEvent e)
 * {
 *     Debug.Log($"玩家 {e.PlayerName} 受伤，HP={e.HP}");
 * }
 *
 * // 3. 触发事件
 * var evt = new PlayerHitEvent { PlayerName = "Alice", HP = 80 };
 * EventManager.Instance.TriggerEvent(evt);
 *
 */


namespace UnityUtilScripts
{
    /// <summary>
    /// 事件管理器，处理事件注册和分发
    /// </summary>
    public class EventManager : MonoBehaviour
    {
        #region 单例实现

        private static EventManager _instance;

        /// <summary>
        /// 获取EventManager实例
        /// </summary>
        public static EventManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    // 查找场景中是否已存在实例
                    _instance = FindObjectOfType<EventManager>();

                    // 如果场景中不存在，则创建新的实例
                    if (_instance == null)
                    {
                        GameObject go = new GameObject("EventManager");
                        _instance = go.AddComponent<EventManager>();
                        DontDestroyOnLoad(go);
                    }
                }

                return _instance;
            }
        }

        public void Init()
        {
            // 确保只有一个实例
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        #endregion

        #region 事件处理

        // 存储事件处理器的字典
        private readonly Dictionary<Type, List<Delegate>> _eventHandlers = new Dictionary<Type, List<Delegate>>();

        /// <summary>
        /// 添加事件处理器
        /// </summary>
        /// <typeparam name="T">事件类型</typeparam>
        /// <param name="handler">事件处理器</param>
        public void AddHandler<T>(Action<T> handler) where T : class
        {
            Type eventType = typeof(T);

            // 如果事件类型不存在，创建新的列表
            if (!_eventHandlers.ContainsKey(eventType))
            {
                _eventHandlers[eventType] = new List<Delegate>();
            }

            // 添加处理器
            _eventHandlers[eventType].Add(handler);
        }

        /// <summary>
        /// 移除事件处理器
        /// </summary>
        /// <typeparam name="T">事件类型</typeparam>
        /// <param name="handler">事件处理器</param>
        public void RemoveHandler<T>(Action<T> handler) where T : class
        {
            Type eventType = typeof(T);

            // 如果事件类型不存在，直接返回
            if (!_eventHandlers.ContainsKey(eventType))
            {
                return;
            }

            // 移除处理器
            _eventHandlers[eventType].Remove(handler);

            // 如果列表为空，移除事件类型
            if (_eventHandlers[eventType].Count == 0)
            {
                _eventHandlers.Remove(eventType);
            }
        }

        /// <summary>
        /// 触发事件
        /// </summary>
        /// <typeparam name="T">事件类型</typeparam>
        /// <param name="eventData">事件数据</param>
        public void TriggerEvent<T>(T eventData) where T : class
        {
            Type eventType = typeof(T);

            // 如果事件类型不存在，直接返回
            if (!_eventHandlers.ContainsKey(eventType))
            {
                return;
            }

            // 复制处理器列表，防止在遍历过程中修改列表
            List<Delegate> handlers = new List<Delegate>(_eventHandlers[eventType]);

            // 触发所有处理器
            foreach (Delegate handler in handlers)
            {
                try
                {
                    // 将处理器转换为正确的类型并调用
                    Action<T> typedHandler = (Action<T>)handler;
                    typedHandler(eventData);
                }
                catch (Exception e)
                {
                    Debug.LogError($"触发事件处理器时出错: {e.Message}");
                }
            }
        }

        /// <summary>
        /// 清除所有事件处理器
        /// </summary>
        public void ClearAllHandlers()
        {
            _eventHandlers.Clear();
        }

        /// <summary>
        /// 清除指定类型的事件处理器
        /// </summary>
        /// <typeparam name="T">事件类型</typeparam>
        public void ClearHandlers<T>() where T : class
        {
            Type eventType = typeof(T);

            if (_eventHandlers.ContainsKey(eventType))
            {
                _eventHandlers.Remove(eventType);
            }
        }

        #endregion
    }
}