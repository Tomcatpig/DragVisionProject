using DragVision.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DragVision.Plugin.Params.Blob分析工具
{
    /// <summary>
    /// 膨胀参数类
    /// 用于存储和管理膨胀操作的相关配置参数
    /// </summary>
    [DragVision.Attributes.Name("膨胀")]
    public class DilationParam : ParamInterface
    {
        /// <summary>
        /// 结构元素半径
        /// </summary>
        public double Radius { get; set; } = 1.5;

        /// <summary>
        /// 构造函数
        /// </summary>
        public DilationParam()
        {
            Radius = 1.5;
        }
    }
}