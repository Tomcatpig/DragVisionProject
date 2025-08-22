using DragVision.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using DragVision.Plugin.Dialog.模版匹配工具;

namespace DragVision.Plugin.Service.模版匹配工具
{
    /// <summary>
    /// 创建NCC模板匹配服务类
    /// 用于从图像中创建NCC模板以供后续匹配使用
    /// </summary>
    [Category("模版匹配工具")]
    [DisplayName("创建NCC模板匹配")]
    public class CreateNccMatchService : BasePluginService
    {
        /// <summary>
        /// 显示插件窗口
        /// </summary>
        /// <param name="node">流程节点</param>
        public override void ShowPluginWindow(FlowNode node)
        {
            FrmCreateNccMatchService frm = new FrmCreateNccMatchService(node);
            frm.ShowDialog();
        }

        /// <summary>
        /// 运行创建NCC模板匹配过程
        /// </summary>
        public override void RunProcess()
        {
            // TODO: 实现创建NCC模板匹配逻辑
            // 这里应该包含创建NCC模板匹配的代码
            // 需要从节点参数中获取输入图像和ROI区域
            throw new NotImplementedException("创建NCC模板匹配功能尚未实现");
        }
    }
}
