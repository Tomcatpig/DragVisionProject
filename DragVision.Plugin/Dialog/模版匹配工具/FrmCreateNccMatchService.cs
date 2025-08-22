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
using DragVision.Plugin.Params.模版匹配;
using DragVision.Shared.Helper;
using HalconDotNet;

namespace DragVision.Plugin.Dialog.模版匹配工具
{
    public partial class FrmCreateNccMatchService : Form
    {
        public FrmCreateNccMatchService(FlowNode flowNode)
        {
            InitializeComponent();
            node = flowNode;
            modelRegion = new HTuple();
        }

        private FlowNode node;
        private HObject image;
        private HTuple modelRegion;
        private HWindow hWindow;
        private HNCCModel nccModel;

        private void FrmCreateNccMatchService_Load(object sender, EventArgs e)
        {
            if (node.InputParam != null && node.InputParam.ImageParam != null)
            {
                image = node.InputParam.ImageParam;
                hWindow = halconDisplayControl1.GetHWindow();
                hWindow.DispObj(image);
            }
        }

        private void btnCreateModel_Click(object sender, EventArgs e)
        {
            if (image != null)
            {
                try
                {
                    // 获取模型参数
                    double angleStart = new HTuple(double.Parse(textAngleStart.Text)).TupleRad();
                    double angleExtent = new HTuple(double.Parse(textAngleExtend.Text)).TupleRad();
                    int numLevels = int.Parse(cbNumLevels.Text);
                    string metric = cbMetric.Text;
                    double contrast = double.Parse(textContrast.Text);

                    // 创建NCC模型
                    long timeSpend = TimeSpanHelper.GetTimeSpan(() =>
                    {
                        HImage hImage = new HImage(image);
                    
                    nccModel = new HNCCModel(
                        hImage,
                        modelRegion,
                        angleStart,
                        angleExtent,
                        new HTuple(numLevels),
                        metric
                    );
                    });

                    // 显示创建耗时
                    textCreateTimeSpan.Text = timeSpend.ToString();

                    // 保存模型到节点参数
                    if (node.OutputParam == null)
                        node.OutputParam = new FlowNodeParam();
                    
                    node.OutputParam.HandleParam = nccModel;
                    
                    MessageBox.Show("NCC模板创建成功");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"创建NCC模板时出错: {ex.Message}");
                }
            }
        }

        private void btnExcuteComplete_Click(object sender, EventArgs e)
        {
            if (nccModel != null)
            {
                PluginFactory.PluginViewAction?.Invoke(new List<HObject> { image });
                PluginFactory.PluginMessageAction?.Invoke("NCC模板创建完成");
                MessageBox.Show("NCC模板创建完成");
            }
        }
    }
}