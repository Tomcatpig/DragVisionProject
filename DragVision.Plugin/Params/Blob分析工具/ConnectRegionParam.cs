using DragVision.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DragVision.Plugin.Params.Blob分析工具
{
    /// <summary>
    /// 连通区域参数类
    /// 用于存储和管理连通区域分析的相关配置参数
    /// </summary>
    [DragVision.Attributes.Name("区域连接")]
    public class ConnectRegionParam : ParamInterface
    {
        /// <summary>
        /// 最小区域面积
        /// </summary>
        public int MinArea { get; set; } = 10;

        /// <summary>
        /// 最大区域面积
        /// </summary>
        public int MaxArea { get; set; } = 10000;

        /// <summary>
        /// 构造函数
        /// </summary>
        public ConnectRegionParam()
        {
            MinArea = 10;
            MaxArea = 10000;
        }
    }
}