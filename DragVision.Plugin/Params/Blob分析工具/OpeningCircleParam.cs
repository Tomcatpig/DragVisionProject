using DragVision.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DragVision.Plugin.Params.Blob分析工具
{
    /// <summary>
    /// 开运算(圆形)参数类
    /// 用于存储和管理开运算(圆形)的相关配置参数
    /// </summary>
    [DragVision.Attributes.Name("开运算(圆形)")]
    public class OpeningCircleParam : ParamInterface
    {
        /// <summary>
        /// 结构元素半径
        /// </summary>
        public double Radius { get; set; } = 1.5;

        /// <summary>
        /// 构造函数
        /// </summary>
        public OpeningCircleParam()
        {
            Radius = 1.5;
        }
    }
}