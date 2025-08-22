using DragVision.Controls;
using DragVision.Plugin.Dialog.图像采集工具;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;

namespace DragVision.Plugin.Service.图像采集工具
{
    /// <summary>
    /// 海康相机图像采集服务类
    /// 用于从海康相机采集图像
    /// </summary>
    [Category("图像采集工具")]
    [DisplayName("海康相机图像采集")]
    public class HKImageCollectionService : BasePluginService
    {
        /// <summary>
        /// 显示插件窗口
        /// </summary>
        /// <param name="node">流程节点</param>
        public override void ShowPluginWindow(FlowNode node)
        {
            FrmHkImageCollect frm = new FrmHkImageCollect(node);
            frm.ShowDialog();
        }

        /// <summary>
        /// 运行图像采集过程
        /// </summary>
        public override void RunProcess()
        {
            // TODO: 实现海康相机图像采集逻辑
            // 这里应该包含与海康相机通信并获取图像的代码
            throw new NotImplementedException("海康相机图像采集功能尚未实现");
        }
    }
}
