using DragVision.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DragVision.Plugin.Params.Blob分析工具
{
    /// <summary>
    /// 二值化参数类
    /// 用于存储和管理二值化操作的相关配置参数
    /// </summary>
    [DragVision.Attributes.Name("二值化")]
    public class ThresholdParam : ParamInterface
    {
        /// <summary>
        /// 最小阈值
        /// </summary>
        public double MinThreshold { get; set; } = 0.0;

        /// <summary>
        /// 最大阈值
        /// </summary>
        public double MaxThreshold { get; set; } = 255.0;

        /// <summary>
        /// 构造函数
        /// </summary>
        public ThresholdParam()
        {
            MinThreshold = 0.0;
            MaxThreshold = 255.0;
        }
    }
}