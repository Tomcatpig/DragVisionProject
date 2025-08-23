using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DragVision.Attributes
{
    /// <summary>
    /// 用于标识参数类对应插件名称的自定义特性
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class NameAttribute : Attribute
    {
        /// <summary>
        /// 获取或设置插件名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="name">插件名称</param>
        public NameAttribute(string name)
        {
            Name = name;
        }
    }
}