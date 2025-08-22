using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DragVision.Plugin
{
    /// <summary>
    /// 插件信息类
    /// 用于存储插件的类别和名称
    /// </summary>
    public class PluginInfo
    {
        /// <summary>
        /// 插件类别
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// 插件名称
        /// </summary>
        public string Name { get; set; }
    }
}