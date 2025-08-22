using DragVision.Controls;
using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DragVision.Plugin;
using DragVision.Plugin.Params;
using DragVision.Plugin.Params.图像采集工具;
using DragVision.Shared;
namespace DragVision.Plugin.Dialog.图像采集工具
{
    /// <summary>
    /// 本地图片读取对话框
    /// 提供界面让用户从本地文件系统选择和加载图片
    /// </summary>
    public partial class FrmLocalImageCollect : Form
    {
        /// <summary>
        /// 本地图片读取参数
        /// </summary>
        public LocalImageCollectionParam localImageCollectionParam;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="flowNode">流程节点</param>
        /// /// 
        /// /// 
        /// /// 
        public FrmLocalImageCollect(FlowNode flowNode,  ParamInterface localImageCollectionParam)
        {
            InitializeComponent();
            node = flowNode;
            this.localImageCollectionParam = localImageCollectionParam as LocalImageCollectionParam;
        }

        /// <summary>
        /// 流程节点引用
        /// </summary>
        private FlowNode node;

        /// <summary>
        /// 当前加载的图像
        /// </summary>
        private HImage image = null;

        /// <summary>
        /// 窗体加载事件
        /// </summary>
        /// <param name="sender">发送者</param>
        /// <param name="e">事件参数</param>
        private void FrmLocalImageCollect_Load(object sender, EventArgs e)
        {
            if (node.OutputParam != null && node.OutputParam.ImageParam != null)
            {
                HWindow hWindow = halconDisplayControl1.GetHWindow();
                HObject currentImage = node.OutputParam.ImageParam;
                hWindow.DispObj(currentImage);
            }
        }

        /// <summary>
        /// 加载图片按钮点击事件
        /// </summary>
        /// <param name="sender">发送者</param>
        /// <param name="e">事件参数</param>
        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            HWindow hWindow = halconDisplayControl1.GetHWindow();

            OpenFileDialog fileDialog = new OpenFileDialog();
            fileDialog.Filter = "图像文件|*.bmp;*.jpg;*.jpeg;*.png;*.tif;*.tiff;*.gif;*.pgm;*.ppm;*.pbm;";
            if (fileDialog.ShowDialog() == DialogResult.OK)
            {
                image = new HImage();
                image.ReadImage(fileDialog.FileName);
                hWindow.DispObj(image);
            }
        }

        /// <summary>
        /// 执行完成按钮点击事件
        /// </summary>
        /// <param name="sender">发送者</param>
        /// <param name="e">事件参数</param>
        private void btnExecuteComplete_Click(object sender, EventArgs e)
        {
            node.OutputParam.ImageParam = image;

            PluginFactory.PluginViewAction?.Invoke(new List<HObject>() { image });

            PluginFactory.PluginMessageAction?.Invoke("本地图片读取执行完成");

            MessageBox.Show("本地图片读取完成");

            // 设置对话框结果为OK，以便ShowDialog()方法能正确返回
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        /// <summary>
        /// 获取本地图片读取参数
        /// </summary>
        /// <returns>本地图片读取参数</returns>
        internal LocalImageCollectionParam GetLocalImageCollectionParam()
        {
            return localImageCollectionParam;
        }
    }
}