using DragVision.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DragVision.Plugin.Params.Blob分析工具
{
    /// <summary>
    /// 形状变换参数类
    /// 用于存储和管理形状变换操作的相关配置参数
    /// </summary>
    [DragVision.Attributes.Name("形状变换")]
    public class ShapeTransParam : ParamInterface
    {
        /// <summary>
        /// 形状类型
        /// </summary>
        public string ShapeType { get; set; } = "convex";

        /// <summary>
        /// 构造函数
        /// </summary>
        public ShapeTransParam()
        {
            ShapeType = "convex";
        }
    }
}