using DragVision.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;

namespace DragVision.Plugin.Params.ROI工具
{
    /// <summary>
    /// 绘制ROI参数类
    /// 用于存储和管理绘制ROI的相关配置参数
    /// </summary>
    [DragVision.Attributes.Name("绘制ROI")]
    public class DrawROIParam : ParamInterface
    {
        /// <summary>
        /// ROI类型
        /// </summary>
        public string ROIType { get; set; } = "rectangle1";

        /// <summary>
        /// ROI参数数组
        /// </summary>
        public HTuple ROIPara { get; set; } = new HTuple();

        /// <summary>
        /// 构造函数
        /// </summary>
        public DrawROIParam()
        {
            ROIType = "rectangle1";
            ROIPara = new HTuple();
        }
    }
}