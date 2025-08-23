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
using DragVision.Controls;

namespace DragVision.Controls
{
    public partial class HalconDisplayControl : UserControl
    {
        public HalconDisplayControl()
        {
            InitializeComponent();
        }

        /// <summary>
        /// HWindowControl控件实例
        /// </summary>
        HWindowControl hsmart = new HWindowControl();
        
        /// <summary>
        /// 当前显示的图像对象
        /// </summary>
        private HObject currentImage;
        
        /// <summary>
        /// 滚轮滚动前保存的图像对象
        /// </summary>
        private HObject savedImage=null;
        
        /// <summary>
        /// 初始缩放因子
        /// </summary>
        private double scaleFactor = 1.0;
        
        /// <summary>
        /// 鼠标按下时的起始位置
        /// </summary>
        private Point mouseDownPoint;
        
        /// <summary>
        /// 是否正在拖动
        /// </summary>
        private bool isDragging = false;
        
        private void HalconDisplayControl_Load(object sender, EventArgs e)
        {
            panel1.Controls.Add(hsmart);
            hsmart.Dock = DockStyle.None;
            hsmart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            
            // 设置HWindowControl的初始大小为容器大小
            hsmart.Width = panel1.Width;
            hsmart.Height = panel1.Height;
            

            
            hsmart.HalconWindow.SetPart(0, 0, -1, -1);
            // 添加鼠标滚轮事件处理
            hsmart.MouseWheel += HSmartWindowControl_MouseWheel;
            // 添加鼠标事件处理
            hsmart.MouseDown += HSmartWindowControl_MouseDown;
            hsmart.MouseMove += HSmartWindowControl_MouseMove;
            hsmart.MouseUp += HSmartWindowControl_MouseUp;
        }

        /// <summary>
        /// 获取halcon的显示窗口
        /// </summary>
        /// <returns></returns>
        public HWindow GetHWindow()
        {
            
            return hsmart.HalconWindow;
        }
        
        /// <summary>
        /// 显示图像
        /// </summary>
        /// <param name="image">要显示的图像对象</param>
        public void DisplayImage(HObject image)
        {
            if (image != null)
            {
                currentImage = image;
                // 获取图像宽高
                HOperatorSet.GetImageSize(image, out HTuple width, out HTuple height);
                double dWidth = width.D;
                double dHeight = height.D;
                // 设置显示区域以完整显示图像
                hsmart.HalconWindow.SetPart(0, 0, dHeight - 1, dWidth - 1);
                hsmart.HalconWindow.DispObj(image);
            }
        }
        
        /// <summary>
        /// 重新显示当前图像
        /// </summary>
        public void RedisplayImage()
        {
            if (currentImage != null)
            {
                hsmart.HalconWindow.DispObj(currentImage);
            }
        }

        /// <summary>
        /// halcon显示窗口缩放图像的实现
        /// 通过直接调整HWindowControl控件大小来实现缩放功能
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HSmartWindowControl_MouseWheel(object sender, MouseEventArgs e)
        {
            try
            {
                // 检查鼠标是否在控件区域内
                if (hsmart.RectangleToScreen(hsmart.ClientRectangle).Contains(MousePosition))
                {
                    // 在第一次滚轮滚动时保存当前图像
                    if (savedImage == null)
                    {
                       HOperatorSet.DumpWindowImage(out savedImage,hsmart.HalconWindow); ;
                    }
                    
                    // 计算缩放因子
                    double zoomFactor = e.Delta > 0 ? 1.1 : 0.9; // 向上滚动放大，向下滚动缩小
                    
                    // 更新缩放因子
                    scaleFactor *= zoomFactor;
                    
                    // 限制缩放范围在0.1到10倍之间
                    scaleFactor = Math.Max(0.1, Math.Min(scaleFactor, 10.0));
                    
                    // 通过调整控件大小实现缩放
                    hsmart.Width = (int)(panel1.Width * scaleFactor);
                    hsmart.Height = (int)(panel1.Height * scaleFactor);
                    
                    // 重新居中控件
                    hsmart.Left = (panel1.Width - hsmart.Width) / 2;
                    hsmart.Top = (panel1.Height - hsmart.Height) / 2;
                    
                    // 暂时隐藏控件以减少重绘闪烁
                    hsmart.Visible = false;
                    
                    // 重新设置显示区域并刷新
                    hsmart.HalconWindow.SetPart(0, 0, -1, -1);
                    // 重新显示保存的图像
                    if (savedImage != null)
                    {
                        hsmart.HalconWindow.DispObj(savedImage);
                    }
                    
                    // 重新显示控件
                    hsmart.Visible = true;

                    Console.WriteLine("");
                    // 重置保存的图像，以便下次滚轮滚动时重新保存
                    //savedImage = null;
                }
            }
            catch (Exception ex)
            {
                // 异常处理
                MessageBox.Show($"缩放时发生错误: {ex.Message}");
            }
        }
        
        /// <summary>
        /// 鼠标按下事件处理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HSmartWindowControl_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                mouseDownPoint = e.Location;
                isDragging = true;
            }
        }
        
        /// <summary>
        /// 鼠标移动事件处理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HSmartWindowControl_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                // 计算鼠标移动的距离
                int deltaX = e.X - mouseDownPoint.X;
                int deltaY = e.Y - mouseDownPoint.Y;
                
                // 暂时隐藏控件以减少重绘闪烁
                hsmart.Visible = false;
                
                // 更新控件位置
                hsmart.Left += deltaX;
                hsmart.Top += deltaY;
                
                // 重新显示控件
                hsmart.Visible = true;
                
                // 更新鼠标按下点
                mouseDownPoint = e.Location;
            }
        }
        
        /// <summary>
        /// 鼠标抬起事件处理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HSmartWindowControl_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = false;
            }
        }



    }
}
