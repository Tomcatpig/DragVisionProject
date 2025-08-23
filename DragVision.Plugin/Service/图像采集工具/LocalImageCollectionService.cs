using DragVision.Controls;
using DragVision.Plugin.Dialog.图像采集工具;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using System.IO;
using DragVision.Plugin.Params;
using DragVision.Plugin.Params.图像采集工具;

namespace DragVision.Plugin.Service.图像采集工具
{
    /// <summary>
    /// 本地图片读取服务类
    /// 用于从本地文件系统读取图片
    /// </summary>
    [Category("图像采集工具")]
    [DisplayName("本地图片读取")]
    public class LocalImageCollectionService : BasePluginService
    {

        /// <summary>
        /// 显示插件窗口，若用户确认操作则更新本地图片读取参数
        /// </summary>
        /// <param name="node">流程节点</param>
        public override void ShowPluginWindow(FlowNode node)
        {
            // 创建本地图片采集窗口实例，传入流程节点和当前本地图片读取参数
            FrmLocalImageCollect frm = new FrmLocalImageCollect(node,  node.ParamInterface);
            // 显示模态对话框
            frm.ShowDialog();
        }

        /// <summary>
        /// 运行本地图片读取过程
        /// </summary>
        public override void RunProcess()
        {
            // TODO: 实现本地图片读取逻辑
            // 这里应该包含从指定路径读取图像的代码
            throw new NotImplementedException("本地图片读取功能尚未实现");
        }
    }
}