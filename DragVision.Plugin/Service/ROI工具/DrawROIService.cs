using DragVision.Controls;
using DragVision.Plugin.Dialog.ROI工具;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;

namespace DragVision.Plugin.Service.ROI工具
{
    /// <summary>
    /// 绘制ROI服务类
    /// 用于在图像上绘制感兴趣区域(ROI)
    /// </summary>
    [Category("ROI工具")]
    [DisplayName("绘制ROI")]
    public class DrawROIService : BasePluginService
    {
        /// <summary>
        /// 显示插件窗口
        /// </summary>
        /// <param name="node">流程节点</param>
        public override void ShowPluginWindow(FlowNode node)
        {
            FrmDrawROI frm = new FrmDrawROI(node);
            frm.ShowDialog();
        }

        /// <summary>
        /// 运行绘制ROI过程
        /// </summary>
        public override void RunProcess()
        {
            // TODO: 实现绘制ROI逻辑
            // 这里应该包含绘制ROI的代码
            // 需要从节点参数中获取输入图像
            throw new NotImplementedException("绘制ROI功能尚未实现");
        }
    }
}
