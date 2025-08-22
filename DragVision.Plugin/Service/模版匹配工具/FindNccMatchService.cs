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
    /// 查找NCC模板匹配服务类
    /// 用于在图像中查找预定义的NCC模板
    /// </summary>
    [Category("模版匹配工具")]
    [DisplayName("查找NCC模板匹配")]
    public class FindNccMatchService : BasePluginService
    {
        /// <summary>
        /// 显示插件窗口
        /// </summary>
        /// <param name="node">流程节点</param>
        public override void ShowPluginWindow(FlowNode node)
        {
            using (var frm = new DragVision.Plugin.Dialog.模版匹配工具.FrmFindNccMatchService(node))
            {
                frm.ShowDialog();
            }
        }

        /// <summary>
        /// 运行查找NCC模板匹配过程
        /// </summary>
        public override void RunProcess()
        {
            // TODO: 实现查找NCC模板匹配逻辑
            // 这里应该包含查找NCC模板匹配的代码
            // 需要从节点参数中获取输入图像和模板参数
            throw new NotImplementedException("查找NCC模板匹配功能尚未实现");
        }
    }
}
