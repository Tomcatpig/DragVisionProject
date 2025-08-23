using DragVision.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DragVision.Plugin.Params.Blob分析工具
{
    /// <summary>
    /// 转灰度图参数类
    /// 用于存储和管理转灰度图操作的相关配置参数
    /// </summary>
    [DragVision.Attributes.Name("转灰度图")]
    public class ToGrayParam : ParamInterface
    {
        /// <summary>
        /// 转换方法
        /// </summary>
        public string Method { get; set; } = "weighted";

        /// <summary>
        /// 构造函数
        /// </summary>
        public ToGrayParam()
        {
            Method = "weighted";
        }
    }
}