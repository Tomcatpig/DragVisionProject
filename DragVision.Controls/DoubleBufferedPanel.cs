using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DragVision.Controls
{
    /// <summary>
    /// 支持双缓冲的面板控件，用于减少图像显示时的闪烁
    /// </summary>
    public class DoubleBufferedPanel : Panel
    {
        /// <summary>
        /// 构造函数，初始化双缓冲设置
        /// </summary>
        public DoubleBufferedPanel()
        {
            // 启用双缓冲以减少绘制时的闪烁
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer | ControlStyles.ResizeRedraw, true);
            this.UpdateStyles();
        }
    }
}