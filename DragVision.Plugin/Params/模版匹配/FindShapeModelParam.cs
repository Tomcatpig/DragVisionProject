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
    /// 查找形状模板匹配参数类
    /// 用于存储和管理查找形状模板匹配的相关配置参数
    /// </summary>
    [DragVision.Attributes.Name("查找形状模板匹配")]
    public class FindShapeModelParam : ParamInterface
    {
        /// <summary>
        /// 模板句柄
        /// </summary>
        public HShapeModel HandleParam { get; set; }

        /// <summary>
        /// 最小分数
        /// </summary>
        public double MinScore { get; set; } = 0.8;

        /// <summary>
        /// 匹配数量
        /// </summary>
        public int NumMatches { get; set; } = 1;

        /// <summary>
        /// 构造函数
        /// </summary>
        public FindShapeModelParam()
        {
            HandleParam = null;
            MinScore = 0.8;
            NumMatches = 1;
        }
    }
}