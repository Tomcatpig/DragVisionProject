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
    /// 区域连接操作窗口
    /// </summary>
    public partial class FrmConnection : Form
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="flowNode">流程节点</param>
        public FrmConnection(FlowNode flowNode)
        {
            InitializeComponent();
            this.node = flowNode;
        }

        /// <summary>
        /// 流程节点
        /// </summary>
        private FlowNode node;
        
        /// <summary>
        /// 连接后的区域
        /// </summary>
        private HObject connectedRegion;

        /// <summary>
        /// 窗口加载事件
        /// </summary>
        private void FrmConnection_Load(object sender, EventArgs e)
        {
            HWindow hWindow = halconDisplayControl1.GetHWindow();
            if (node.OutputParam != null && node.OutputParam.RegionParam != null)
            {
                hWindow.DispObj(node.OutputParam.RegionParam);
            }
            else if (node.InputParam != null && node.InputParam.RegionParam != null)
            {
                hWindow.DispObj(node.InputParam.RegionParam);
            }
        }

        /// <summary>
        /// 执行区域连接操作
        /// </summary>
        /// <param name="minConnection">最小连接数</param>
        /// <param name="maxConnection">最大连接数</param>
        /// <returns>操作是否成功</returns>
        private bool DoConnectionOperation(int minConnection, int maxConnection)
        {
            try
            {
                // 区域连接操作
                HObject connectedRegions;
                HOperatorSet.Connection(node.InputParam.RegionParam, out connectedRegions);
                
                // 根据连接数筛选
                HObject selectedRegions;
                HOperatorSet.SelectShape(connectedRegions, out selectedRegions, "connection", "and", minConnection, maxConnection);
                
                connectedRegion = selectedRegions;
                
                HWindow hWindow = halconDisplayControl1.GetHWindow();
                hWindow.DispObj(connectedRegion);
                
                return true;
            }
            catch(Exception ex)
            {
                MessageBox.Show("区域连接操作失败: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// 连接数滑动条值改变事件
        /// </summary>
        private void trackBarConnection_ValueChanged(object sender, EventArgs e)
        {
            textMinConnection.Text = trackBarMinConnection.Value.ToString();
            textMaxConnection.Text = trackBarMaxConnection.Value.ToString();
            DoConnectionOperation(trackBarMinConnection.Value, trackBarMaxConnection.Value);
        }

        /// <summary>
        /// 执行完成按钮点击事件
        /// </summary>
        private void btnExecuteComplete_Click(object sender, EventArgs e)
        {
            bool result = DoConnectionOperation(trackBarMinConnection.Value, trackBarMaxConnection.Value);
            if (result)
            {
                node.OutputParam.RegionParam = connectedRegion;
                node.OutputParam.ImageParam = node.InputParam.ImageParam;
                PluginFactory.PluginViewAction?.Invoke(new List<HObject>() { connectedRegion });
                PluginFactory.PluginMessageAction?.Invoke("区域连接操作完成");
            }
        }
    }
}