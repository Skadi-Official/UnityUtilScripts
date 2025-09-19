using UnityEngine;

/*
==========================================================
  单例基类封装（Singleton & SingletonMono）
==========================================================

本脚本提供两种常用单例模式的基类封装，方便在 Unity 项目中快速实现全局唯一实例管理。

1. Singleton<T> （纯 C# 单例）
   - 用途：适用于普通工具类、数据管理器、配置类等不依赖 Unity 生命周期的类。
   - 特点：
       • 懒汉式单例，第一次访问 Instance 时创建实例。
       • 支持线程安全（双重锁定）。
       • 可通过 OnInitialize() 在实例创建时执行初始化逻辑。
   - 使用示例：
       public class ConfigManager : Singleton<ConfigManager> { ... }
       ConfigManager.Instance.DoSomething();

2. SingletonMono<T> （Unity MonoBehaviour 单例）
   - 用途：适用于需要挂载在场景中的组件类（例如管理器、UI 控制器、音效管理器）。
   - 特点：
       • 自动创建 GameObject 并挂载组件，如果场景中不存在该组件。
       • 自动设置 DontDestroyOnLoad，保证跨场景唯一性。
       • 支持访问 Unity 生命周期方法（Start, Update, Coroutine 等）。
   - 使用示例：
       public class AudioManager : SingletonMono<AudioManager> { ... }
       AudioManager.Instance.PlayBGM(clip);

使用说明：
- 普通 C# 单例直接继承 Singleton<T>，通过 ClassName.Instance 访问实例。
- MonoBehaviour 单例继承 SingletonMono<T>，通过 ClassName.Instance 访问实例，如场景中不存在会自动创建。
==========================================================
*/

namespace UnityUtilScripts
{
    /// <summary>
    /// 纯 C# 单例基类
    /// </summary>
    /// <typeparam name="T">单例类类型</typeparam>
    public abstract class Singleton<T> where T : new()
    {
        private static T _ServiceContext;
        private static readonly object lockObj = new object();

        /// <summary>
        /// 禁止外部实例化
        /// </summary>
        protected Singleton()
        {
            OnInitialize();
        }

        /// <summary>
        /// 获取唯一实例，双锁定保证线程安全
        /// </summary>
        public static T Instance
        {
            get
            {
                if (_ServiceContext == null)
                {
                    lock (lockObj)
                    {
                        if (_ServiceContext == null)
                        {
                            _ServiceContext = new T();
                        }
                    }
                }
                return _ServiceContext;
            }
        }

        /// <summary>
        /// 实例创建时的初始化方法，可重写
        /// </summary>
        public virtual void OnInitialize() { }

        /// <summary>
        /// 显式初始化方法，可根据需要调用
        /// </summary>
        public void Init() { }
    }

    /// <summary>
    /// Unity MonoBehaviour 单例基类
    /// </summary>
    /// <typeparam name="T">MonoBehaviour 单例类类型</typeparam>
    public class SingletonMono<T> : MonoBehaviour where T : MonoBehaviour
    {
        private static T _instance;

        public static T Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<T>();
                    if (_instance == null)
                    {
                        GameObject singleton = new GameObject();
                        _instance = singleton.AddComponent<T>();
                        singleton.name = typeof(T).ToString();
                        DontDestroyOnLoad(singleton);
                    }
                }
                return _instance;
            }
        }

        /// <summary>
        /// MonoBehaviour 销毁时清空实例
        /// </summary>
        public virtual void OnDestroy()
        {
            _instance = null;
        }
    }
}
