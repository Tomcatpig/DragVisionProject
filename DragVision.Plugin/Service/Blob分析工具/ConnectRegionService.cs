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
    /// 连通区域服务类
    /// 用于对二值图像进行连通区域分析
    /// </summary>
    [Category("Blob分析工具")]
    [DisplayName("连通区域分析")]
    public class ConnectRegionService : BasePluginService
    {
        /// <summary>
        /// 显示插件窗口
        /// </summary>
        /// <param name="node">流程节点</param>
        public override void ShowPluginWindow(FlowNode node)
        {
            FrmConnectRegion frm = new FrmConnectRegion(node);
            frm.ShowDialog();
        }

        /// <summary>
        /// 运行连通区域分析过程
        /// </summary>
        public override void RunProcess()
        {
            // TODO: 实现连通区域分析逻辑
            // 这里应该包含执行连通区域分析操作的代码
            // 需要从节点参数中获取输入区域和分析参数
            throw new NotImplementedException("连通区域分析功能尚未实现");
        }
    }
}