using DragVision.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DragVision.Plugin.Params.Blob分析工具
{
    /// <summary>
    /// 腐蚀参数类
    /// 用于存储和管理腐蚀操作的相关配置参数
    /// </summary>
    [DragVision.Attributes.Name("腐蚀")]
    public class ErosionParam : ParamInterface
    {
        /// <summary>
        /// 结构元素半径
        /// </summary>
        public double Radius { get; set; } = 1.5;

        /// <summary>
        /// 构造函数
        /// </summary>
        public ErosionParam()
        {
            Radius = 1.5;
        }
    }
}