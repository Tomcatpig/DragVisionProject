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
    public partial class FrmConnectRegion : Form
    {
        public FrmConnectRegion(FlowNode flowNode)
        {
            InitializeComponent();
            this.node = flowNode;
        }

        private FlowNode node;
        private HObject connectRegion;

        private void FrmConnectRegion_Load(object sender, EventArgs e)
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

        private bool DoConnectRegionAnalysis(int minArea, int maxArea, double minCircularity = 0, double maxCircularity = 1.0, int minWidth = 0, int maxWidth = 1000, int minHeight = 0, int maxHeight = 1000)
        {
            try
            {
                // 连通区域分析
                HObject connectedRegions;
                HOperatorSet.Connection(node.InputParam.RegionParam, out connectedRegions);
                
                // 根据面积筛选
                HObject areaSelectedRegions;
                HOperatorSet.SelectShape(connectedRegions, out areaSelectedRegions, "area", "and", minArea, maxArea);
                
                // 根据圆度筛选
                HObject circularitySelectedRegions;
                if (minCircularity > 0 || maxCircularity < 1.0)
                {
                    HOperatorSet.SelectShape(areaSelectedRegions, out circularitySelectedRegions, "circularity", "and", minCircularity, maxCircularity);
                }
                else
                {
                    circularitySelectedRegions = areaSelectedRegions;
                }
                
                // 根据宽度筛选
                HObject widthSelectedRegions;
                if (minWidth > 0 || maxWidth < 1000)
                {
                    HOperatorSet.SelectShape(circularitySelectedRegions, out widthSelectedRegions, "width", "and", minWidth, maxWidth);
                }
                else
                {
                    widthSelectedRegions = circularitySelectedRegions;
                }
                
                // 根据高度筛选
                HObject heightSelectedRegions;
                if (minHeight > 0 || maxHeight < 1000)
                {
                    HOperatorSet.SelectShape(widthSelectedRegions, out heightSelectedRegions, "height", "and", minHeight, maxHeight);
                }
                else
                {
                    heightSelectedRegions = widthSelectedRegions;
                }
                
                connectRegion = heightSelectedRegions;
                
                HWindow hWindow = halconDisplayControl1.GetHWindow();
                hWindow.DispObj(connectRegion);
                
                return true;
            }
            catch(Exception ex)
            {
                MessageBox.Show("连通区域分析失败: " + ex.Message);
                return false;
            }
        }

        private void trackBarArea_ValueChanged(object sender, EventArgs e)
        {
            textMinArea.Text = trackBarMinArea.Value.ToString();
            textMaxArea.Text = trackBarMaxArea.Value.ToString();
            textCircularity.Text = ((double)trackBarCircularity.Value / 100).ToString("F2");
            textWidth.Text = trackBarWidth.Value.ToString();
            textHeight.Text = trackBarHeight.Value.ToString();
            DoConnectRegionAnalysis(
                trackBarMinArea.Value, 
                trackBarMaxArea.Value,
                (double)trackBarCircularity.Value / 100,
                1.0,
                trackBarWidth.Value,
                1000,
                trackBarHeight.Value,
                1000);
        }

        private void btnExecuteComplete_Click(object sender, EventArgs e)
        {
            bool result = DoConnectRegionAnalysis(
                trackBarMinArea.Value, 
                trackBarMaxArea.Value,
                (double)trackBarCircularity.Value / 100,
                1.0,
                trackBarWidth.Value,
                1000,
                trackBarHeight.Value,
                1000);
            if (result)
            {
                node.OutputParam.RegionParam = connectRegion;
                node.OutputParam.ImageParam = node.InputParam.ImageParam;
                PluginFactory.PluginViewAction?.Invoke(new List<HObject>() { connectRegion });
                PluginFactory.PluginMessageAction?.Invoke("连通区域分析完成");
            }
        }
    }
}