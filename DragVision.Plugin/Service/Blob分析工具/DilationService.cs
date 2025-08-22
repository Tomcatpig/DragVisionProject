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
    /// 膨胀服务类
    /// 用于对图像进行膨胀操作
    /// </summary>
    [Category("Blob分析工具")]
    [DisplayName("膨胀")]
    public class DilationService : BasePluginService
    {
        /// <summary>
        /// 显示插件窗口
        /// </summary>
        /// <param name="node">流程节点</param>
        public override void ShowPluginWindow(FlowNode node)
        {
            FrmDilation frm = new FrmDilation(node);
            frm.ShowDialog();
        }

        /// <summary>
        /// 运行膨胀过程
        /// </summary>
        public override void RunProcess()
        {
            // 获取流程节点
            FlowNode node = PluginFactory.CurrentNode;
            if (node == null)
            {
                throw new InvalidOperationException("未能获取到当前流程节点");
            }
            
            // 检查输入区域是否存在
            if (node.InputParam.RegionParam == null)
            {
                throw new InvalidOperationException("输入区域为空，请确认前序步骤是否正确执行");
            }
            
            try
            {
                // 获取参数
                double radius = 1.5; // 默认半径
                if (node.Tag is Dictionary<string, object> param && param.ContainsKey("Radius"))
                {
                    radius = Convert.ToDouble(param["Radius"]);
                }
                
                // 生成圆形结构元素
                HObject structElement;
                HOperatorSet.GenCircle(out structElement, 0, 0, radius);
                
                // 执行膨胀操作
                HObject dilationRegion;
                HOperatorSet.Dilation1(node.InputParam.RegionParam, structElement, out dilationRegion, 1);
                
                // 设置输出参数
                node.OutputParam.RegionParam = dilationRegion;
                node.OutputParam.ImageParam = node.InputParam.ImageParam;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"膨胀操作执行失败: {ex.Message}", ex);
            }
        }
    }
}
