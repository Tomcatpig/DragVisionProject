using DragVision.Controls;
using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DragVision.Attributes;

namespace DragVision.Plugin.Params.模版匹配
{
    /// <summary>
    /// 创建形状模板参数类
    /// 用于存储和管理创建形状模板的相关配置参数
    /// </summary>
    [DragVision.Attributes.Name("创建形状模板")]
    public class CreateShapeModelParam : ParamInterface
    {
        /// <summary>
        /// 模板句柄
        /// </summary>
        public HShapeModel HandleParam { get; set; }

        /// <summary>
        /// 模板区域
        /// </summary>
        public HObject ModelRegion { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public CreateShapeModelParam()
        {
            HandleParam = null;
            ModelRegion = null;
        }
    }
}