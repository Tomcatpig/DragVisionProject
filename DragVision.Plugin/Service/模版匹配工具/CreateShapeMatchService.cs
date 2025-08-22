using DragVision.Controls;
using DragVision.Plugin.Dialog.模版匹配工具;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;

namespace DragVision.Plugin.Service.模版匹配工具
{
    /// <summary>
    /// 创建形状模板服务类
    /// 用于从图像中创建形状模板以供后续匹配使用
    /// </summary>
    [Category("模版匹配工具")]
    [DisplayName("创建形状模板")]
    public class CreateShapeMatchService : BasePluginService
    {
        /// <summary>
        /// 显示插件窗口
        /// </summary>
        /// <param name="node">流程节点</param>
        public override void ShowPluginWindow(FlowNode node)
        {
            FrmCreateShapeMatchService frm = new FrmCreateShapeMatchService(node);
            frm.ShowDialog();
        }

        /// <summary>
        /// 运行创建形状模板过程
        /// </summary>
        public override void RunProcess()
        {
            // TODO: 实现创建形状模板逻辑
            // 这里应该包含创建形状模板的代码
            // 需要从节点参数中获取输入图像和ROI区域
            throw new NotImplementedException("创建形状模板功能尚未实现");
        }
    }
}
