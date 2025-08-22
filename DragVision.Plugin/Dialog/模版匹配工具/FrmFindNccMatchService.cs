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
    /// <summary>
    /// 查找NCC模板匹配对话框
    /// 用于配置和执行NCC模板匹配操作
    /// </summary>
    public partial class FrmFindNccMatchService : Form
    {
        /// <summary>
        /// 流程节点
        /// </summary>
        private FlowNode node;
        
        /// <summary>
        /// 图像对象
        /// </summary>
        private HObject image = new HObject();
        
        /// <summary>
        /// HALCON窗口
        /// </summary>
        private HWindow hWindow;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="node">流程节点</param>
        public FrmFindNccMatchService(FlowNode node)
        {
            InitializeComponent();
            this.node = node;
        }

        /// <summary>
        /// 窗体加载事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void FrmFindNccMatchService_Load(object sender, EventArgs e)
        {
            dgMatchResult.AutoGenerateColumns = false;
            if (node.InputParam != null && node.InputParam.ImageParam != null)
            {
                image = node.InputParam.ImageParam;
                hWindow = halconDisplayControl1.GetHWindow();
                hWindow.DispObj(image);
            }
        }

        /// <summary>
        /// 执行按钮点击事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private async void btnExecute_Click(object sender, EventArgs e)
        {
            if (node.InputParam.ImageParam != null && node.InputParam.HandleParam != null)
            {
                FindNccMatchParam param = new FindNccMatchParam();
                param.MinScore = double.Parse(textMinScore.Text);
                param.NumMatches = int.Parse(textNumMatch.Text);

                List<MatchResultParam> resultParams = new List<MatchResultParam>();
                HTuple rows = null;
                HTuple columns = null;
                HTuple angles = null;
                HTuple scores = null;
                long timeSpend = 0;
                
                //查找匹配结果并计算耗时
                await Task.Run(() =>
                {
                    timeSpend = TimeSpanHelper.GetTimeSpan(() =>
                    {
                        // 实现NCC模板匹配算法
                        HOperatorSet.FindNccModel(
                        image,
                        node.InputParam.HandleParam,
                        -10, // AngleStart: 起始角度（允许-10度）
                        20, // AngleExtent: 角度范围（允许±10度）
                        param.MinScore, // MinScore: 最小匹配分数
                        param.NumMatches, // NumMatches: 匹配数量
                        0.5, // MaxOverlap: 最大重叠度
                        "true", // SubPixel: 是否使用亚像素精度
                        0, // NumLevels: 金字塔层数
                        out rows,
                        out columns,
                        out angles,
                        out scores
                    );
                    });
                });

                //显示匹配耗时
                textMatchTimeSpan.Text = timeSpend.ToString();

                //检查是否有匹配结果
                if (scores != null && scores.Length > 0)
                {
                    //显示匹配个数
                    textMatchedNum.Text = scores.Length.ToString();

                    HOperatorSet.SetColor(hWindow, "green");

                    //将匹配结果显示到表格中
                    for (int i = 0; i < scores.Length; i++)
                    {
                        resultParams.Add(
                            new MatchResultParam()
                            {
                                Row = rows.DArr[i],
                                Column = columns.DArr[i],
                                Angle = angles.DArr[i],
                                Score = scores.DArr[i]
                            }
                        );
                    }

                    //在图像上绘制匹配结果
                    for (int i = 0; i < scores.Length; i++)
                    {
                        //获取NCC模型的区域
                        HObject modelRegion;
                        HOperatorSet.GetNccModelRegion(out modelRegion, node.InputParam.HandleParam);
                        
                        //转换区域到匹配位置
                        HObject regionTrans;
                        HOperatorSet.VectorAngleToRigid(0, 0, 0, rows.DArr[i], columns.DArr[i], angles.DArr[i], out HTuple homMat2D);
                        HOperatorSet.AffineTransRegion(modelRegion, out regionTrans, homMat2D, "true");
                        
                        //显示区域
                        hWindow.DispObj(regionTrans);
                    }
                }
                else
                {
                    textMatchedNum.Text = "0";
                }

                dgMatchResult.DataSource = null;
                dgMatchResult.DataSource = resultParams;
            }
        }

        /// <summary>
        /// 完成按钮点击事件
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void btnComplete_Click(object sender, EventArgs e)
        {
            // TODO: 保存设置并关闭窗体
            this.Close();
        }
    }
}