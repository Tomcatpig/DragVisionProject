using DragVision.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DragVision.Plugin.Params.图像采集工具
{
    /// <summary>
    /// 本地图像集合参数类
    /// 用于存储和管理本地图像采集的相关配置参数
    /// </summary>
    [DragVision.Attributes.Name("本地图片读取")]
    public class LocalImageCollectionParam:ParamInterface
    {
        /// <summary>
        /// 单张图像路径
        /// </summary>
        public string SingleImagePath { get; set; } = string.Empty;

        /// <summary>
        /// 构造函数
        /// </summary>
        public LocalImageCollectionParam()
        {
            SingleImagePath = string.Empty;
        }
    }
}