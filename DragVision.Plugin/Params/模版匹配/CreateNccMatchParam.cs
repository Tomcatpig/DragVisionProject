using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DragVision.Controls;
using HalconDotNet;
using DragVision.Attributes;

namespace DragVision.Plugin.Params.模版匹配
{
    /// <summary>
    /// 创建NCC模板匹配参数类
    /// 用于存储创建NCC模板匹配所需的相关参数
    /// </summary>
    [DragVision.Attributes.Name("创建NCC模板匹配")]
    public class CreateNccMatchParam : ParamInterface
    {
        /// <summary>
        /// NCC模型句柄参数
        /// </summary>
        public HNCCModel HandleParam { get; set; }

        /// <summary>
        /// 模板区域
        /// </summary>
        public HObject ModelRegion { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public CreateNccMatchParam()
        {
            HandleParam = null;
            ModelRegion = null;
        }
    }
}