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
    /// 连接操作服务类
    /// 用于对区域进行连接操作
    /// </summary>
    [Category("Blob分析工具")]
    [DisplayName("区域连接")]
    public class ConnectionService : BasePluginService
    {
        /// <summary>
        /// 显示插件窗口
        /// </summary>
        /// <param name="node">流程节点</param>
        public override void ShowPluginWindow(FlowNode node)
        {
            FrmConnection frm = new FrmConnection(node);
            frm.ShowDialog();
        }

        /// <summary>
        /// 运行连接操作过程
        /// </summary>
        public override void RunProcess()
        {
            // TODO: 实现区域连接逻辑
            // 这里应该包含执行区域连接操作的代码
            // 需要从节点参数中获取输入区域和连接参数
            throw new NotImplementedException("区域连接功能尚未实现");
        }
    }
}