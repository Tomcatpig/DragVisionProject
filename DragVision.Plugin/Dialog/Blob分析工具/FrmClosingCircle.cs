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
using DragVision.Plugin.Params;
using DragVision.Plugin.Params.Blob分析工具;
using HalconDotNet;

namespace DragVision.Plugin.Dialog.Blob分析工具
{
    /// <summary>
    /// 闭运算(圆形)对话框
    /// 用于设置和执行图像闭运算操作
    /// </summary>
    public partial class FrmClosingCircle : Form
    {


        /// <summary>
        /// 闭运算参数
        /// </summary>
        public ClosingCircleParam closingCircleParam;

        /// <summary>
        /// 流程节点
        /// </summary>
        private FlowNode node;
        
        /// <summary>
        /// 闭运算后的区域
        /// </summary>
        private HObject closingRegion;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="node">流程节点</param>
        public FrmClosingCircle(FlowNode node,ParamInterface ClosingCircleParam) 
        {
            InitializeComponent();
            this.node = node;
            this.closingCircleParam = ClosingCircleParam as ClosingCircleParam ?? new ClosingCircleParam();
            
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
        /// 执行闭运算操作
        /// </summary>
        /// <param name="radius">结构元素半径</param>
        /// <returns>操作是否成功</returns>
        private bool DoClosingCircle(double radius)
        {
            try
            {
                // 检查输入图像是否存在
                if (node.InputParam.RegionParam == null)
                {
                    MessageBox.Show("输入区域为空，请确认前序步骤是否正确执行");
                    return false;
                }
                
               
                


                HOperatorSet.ClosingCircle(node.InputParam.RegionParam, out closingRegion, radius);
                
                // 显示结果
                HWindow hWindow = halconDisplayControl1.GetHWindow();
                hWindow.DispObj(closingRegion);
                
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"闭运算操作失败: {ex.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// 执行按钮点击事件
        /// </summary>
        private void btnExecute_Click(object sender, EventArgs e)
        {
            double radius = (double)numericRadius.Value;
            closingCircleParam.Radius = radius;
            bool result = DoClosingCircle(radius);
            
            if (result)
            {
                // 保存参数
                var param = new Dictionary<string, object>
                {
                    { "Radius", radius }
                };
                node.Tag = param;
                
                // 设置输出参数
                node.OutputParam.RegionParam = closingRegion;
                node.OutputParam.ImageParam = node.InputParam.ImageParam;
                
                // 触发插件视图回调
                PluginFactory.PluginViewAction?.Invoke(new List<HObject>() { closingRegion });
                
                // 触发插件消息回调
                PluginFactory.PluginMessageAction?.Invoke($"闭运算操作完成，半径: {radius}");
                // 关闭对话框
                this.DialogResult = DialogResult.OK;
                Close();
            }
        }
        
        /// <summary>
        /// 窗体加载事件
        /// </summary>
        private void FrmClosingCircle_Load(object sender, EventArgs e)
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