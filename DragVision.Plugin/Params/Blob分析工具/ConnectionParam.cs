using DragVision.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DragVision.Plugin.Params.Blob分析工具
{
    /// <summary>
    /// 区域连接参数类
    /// 用于存储和管理区域连接操作的相关配置参数
    /// </summary>
    [DragVision.Attributes.Name("区域连接")]
    public class ConnectionParam : ParamInterface
    {
        /// <summary>
        /// 连接长度
        /// </summary>
        public int Length { get; set; } = 10;

        /// <summary>
        /// 构造函数
        /// </summary>
        public ConnectionParam()
        {
            Length = 10;
        }
    }
}