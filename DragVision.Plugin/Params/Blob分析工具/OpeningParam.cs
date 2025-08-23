using DragVision.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DragVision.Plugin.Params.Blob分析工具
{
    /// <summary>
    /// 开运算参数类
    /// 用于存储和管理开运算的相关配置参数
    /// </summary>
    [DragVision.Attributes.Name("开运算(圆形)")]
    public class OpeningParam : ParamInterface
    {
        /// <summary>
        /// 结构元素类型
        /// </summary>
        public string ElementType { get; set; } = "circle";

        /// <summary>
        /// 构造函数
        /// </summary>
        public OpeningParam()
        {
            ElementType = "circle";
        }
    }
}