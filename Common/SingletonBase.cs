using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    /// <summary>
    /// 通用单例基类。
    /// 继承后可通过 <c>Instance</c> 获取当前类型的唯一实例。
    /// </summary>
    /// <typeparam name="T">需要实现单例模式的类型，并且必须提供无参构造函数。</typeparam>
    public class SingletonBase<T> where T : new()
    {
        private static T _instance;

        /// <summary>
        /// 获取当前类型的单例实例；首次访问时自动创建。
        /// </summary>
        public static T Instance
        {
            get
            {
                if(_instance == null)
                    _instance = new T();
                return _instance;
            }
        }
    }
}
