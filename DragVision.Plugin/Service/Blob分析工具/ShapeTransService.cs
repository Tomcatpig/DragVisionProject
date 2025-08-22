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
    /// 形状变换服务类
    /// 用于对图像区域进行形状变换操作
    /// </summary>
    [Category("Blob分析工具")]
    [DisplayName("形状变换")]
    public class ShapeTransService : BasePluginService
    {
        /// <summary>
        /// 显示插件窗口
        /// </summary>
        /// <param name="node">流程节点</param>
        public override void ShowPluginWindow(FlowNode node)
        {
            // 显示形状变换配置窗口
            var frm = new DragVision.Plugin.Dialog.Blob分析工具.FrmShapeTrans(node);
            frm.ShowDialog();
        }

        /// <summary>
        /// 运行形状变换过程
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
                string shapeType = "convex"; // 默认形状类型
                if (node.Tag is Dictionary<string, object> param && param.ContainsKey("ShapeType"))
                {
                    shapeType = param["ShapeType"].ToString();
                }
                
                // 执行形状变换操作
                HObject transformedRegion;
                HOperatorSet.ShapeTrans(node.InputParam.RegionParam, out transformedRegion, shapeType);
                
                // 设置输出参数
                node.OutputParam.RegionParam = transformedRegion;
                node.OutputParam.ImageParam = node.InputParam.ImageParam;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"形状变换操作执行失败: {ex.Message}", ex);
            }
        }
    }
}