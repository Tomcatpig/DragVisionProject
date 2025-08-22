using DragVision.Controls;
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
    /// 腐蚀服务类
    /// 用于对图像进行腐蚀操作
    /// </summary>
    [Category("Blob分析工具")]
    [DisplayName("腐蚀")]
    public class ErosionService : BasePluginService
    {
        /// <summary>
        /// 显示插件窗口
        /// </summary>
        /// <param name="node">流程节点</param>
        public override void ShowPluginWindow(FlowNode node)
        {
            
        }

        /// <summary>
        /// 运行腐蚀过程
        /// </summary>
        public override void RunProcess()
        {
            // TODO: 实现腐蚀逻辑
            // 这里应该包含腐蚀操作的代码
            // 需要从节点参数中获取输入图像
            throw new NotImplementedException("腐蚀功能尚未实现");
        }
    }
}
