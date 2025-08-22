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
    /// 开运算(圆形)对话框
    /// 用于设置和执行图像开运算操作
    /// </summary>
    public partial class FrmOpeningCircle : Form
    {
        /// <summary>
        /// 流程节点
        /// </summary>
        private FlowNode node;
        
        /// <summary>
        /// 开运算后的区域
        /// </summary>
        private HObject openingRegion = new HObject();

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="node">流程节点</param>
        public FrmOpeningCircle(FlowNode node)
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
        /// 执行开运算操作
        /// </summary>
        /// <param name="radius">结构元素半径</param>
        /// <returns>操作是否成功</returns>
        private bool DoOpeningCircle(double radius)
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
                HObject erosionRegion;
                HOperatorSet.Erosion1(node.InputParam.RegionParam, structElement, out erosionRegion, 1);
                
                // 执行膨胀操作
                HOperatorSet.Dilation1(erosionRegion, structElement, out openingRegion, 1);
                
                // 显示结果
                HWindow hWindow = halconDisplayControl1.GetHWindow();
                hWindow.DispObj(openingRegion);
                
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"开运算操作失败: {ex.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// 执行按钮点击事件
        /// </summary>
        private void btnExecute_Click(object sender, EventArgs e)
        {
            double radius = (double)numericRadius.Value;
            bool result = DoOpeningCircle(radius);
            
            if (result)
            {
                // 保存参数
                var param = new Dictionary<string, object>
                {
                    { "Radius", radius }
                };
                node.Tag = param;
                
                // 设置输出参数
                node.OutputParam.RegionParam = openingRegion;
                node.OutputParam.ImageParam = node.InputParam.ImageParam;
                
                // 触发插件视图回调
                PluginFactory.PluginViewAction?.Invoke(new List<HObject>() { openingRegion });
                
                // 触发插件消息回调
                PluginFactory.PluginMessageAction?.Invoke($"开运算操作完成，半径: {radius}");
            }
        }
        
        /// <summary>
        /// 窗体加载事件
        /// </summary>
        private void FrmOpeningCircle_Load(object sender, EventArgs e)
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