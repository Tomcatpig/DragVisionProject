using DragVision.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using DragVision.Plugin.Params.Blob分析工具;
using DragVision.Plugin.Dialog.Blob分析工具;
using DragVision.Shared;

namespace DragVision.Plugin.Service.Blob分析工具
{
    /// <summary>
    /// 闭运算(圆形)服务类
    /// 用于对图像进行闭运算操作(先膨胀再腐蚀)
    /// </summary>
    [Category("Blob分析工具")]
    [DisplayName("闭运算(圆形)")]
    public class ClosingCircleService : BasePluginService
    {

        public ParamInterface ClosingCircleParam = new ClosingCircleParam();


        /// <summary>
        /// 显示插件窗口
        /// </summary>
        /// <param name="node">流程节点</param>
        public override void ShowPluginWindow(FlowNode node)
        {
            // 显示闭运算配置窗口
            var frm = new FrmClosingCircle(node, ClosingCircleParam);
            if (frm.ShowDialog() == DialogResult.OK) { 
                ClosingCircleParam = frm.closingCircleParam;
                MessageBox.Show("闭运算参数已更新");
            }         
        }

        /// <summary>
        /// 运行闭运算过程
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
                
                // 执行腐蚀操作
                HObject closingRegion;
                HOperatorSet.Erosion1(dilationRegion, structElement, out closingRegion, 1);
                
                // 设置输出参数
                node.OutputParam.RegionParam = closingRegion;
                node.OutputParam.ImageParam = node.InputParam.ImageParam;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"闭运算操作执行失败: {ex.Message}", ex);
            }
        }
    }
}