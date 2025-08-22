using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;


namespace DragVision.Controls
{
    [Category("自定义控件")]
    [Description("流程节点")]
    public partial class FlowNode : UserControl
    {
        public FlowNode()
        {
            InitializeComponent();
            
            // Assign a new unique ID to the node
            AssignNewNodeId();
        }

        private void FlowNode_Load(object sender, EventArgs e)
        {

            SetConnectorVisible(false);

            //顶部连接器鼠标进入事件
            panelTop.MouseEnter += (s, e) =>
            {
                SetConnectorVisible(true);
            };

            //底部连接器鼠标进入事件
            panelBottom.MouseEnter += (s, e) =>
            {
                SetConnectorVisible(true);
            };

            //内容栏容器鼠标进入事件
            panelContent.MouseEnter += (s, e) =>
            {
                SetConnectorVisible(true);
            };

            //内容栏容器鼠标离开事件
            panelContent.MouseLeave += (s, e) =>
            {
                if (!IsConnetorVisible)
                {
                    SetConnectorVisible(false);
                }
            };

            //底部连接器鼠标按下事件
            panelBottom.MouseDown += (s, e) =>
            {
                NodeLinkStartClick?.Invoke(s, e);
            };

            //顶部连接器鼠标按下事件
            panelTop.MouseDown += (s, e) =>
            {
                NodeLinkEndClick?.Invoke(s, e);
            };

            #region 传递鼠标双击事件
            panelContent.MouseDoubleClick += (s, e) =>
            {
                this.MouseDoubleClick?.Invoke(this, e);
            };

            panelState.MouseDoubleClick += (s, e) =>
            {
                this.MouseDoubleClick?.Invoke(this, e);
            };

            labFlowName.MouseDoubleClick += (s, e) =>
            {
                this.MouseDoubleClick?.Invoke(this, e);
            };
            #endregion
        }

        //设置连接器的可见性
        private void SetConnectorVisible(bool visible)
        {
            if (visible)
            {
                panelTop.BackColor = Color.RosyBrown;
                panelBottom.BackColor = Color.RosyBrown;

            }
            else
            {
                panelTop.BackColor = Color.Transparent;
                panelBottom.BackColor = Color.Transparent;
            }
        }

        /// <summary>
        /// 获取顶部连接点屏幕坐标
        /// </summary>
        /// <returns></returns>
        public Point GetTopConnectorScreenPoint()
        {
            //Left和Top是是相对于父控件的位置
            int x = panelTop.Left + panelTop.Width / 2;
            int y = panelTop.Top;
            return panelContent.PointToScreen(new Point(x, y));
        }

        /// <summary>
        /// 获取底部连接点屏幕坐标
        /// </summary>
        /// <returns></returns>
        public Point GetBottomConnectorScreenPoint()
        {
            //Left和Top是是相对于父控件的位置
            int x = panelBottom.Left + panelBottom.Width / 2;
            int y = panelBottom.Top + panelBottom.Height;
            return panelContent.PointToScreen(new Point(x, y));
        }

        #region 自定义事件
        /// <summary>
        /// 开始连线事件
        /// </summary>
        [Category("自定义事件")]
        [Description("开始连线事件")]
        public MouseEventHandler NodeLinkStartClick { get; set; }

        /// <summary>
        /// 结束连线事件
        /// </summary>
        [Category("自定义事件")]
        [Description("结束连线事件")]
        public MouseEventHandler NodeLinkEndClick { get; set; }

        /// <summary>
        /// 鼠标双击事件
        /// </summary>
        public MouseEventHandler MouseDoubleClick { get; set; }


        /// <summary>
        /// 删除当前节点事件
        /// </summary>
        public EventHandler DeleNode_Click { get; set; }

        /// <summary>
        /// 删除输入连线事件
        /// </summary>
        public EventHandler DeleInputLink_Click { get; set; }

        /// <summary>
        /// 删除输出连线事件
        /// </summary>
        public EventHandler DeleOutputLink_Click { get; set; }
        #endregion


        #region 自定义属性
        private string flowNodeName;
        private int nodeId = -1;  // Node ID, -1 means not assigned
        private static HashSet<int> usedNodeIds = new HashSet<int>();  // Set of used node IDs
        private static int nextNodeId = 1;  // Next available node ID

