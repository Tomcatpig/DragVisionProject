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
    /// 查找NCC模板匹配参数
    /// </summary>
    [DragVision.Attributes.Name("查找NCC模板匹配")]
    public class FindNccMatchParam:ParamInterface
    {
        /// <summary>
        /// 模板句柄
        /// </summary>
        public HNCCModel HandleParam { get; set; }

        private double minScore;

        /// <summary>
        /// 最小分数
        /// </summary>
        public double MinScore
        {
            get { return minScore; }
            set
            {
                if (value >= 0 && value <= 1)
                {
                    minScore = value;
                }
                else
                {
                    throw new Exception("最小分数必须在0-1之间");
                }
            }
        }

        private int numMatches;

        /// <summary>
        /// 匹配数量
        /// </summary>
        public int NumMatches
        {
            get { return numMatches; }
            set
            {
                if (value >= 0)
                {
                    numMatches = value;
                }
                else
                {
                    throw new Exception("匹配数量必须大于等于0");
                }
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public FindNccMatchParam()
        {
            HandleParam = null;
            MinScore = 0.8;
            NumMatches = 1;
        }
    }
}