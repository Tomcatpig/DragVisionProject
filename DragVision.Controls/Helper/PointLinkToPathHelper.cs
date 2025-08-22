using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DragVision.Controls.Helper
{
    /// <summary>
    /// 提供连接路径绘制功能的辅助类
    /// </summary>
    public static class PointLinkToPathHelper
    {
        /// <summary>
        /// 绘制连接路径
        /// </summary>
        /// <param name="startPoint">起始点</param>
        /// <param name="endPoint">结束点</param>
        /// <param name="e">绘图事件参数</param>
        /// <param name="flowNodes">流程节点集合</param>
        public static void DrawPath(Point startPoint, Point endPoint, PaintEventArgs e, List<FlowNode> flowNodes)
        {
            // 创建用于绘制的画笔
            using (Pen pen = new Pen(Color.Black, 2))
            {
                // 设置线段连接样式
                pen.LineJoin = LineJoin.Round;
                
                // 计算控制点，创建贝塞尔曲线
                Point controlPoint1 = new Point(startPoint.X, (startPoint.Y + endPoint.Y) / 2);
                Point controlPoint2 = new Point(endPoint.X, (startPoint.Y + endPoint.Y) / 2);
                
                // 绘制连接线
                e.Graphics.DrawBezier(pen, startPoint, controlPoint1, controlPoint2, endPoint);
            }
        }
    }
}