        [Category("自定义属性")]
        [Description("节点ID")]
        public int NodeId 
        { 
            get { return nodeId; }
            set 
            { 
                if (nodeId != -1) 
                {
                    // Remove old ID from used set
                    usedNodeIds.Remove(nodeId);
                }
                
                // Validate and assign new ID
                if (value >= 1 && value <= 1000 && !usedNodeIds.Contains(value)) 
                {
                    nodeId = value;
                    usedNodeIds.Add(value);
                    UpdateNodeIdDisplay();
                }
                else if (value == -1)
                {
                    // Reset ID
                    nodeId = -1;
                }
                else
                {
                    // Invalid ID, keep current ID
                    // Could add error handling here
                }
            } 
        }

        [Category("自定义属性")]
        [Description("节点名称")]
        public string NodeName { get; set; }

        [Category("自定义属性")]
        [Description("流程名称")]
        public string FlowNodeName
        {
            get { return flowNodeName; }
            set
            {
                flowNodeName = value;
                labFlowName.Text = value;
                UpdateNodeIdDisplay();
            }
        }

        /// <summary>
        /// Updates the display of the node ID on the control.
        /// </summary>
        private void UpdateNodeIdDisplay()
        {
            if (nodeId != -1)
            {
                labFlowName.Text = $"[{nodeId}] {flowNodeName}";
            }
            else
            {
                labFlowName.Text = flowNodeName;
            }
        }

        /// <summary>
        /// Assigns a new unique ID to the node.
        /// </summary>
        public void AssignNewNodeId()
        {
            // Find the next available ID
            while (nextNodeId <= 1000 && usedNodeIds.Contains(nextNodeId))
            {
                nextNodeId++;
            }
            
            if (nextNodeId <= 1000)
            {
                nodeId = nextNodeId;
                usedNodeIds.Add(nextNodeId);
                nextNodeId++;
                UpdateNodeIdDisplay();
            }
        }

        /// <summary>
        /// Releases the node ID so it can be reused.
        /// </summary>
        public void ReleaseNodeId()
        {
            if (nodeId != -1)
            {
                usedNodeIds.Remove(nodeId);
                nodeId = -1;
                
                // Update nextNodeId if necessary
                if (nodeId < nextNodeId)
                {
                    nextNodeId = nodeId;
                }
            }
        }

        private Color stateColor;

        [Category("自定义属性")]
        [Description("状态颜色")]
        public Color StateColor
        {
            get { return stateColor; }
            set
            {
                stateColor = value;
                panelState.BackColor = stateColor;
            }
        }

        private bool isConnetorVisible;

        [Category("自定义属性")]
        [Description("是否显示连接点")]
        public bool IsConnetorVisible
        {
            get { return isConnetorVisible; }
            set
            {
                isConnetorVisible = value;

            }
        }


        #endregion


        #region 右键上下文菜单对应事件
        #region 自定义事件
        private void 设置节点IDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Show input dialog to get new ID
            string input = Microsoft.VisualBasic.Interaction.InputBox("请输入节点ID (1-1000):", "设置节点ID", nodeId.ToString(), -1, -1);
            
            if (int.TryParse(input, out int newId))
            {
                // Set the new ID
                NodeId = newId;
            }
            else if (!string.IsNullOrEmpty(input))
            {
                // Invalid input
                MessageBox.Show("请输入有效的数字ID (1-1000)", "输入错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void 删除当前节点ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Release the node ID so it can be reused
            ReleaseNodeId();
            
            // Raise the delete event
            DeleNode_Click?.Invoke(this, e);
        }

        #endregion
        // {
        //     DeleNode_Click?.Invoke(this, e);
        // }

        private void 删除输入连线ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeleInputLink_Click?.Invoke(this, e);
        }

        private void 删除输出连线ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeleOutputLink_Click?.Invoke(this, e);
        }



        #endregion

        #region 属性


        /// <summary>
        /// 输入连接点信息
        /// </summary>
        public ConnectPathInfo InputPathInfo { get; set; }

        /// <summary>
        /// 输出连接点信息列表
        /// </summary>
        public List<ConnectPathInfo> OutputPathInfos { get; set; } = new List<ConnectPathInfo>();

        /// <summary>
        /// 节点输入参数
        /// </summary>
        public FlowNodeParam InputParam { get; set; } = new FlowNodeParam();

        /// <summary>
        /// 节点输出参数
        /// </summary>
        public FlowNodeParam OutputParam { get; set; } = new FlowNodeParam();

        /// <summary>
        /// 节点参数字典，用于存储节点的配置参数
        /// </summary>
        public Dictionary<string, object> Parameters { get; set; } = new Dictionary<string, object>();

        /// <summary>
        /// 节点参数接口，用于存储节点的参数对象
        /// </summary>
        public ParamInterface ParamInterface { get; set; }
        #endregion

    }
}
