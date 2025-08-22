using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DragVision.Controls;
using DragVision.Plugin.Params.Blob分析工具;
using HalconDotNet;

namespace DragVision.Plugin.Dialog.Blob分析工具
{
    /// <summary>
    /// 腐蚀操作对话框
    /// 用于设置和执行图像腐蚀操作
    /// </summary>
    public partial class FrmErosion : Form
    {
        /// <summary>
        /// 流程节点
        /// </summary>
        private FlowNode node;
        
        /// <summary>
        /// 腐蚀后的区域
        /// </summary>
        private HObject erosionRegion;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="node">流程节点</param>
        public FrmErosion(FlowNode node)
        {
            InitializeComponent();
            this.node = node;
            
            // 初始化控件值
            if (node.Tag is ErosionParam param)
            {
                numericRadius.Value = (decimal)param.Radius;
            }
        }
        
        /// <summary>
        /// 执行腐蚀操作
        /// </summary>
        /// <param name="radius">腐蚀半径</param>
        /// <returns>操作是否成功</returns>
        private bool DoErosion(double radius)
        {
            try
            {
                // 检查输入图像是否存在
                if (node.InputParam.RegionParam == null)
                {
                    MessageBox.Show("输入区域为空，请确认前序步骤是否正确执行");
                    return false;
                }
                
                // 生成圆形结构元素
                HObject structElement;
                HOperatorSet.GenCircle(out structElement, 0, 0, radius);
                
                // 执行腐蚀操作
                HOperatorSet.Erosion1(node.InputParam.RegionParam, structElement, out erosionRegion, 1);
                
                // 显示结果
                HWindow hWindow = halconDisplayControl1.GetHWindow();
                hWindow.DispObj(erosionRegion);
                
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"腐蚀操作失败: {ex.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// 执行按钮点击事件
        /// </summary>
        private void btnExecute_Click(object sender, EventArgs e)
        {
            double radius = (double)numericRadius.Value;
            bool result = DoErosion(radius);
            
            if (result)
            {
                // 保存参数
                var param = new ErosionParam
                {
                    Radius = radius
                };
                node.Tag = param;
                
                // 设置输出参数
                node.OutputParam.RegionParam = erosionRegion;
                node.OutputParam.ImageParam = node.InputParam.ImageParam;
                
                // 触发插件视图回调
                PluginFactory.PluginViewAction?.Invoke(new List<HObject>() { erosionRegion });
                
                // 触发插件消息回调
                PluginFactory.PluginMessageAction?.Invoke($"腐蚀操作完成，半径: {radius}");
            }
        }
        
        /// <summary>
        /// 窗体加载事件
        /// </summary>
        private void FrmErosion_Load(object sender, EventArgs e)
        {
            // 显示输入图像
            if (node.InputParam.RegionParam != null)
            {
                HWindow hWindow = halconDisplayControl1.GetHWindow();
                hWindow.DispObj(node.InputParam.RegionParam);
            }
        }
    }
}