using DragVision.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DragVision.Plugin.Params.图像采集工具
{
    /// <summary>
    /// 海康相机图像采集参数类
    /// 用于存储和管理海康相机图像采集的相关配置参数
    /// </summary>
    [DragVision.Attributes.Name("海康相机图像采集")]
    public class HKImageCollectionParam : ParamInterface
    {
        /// <summary>
        /// 相机IP地址
        /// </summary>
        public string CameraIP { get; set; } = string.Empty;

        /// <summary>
        /// 相机端口号
        /// </summary>
        public int Port { get; set; } = 8000;

        /// <summary>
        /// 用户名
        /// </summary>
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// 密码
        /// </summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// 构造函数
        /// </summary>
      
    }
}