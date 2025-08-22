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
    /// 形状变换对话框
    /// 用于设置和执行图像形状变换操作
    /// </summary>
    public partial class FrmShapeTrans : Form
    {
        /// <summary>
        /// 流程节点
        /// </summary>
        private FlowNode node;
        
        /// <summary>
        /// 形状变换后的区域
        /// </summary>
        private HObject transformedRegion = new HObject();

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="node">流程节点</param>
        public FrmShapeTrans(FlowNode node)
        {
            InitializeComponent();
            this.node = node;
            
            // 初始化控件值
            if (node.Tag is Dictionary<string, object> param)
            {
                if (param.ContainsKey("ShapeType") && param["ShapeType"] is string shapeType)
                {
                    // 根据保存的形状类型设置下拉框选项
                    switch (shapeType)
                    {
                        case "convex":
                            cmbShapeType.SelectedIndex = 0;
                            break;
                        case "ellipse":
                            cmbShapeType.SelectedIndex = 1;
                            break;
                        case "outer_circle":
                            cmbShapeType.SelectedIndex = 2;
                            break;
                        case "inner_circle":
                            cmbShapeType.SelectedIndex = 3;
                            break;
                        case "rectangle1":
                            cmbShapeType.SelectedIndex = 4;
                            break;
                        case "rectangle2":
                            cmbShapeType.SelectedIndex = 5;
                            break;
                        case "inner_rectangle1":
                            cmbShapeType.SelectedIndex = 6;
                            break;
                        case "inner_rectangle2":
                            cmbShapeType.SelectedIndex = 7;
                            break;
                        default:
                            cmbShapeType.SelectedIndex = 0;
                            break;
                    }
                }
            }
            else
            {
                // 默认选择第一项
                cmbShapeType.SelectedIndex = 0;
            }
        }
        
        /// <summary>
        /// 执行形状变换操作
        /// </summary>
        /// <param name="shapeType">形状类型</param>
        /// <returns>操作是否成功</returns>
        private bool DoShapeTrans(string shapeType)
        {
            try
            {
                // 检查输入图像是否存在
                if (node.InputParam.RegionParam == null)
                {
                    MessageBox.Show("输入区域为空，请确认前序步骤是否正确执行");
                    return false;
                }
                
                // 执行形状变换操作
                HOperatorSet.ShapeTrans(node.InputParam.RegionParam, out transformedRegion, shapeType);
                
                // 显示结果
                HWindow hWindow = halconDisplayControl1.GetHWindow();
                hWindow.DispObj(transformedRegion);
                
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"形状变换操作失败: {ex.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// 执行按钮点击事件
        /// </summary>
        private void btnExecute_Click(object sender, EventArgs e)
        {
            // 获取选择的形状类型
            string shapeType = cmbShapeType.SelectedItem?.ToString() ?? string.Empty;
            
            // 根据显示文本获取实际的形状类型值
            switch (cmbShapeType.SelectedItem.ToString())
            {
                case "凸包":
                    shapeType = "convex";
                    break;
                case "椭圆":
                    shapeType = "ellipse";
                    break;
                case "最小外接圆":
                    shapeType = "outer_circle";
                    break;
                case "最大内接圆":
                    shapeType = "inner_circle";
                    break;
                case "最小外接矩形(平行坐标轴)":
                    shapeType = "rectangle1";
                    break;
                case "最小外接矩形":
                    shapeType = "rectangle2";
                    break;
                case "最大内接矩形(平行坐标轴)":
                    shapeType = "inner_rectangle1";
                    break;
                case "最大内接矩形(骨架点)":
                    shapeType = "inner_rectangle2";
                    break;
                default:
                    shapeType = "convex";
                    break;
            }
            
            bool result = DoShapeTrans(shapeType);
            
            if (result)
            {
                // 保存参数
                var param = new Dictionary<string, object>
                {
                    { "ShapeType", shapeType }
                };
                node.Tag = param;
                
                // 设置输出参数
                node.OutputParam.RegionParam = transformedRegion;
                node.OutputParam.ImageParam = node.InputParam.ImageParam;
                
                // 触发插件视图回调
                PluginFactory.PluginViewAction?.Invoke(new List<HObject>() { transformedRegion });
                
                // 触发插件消息回调
                PluginFactory.PluginMessageAction?.Invoke($"形状变换操作完成，类型: {cmbShapeType.SelectedItem}");
            }
        }
        
        /// <summary>
        /// 窗体加载事件
        /// </summary>
        private void FrmShapeTrans_Load(object sender, EventArgs e)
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