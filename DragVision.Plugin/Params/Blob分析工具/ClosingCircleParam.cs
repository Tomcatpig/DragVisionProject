using DragVision.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DragVision.Plugin.Params.Blob分析工具
{
    /// <summary>
    /// 闭运算(圆形)参数类
    /// 用于存储和管理闭运算(圆形)的相关配置参数
    /// </summary>
    [DragVision.Attributes.Name("闭运算(圆形)")]
    public class ClosingCircleParam:ParamInterface
    {
        /// <summary>
        /// 结构元素半径
        /// </summary>
        public double Radius { get; set; } = 1;

        /// <summary>
        /// 构造函数
        /// </summary>
        public ClosingCircleParam()
        {
            Radius = 1;
        }
    }
}