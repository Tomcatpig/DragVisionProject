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
using HalconDotNet;

namespace DragVision.Plugin.Dialog.Blob分析工具
{
    /// <summary>
    /// 膨胀操作对话框
    /// 用于设置和执行图像膨胀操作
    /// </summary>
    public partial class FrmDilation : Form
    {
        /// <summary>
        /// 流程节点
        /// </summary>
        private FlowNode node;
        
        /// <summary>
        /// 膨胀后的区域
        /// </summary>
        private HObject dilationRegion;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="node">流程节点</param>
        public FrmDilation(FlowNode node)
        {
            InitializeComponent();
            this.node = node;
            
            // 初始化控件值
            if (node.Tag is Dictionary<string, object> param)
            {
                if (param.ContainsKey("Radius") && param["Radius"] is double radius)
                {
                    numericRadius.Value = (decimal)radius;
                }
            }
        }
        
        /// <summary>
        /// 执行膨胀操作
        /// </summary>
        /// <param name="radius">膨胀半径</param>
        /// <returns>操作是否成功</returns>
        private bool DoDilation(double radius)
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
                
                // 执行膨胀操作
                HOperatorSet.Dilation1(node.InputParam.RegionParam, structElement, out dilationRegion, 1);
                
                // 显示结果
                HWindow hWindow = halconDisplayControl1.GetHWindow();
                hWindow.DispObj(dilationRegion);
                
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"膨胀操作失败: {ex.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// 执行按钮点击事件
        /// </summary>
        private void btnExecute_Click(object sender, EventArgs e)
        {
            double radius = (double)numericRadius.Value;
            bool result = DoDilation(radius);
            
            if (result)
            {
                // 保存参数
                var param = new Dictionary<string, object>
                {
                    { "Radius", radius }
                };
                node.Tag = param;
                
                // 设置输出参数
                node.OutputParam.RegionParam = dilationRegion;
                node.OutputParam.ImageParam = node.InputParam.ImageParam;
                
                // 触发插件视图回调
                PluginFactory.PluginViewAction?.Invoke(new List<HObject>() { dilationRegion });
                
                // 触发插件消息回调
                PluginFactory.PluginMessageAction?.Invoke($"膨胀操作完成，半径: {radius}");
            }
        }
        
        /// <summary>
        /// 窗体加载事件
        /// </summary>
        private void FrmDilation_Load(object sender, EventArgs e)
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