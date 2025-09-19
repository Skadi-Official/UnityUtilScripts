using System;
using System.Collections.Generic;

namespace UnityUtilScripts
{
    /// <summary>
    /// TreeNode 是一个通用的树状数据结构节点。
    /// 
    /// 功能：
    /// 1. 可以存储任意类型数据 (object data)。
    /// 2. 支持通过 id 快速访问子节点 (childs 字典)。
    /// 3. 提供 GetOrAdd 方法自动创建子节点。
    /// 4. 结合对象池管理节点生命周期，减少 GC 和重复实例化开销。
    /// 5. 提供 CleanUp 方法递归清理子树并回收对象。
    /// 
    /// 使用场景：
    /// - 游戏场景管理的节点树
    /// - 分层数据结构管理
    /// - 任意动态增删节点的场景
    /// 
    /// 使用示例：
    /// <code>
    /// // 创建根节点
    /// TreeNode root = ObjectPool<TreeNode>.Get();
    /// root.id = 0;
    /// root.data = "根节点数据";
    ///
    /// // 添加子节点
    /// TreeNode child1 = root.GetOrAdd(1);
    /// child1.data = "子节点1的数据";
    ///
    /// TreeNode child2 = root.GetOrAdd(2);
    /// child2.data = "子节点2的数据";
    ///
    /// // 访问子节点
    /// TreeNode c1 = root.Get(1);
    /// Debug.Log(c1.data); // 输出: 子节点1的数据
    ///
    /// // 清理整棵树
    /// root.CleanUp();
    /// ObjectPool<TreeNode>.Release(root);
    /// </code>
    /// </summary>
    public class TreeNode
    {
        /// <summary>
        /// 子节点字典，key 为子节点 id，value 为子节点对象
        /// </summary>
        public Dictionary<ulong, TreeNode> childs;

        /// <summary>
        /// 当前节点唯一标识
        /// </summary>
        public ulong id;

        /// <summary>
        /// 节点存储的数据，可以是任意类型
        /// </summary>
        public object data;

        /// <summary>
        /// 获取指定 id 的子节点，如果不存在返回 null
        /// </summary>
        /// <param name="id">子节点 id</param>
        /// <returns>对应的子节点或 null</returns>
        public TreeNode Get(ulong id)
        {
            if (childs == null)
            {
                return null;
            }
            childs.TryGetValue(id, out var node);
            return node;
        }

        /// <summary>
        /// 获取指定 id 的子节点，如果不存在则创建新节点并添加到 childs
        /// </summary>
        /// <param name="id">子节点 id</param>
        /// <returns>对应的子节点</returns>
        public TreeNode GetOrAdd(ulong id)
        {
            if (childs == null)
            {
                childs = new Dictionary<ulong, TreeNode>();
            }

            if (!childs.TryGetValue(id, out var node))
            {
                // 从对象池获取一个新节点
                node = ObjectPool<TreeNode>.Get();
                node.id = id;
                childs.Add(id, node);
            }
            return node;
        }

        /// <summary>
        /// 递归清理当前节点及所有子节点
        /// 1. 清理子节点并释放到对象池
        /// 2. 清空 childs 字典
        /// 3. 重置当前节点 id 和 data
        /// </summary>
        public void CleanUp()
        {
            if (childs != null)
            {
                foreach (var item in childs.Values)
                {
                    item.CleanUp();                    // 递归清理子节点
                    ObjectPool<TreeNode>.Release(item); // 释放到对象池
                }
                childs.Clear();
            }
            id = 0;
            data = default;
        }
    }
}
