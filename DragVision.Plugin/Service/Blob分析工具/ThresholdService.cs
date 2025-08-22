using DragVision.Controls;
using DragVision.Plugin.Dialog.Blob分析工具;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;

namespace DragVision.Plugin.Service.Blob分析工具
{
    /// <summary>
    /// 二值化服务类
    /// 用于将图像转换为二值图像
    /// </summary>
    [Category("Blob分析工具")]
    [DisplayName("二值化")]
    public class ThresholdService : BasePluginService
    {
        /// <summary>
        /// 显示插件窗口
        /// </summary>
        /// <param name="node">流程节点</param>
        public override void ShowPluginWindow(FlowNode node)
        {
            FrmThreshold frm = new FrmThreshold(node);
            frm.ShowDialog();
        }

        /// <summary>
        /// 运行二值化过程
        /// </summary>
        public override void RunProcess()
        {
            // TODO: 实现二值化逻辑
            // 这里应该包含执行二值化操作的代码
            // 需要从节点参数中获取输入图像和阈值参数
            throw new NotImplementedException("二值化功能尚未实现");
        }
    }
}
